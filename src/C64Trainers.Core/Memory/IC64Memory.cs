namespace C64Trainers.Core.Memory;

/// <summary>The C64's 64 KB of RAM, addressed the way the 6510 addresses it.</summary>
public interface IC64Memory
{
    /// <summary>Fills <paramref name="buffer"/> from <paramref name="address"/>. False if any byte could not be read.</summary>
    bool TryRead(int address, Span<byte> buffer);

    /// <summary>Writes all of <paramref name="data"/> at <paramref name="address"/>. False if it was not all written.</summary>
    bool TryWrite(int address, ReadOnlySpan<byte> data);
}

/// <summary>Constants shared by everything that handles a whole C64 memory image.</summary>
public static class C64
{
    /// <summary>64 KB.</summary>
    public const int RamSize = 0x10000;
}

/// <summary>A plain in-memory C64, used by the test harness and by design-time data.</summary>
public sealed class ArrayMemory : IC64Memory
{
    private readonly byte[] _ram;

    /// <summary>Wraps <paramref name="ram"/> (64 KB) without copying it.</summary>
    public ArrayMemory(byte[] ram)
    {
        if (ram.Length != C64.RamSize) throw new ArgumentException("A C64 image is exactly 64 KB.", nameof(ram));
        _ram = ram;
    }

    /// <summary>The backing image.</summary>
    public byte[] Ram => _ram;

    /// <summary>When true every read and write fails, as if the emulator had closed.</summary>
    public bool Broken { get; set; }

    /// <summary>Every write that succeeded, in order.</summary>
    public List<(int Address, byte[] Data)> Writes { get; } = new();

    /// <inheritdoc/>
    public bool TryRead(int address, Span<byte> buffer)
    {
        if (Broken || address < 0 || address + buffer.Length > C64.RamSize) return false;
        _ram.AsSpan(address, buffer.Length).CopyTo(buffer);
        return true;
    }

    /// <inheritdoc/>
    public bool TryWrite(int address, ReadOnlySpan<byte> data)
    {
        if (Broken || address < 0 || address + data.Length > C64.RamSize) return false;
        data.CopyTo(_ram.AsSpan(address));
        Writes.Add((address, data.ToArray()));
        return true;
    }
}
