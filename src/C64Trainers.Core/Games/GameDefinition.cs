using System.Globalization;
using C64Trainers.Core.Memory;

namespace C64Trainers.Core.Games;

/// <summary>A number the game keeps, which the player may read, set or freeze.</summary>
public sealed record GameField(string Key, string Name, int Address, ValueCodec Codec, long Minimum, long Maximum, string Help)
{
    /// <summary>Multiplier between the stored number and the one on screen (a score kept in hundreds, say).</summary>
    public int Scale { get; init; } = 1;

    /// <summary>True for a value that is shown but should not be changed.</summary>
    public bool ReadOnly { get; init; }

    /// <summary>Further rounding for a number that has gaps, such as minutes and seconds.</summary>
    public Func<long, long>? Adjust { get; init; }

    /// <summary>How to show a value when a plain number would mislead, such as a time of day.</summary>
    public Func<long, string>? Format { get; init; }

    /// <summary>A value as the player should see it: <see cref="Format"/>, or the number with thousands separators.</summary>
    public string Show(long value) => Format?.Invoke(value) ?? value.ToString("N0", CultureInfo.CurrentCulture);

    /// <summary>The value in on-screen units, or null when the memory does not hold a valid number.</summary>
    public long? Read(ReadOnlySpan<byte> ram) => Codec.Decode(ram.Slice(Address, Codec.Length)) * Scale;

    /// <summary>The bytes for an on-screen value, limited to the allowed range and rounded down to a multiple of <see cref="Scale"/>.</summary>
    public byte[] Encode(long value) => Codec.Encode(Clamp(value) / Scale);

    /// <summary>Brings a value into the range the game itself allows.</summary>
    public long Clamp(long value)
    {
        value = Math.Clamp(value, Minimum, Maximum) / Scale * Scale;
        return Adjust?.Invoke(value) ?? value;
    }
}

/// <summary>A set of on/off items packed into one byte.</summary>
public sealed record GameFlags(string Name, int Address, IReadOnlyList<GameFlag> Items, string Help);

/// <summary>One bit of a <see cref="GameFlags"/> byte.</summary>
public sealed record GameFlag(byte Mask, string Name);

/// <summary>One place in the program changed by a patch.</summary>
public sealed record PatchSite(int Address, byte[] Original, byte[] Patched)
{
    /// <summary>Builds a site from hex strings of equal length.</summary>
    public PatchSite(int address, string original, string patched)
        : this(address, Convert.FromHexString(original), Convert.FromHexString(patched))
    {
        if (Original.Length != Patched.Length) throw new ArgumentException("A patch must not change the length of the code.");
    }
}

/// <summary>What a patch's sites currently hold.</summary>
public enum PatchState
{
    /// <summary>The game's own code is in place.</summary>
    Off,
    /// <summary>Every recognised site is patched.</summary>
    On,
    /// <summary>Some sites are patched and others are not.</summary>
    Partial,
    /// <summary>None of the sites hold code this trainer recognises.</summary>
    Unknown,
}

/// <summary>A cheat made by changing the program rather than a value.</summary>
public sealed record GamePatch(string Key, string Name, string Help, params PatchSite[] Sites)
{
    /// <summary>Works out the patch's state from memory, so a cracked copy's own trainer is recognised too.</summary>
    public PatchState GetState(ReadOnlySpan<byte> ram)
    {
        int on = 0, off = 0;
        foreach (var site in Sites)
        {
            var now = ram.Slice(site.Address, site.Original.Length);
            if (now.SequenceEqual(site.Patched)) on++;
            else if (now.SequenceEqual(site.Original)) off++;
        }
        return (on, off) switch
        {
            (0, 0) => PatchState.Unknown,
            ( > 0, 0) => PatchState.On,
            (0, > 0) => PatchState.Off,
            _ => PatchState.Partial,
        };
    }
}

/// <summary>A one-click command. It returns the sentence to show the player.</summary>
public sealed record GameAction(string Name, string Help, Func<TrainerSession, CancellationToken, Task<string>> Run);

/// <summary>Everything the trainer knows about one game.</summary>
public sealed record GameDefinition(
    string Name,
    string Origin,
    int? JoystickPort,
    IReadOnlyList<MemorySignature> Signatures,
    IReadOnlyList<GameField> Fields,
    IReadOnlyList<GamePatch> Patches,
    IReadOnlyList<GameAction> Actions,
    IReadOnlyList<string> Tips)
{
    /// <summary>On/off items, for games that have them.</summary>
    public IReadOnlyList<GameFlags> Flags { get; init; } = Array.Empty<GameFlags>();

    /// <summary>Whether a 64 KB image holds this game.</summary>
    public bool Matches(ReadOnlySpan<byte> ram)
    {
        foreach (var signature in Signatures)
            if (!signature.Matches(ram)) return false;
        return true;
    }

    /// <summary>Looks a field up by key.</summary>
    public GameField Field(string key) => Fields.First(f => f.Key == key);

    /// <summary>Looks a patch up by key.</summary>
    public GamePatch Patch(string key) => Patches.First(p => p.Key == key);
}
