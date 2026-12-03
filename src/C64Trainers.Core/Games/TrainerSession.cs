using C64Trainers.Core.Memory;

namespace C64Trainers.Core.Games;

/// <summary>
/// Applies a <see cref="GameDefinition"/> to a running C64: reads it, writes to it, and keeps frozen values and
/// patches in place.
/// </summary>
/// <remarks>
/// Nothing is written unless the game's signatures are still at their addresses at that moment. A player can reset
/// the machine or load another program at any time, and the same address would then mean something else.
/// Wishes (what is frozen, what is patched) outlive the connection, so they come back after a reload.
/// </remarks>
public sealed class TrainerSession(GameDefinition game)
{
    private readonly object _gate = new();
    private readonly Dictionary<GameField, long> _frozen = new();
    private readonly Dictionary<GamePatch, bool> _wanted = new();
    private readonly byte[] _ram = new byte[C64.RamSize];
    private IC64Memory? _memory;

    /// <summary>The game this session is for.</summary>
    public GameDefinition Game { get; } = game;

    /// <summary>True while the game is loaded in a reachable emulator.</summary>
    public bool IsAttached { get { lock (_gate) return _memory is not null; } }

    /// <summary>Connects to a machine. False (and no connection) if the game is not in it.</summary>
    public bool Attach(IC64Memory memory)
    {
        lock (_gate)
        {
            _memory = memory;
            if (Refresh()) return true;
            _memory = null;
            return false;
        }
    }

    /// <summary>Lets go of the machine without changing it.</summary>
    public void Detach() { lock (_gate) _memory = null; }

    /// <summary>
    /// One polling step: reads all 64 KB, re-applies wanted patches and frozen values, and returns false if the game
    /// has gone, in which case the session is detached.
    /// </summary>
    public bool Tick()
    {
        lock (_gate)
        {
            if (!Refresh()) { _memory = null; return false; }
            foreach (var (patch, on) in _wanted) ApplyPatch(patch, on);
            foreach (var (field, value) in _frozen)
            {
                if (field.Read(_ram) != value) WriteCore(field.Address, field.Encode(value));
            }
            return true;
        }
    }

    /// <summary>A copy of the memory as of the last read.</summary>
    public byte[] Snapshot() { lock (_gate) return (byte[])_ram.Clone(); }

    /// <summary>Reads the machine now and returns a field's value.</summary>
    public long? Read(GameField field) { lock (_gate) return Refresh() ? field.Read(_ram) : null; }

    /// <summary>Reads the machine now and returns one byte, or null when the game has gone.</summary>
    public byte? ReadByte(int address) { lock (_gate) return Refresh() ? _ram[address] : null; }

    /// <summary>Sets a field, limited to its range. A frozen field is re-frozen at the new value.</summary>
    public bool Set(GameField field, long value)
    {
        if (field.ReadOnly) return false;
        lock (_gate)
        {
            value = field.Clamp(value);
            if (!Write(field.Address, field.Encode(value))) return false;
            if (_frozen.ContainsKey(field)) _frozen[field] = value;
            return true;
        }
    }

    /// <summary>Holds a field at a value until <see cref="Unfreeze"/>.</summary>
    public void Freeze(GameField field, long value)
    {
        if (field.ReadOnly) return;
        lock (_gate) _frozen[field] = field.Clamp(value);
    }

    /// <summary>Stops holding a field.</summary>
    public void Unfreeze(GameField field) { lock (_gate) _frozen.Remove(field); }

    /// <summary>The value a field is held at, or null.</summary>
    public long? FrozenValue(GameField field) { lock (_gate) return _frozen.TryGetValue(field, out long v) ? v : null; }

    /// <summary>Turns a patch on or off now, and keeps it that way.</summary>
    public PatchState SetPatch(GamePatch patch, bool on)
    {
        lock (_gate)
        {
            _wanted[patch] = on;
            if (!Refresh()) return PatchState.Unknown;
            ApplyPatch(patch, on);
            return patch.GetState(_ram);
        }
    }

    /// <summary>Reads the machine now and returns the state of the patch with this key.</summary>
    public PatchState GetPatch(string key)
    {
        lock (_gate) return Refresh() ? Game.Patch(key).GetState(_ram) : PatchState.Unknown;
    }

    /// <summary>Sets or clears one flag without disturbing the byte's other bits.</summary>
    public bool SetFlag(GameFlags flags, GameFlag flag, bool on)
    {
        lock (_gate)
        {
            if (!Refresh()) return false;
            byte now = _ram[flags.Address];
            return WriteCore(flags.Address, new[] { (byte)(on ? now | flag.Mask : now & ~flag.Mask) });
        }
    }

    /// <summary>Writes raw bytes, after checking that the game is still there.</summary>
    public bool Write(int address, params byte[] data) { lock (_gate) return Refresh() && WriteCore(address, data); }

    private void ApplyPatch(GamePatch patch, bool on)
    {
        foreach (var site in patch.Sites)
        {
            var from = on ? site.Original : site.Patched;
            // Only ever replace bytes we recognise. Some games load code over other code between stages.
            if (_ram.AsSpan(site.Address, from.Length).SequenceEqual(from))
                WriteCore(site.Address, on ? site.Patched : site.Original);
        }
    }

    private bool WriteCore(int address, byte[] data)
    {
        if (_memory is null || !_memory.TryWrite(address, data)) return false;
        data.CopyTo(_ram, address);
        return true;
    }

    private bool Refresh() => _memory is not null && _memory.TryRead(0, _ram) && Game.Matches(_ram);
}
