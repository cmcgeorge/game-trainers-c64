namespace C64Trainers.Core.Memory;

/// <summary>A run of bytes that must sit at a fixed C64 address for the game to be recognised.</summary>
/// <param name="Address">C64 address.</param>
/// <param name="Bytes">Expected contents.</param>
public sealed record MemorySignature(int Address, byte[] Bytes)
{
    /// <summary>Builds a signature from a hex string.</summary>
    public MemorySignature(int address, string hex) : this(address, Convert.FromHexString(hex)) { }

    /// <summary>Whether a 64 KB image carries this signature.</summary>
    public bool Matches(ReadOnlySpan<byte> ram) => ram.Slice(Address, Bytes.Length).SequenceEqual(Bytes);
}

/// <summary>One committed, writable region of another process.</summary>
/// <param name="Base">Host address.</param>
/// <param name="Size">Length in bytes.</param>
/// <param name="IsImage">True when the region belongs to a loaded module (an .exe or .dll) rather than the heap.</param>
public readonly record struct HostRegion(ulong Base, ulong Size, bool IsImage);

/// <summary>The parts of a host process the locator needs; an interface so the tests can fake one.</summary>
public interface IHostMemory
{
    /// <summary>Committed, writable regions in ascending order.</summary>
    IEnumerable<HostRegion> WritableRegions();

    /// <summary>Reads up to <paramref name="buffer"/>.Length bytes and returns how many were read.</summary>
    int Read(ulong address, Span<byte> buffer);
}

/// <summary>
/// Finds the emulated 64 KB inside an emulator process.
/// </summary>
/// <remarks>
/// VICE keeps the C64's RAM in one contiguous 64 KB array in <c>x64sc.exe</c>'s own static data. Its host address
/// differs between builds and runs, but everything inside it is at its C64 address, so a single anchor fixes the
/// lot: a hit at host address H for a signature whose C64 address is A puts the array at H - A. The other
/// signatures then have to line up, which is what rejects a stray copy of the same code.
/// </remarks>
public static class RamLocator
{
    private const int ChunkSize = 1 << 20;

    /// <summary>
    /// Returns the host address of C64 address 0, or null if the game is not loaded.
    /// Module data is searched first, because that is where VICE keeps it and it is a fraction of the process.
    /// </summary>
    /// <exception cref="AmbiguousRamException">More than one complete copy was found, so none can be trusted.</exception>
    public static ulong? Find(IHostMemory host, IReadOnlyList<MemorySignature> signatures, CancellationToken ct = default)
    {
        if (signatures.Count < 2) throw new ArgumentException("At least two signatures are needed.", nameof(signatures));
        var regions = host.WritableRegions().ToList();
        return Scan(host, regions.Where(r => r.IsImage), signatures, ct)
            ?? Scan(host, regions.Where(r => !r.IsImage), signatures, ct);
    }

    private static ulong? Scan(IHostMemory host, IEnumerable<HostRegion> regions,
        IReadOnlyList<MemorySignature> signatures, CancellationToken ct)
    {
        var anchor = signatures[0];
        int overlap = anchor.Bytes.Length - 1;
        var buffer = new byte[ChunkSize + overlap];
        var found = new HashSet<ulong>();
        foreach (var region in regions)
        {
            for (ulong offset = 0; offset < region.Size; offset += ChunkSize)
            {
                ct.ThrowIfCancellationRequested();
                int want = (int)Math.Min((ulong)buffer.Length, region.Size - offset);
                int got = host.Read(region.Base + offset, buffer.AsSpan(0, want));
                var window = buffer.AsSpan(0, got);
                for (int at = 0; ;)
                {
                    int hit = window[at..].IndexOf(anchor.Bytes);
                    if (hit < 0) break;
                    ulong address = region.Base + offset + (ulong)(at + hit);
                    if (address >= (ulong)anchor.Address && Validate(host, address - (ulong)anchor.Address, signatures))
                        found.Add(address - (ulong)anchor.Address);
                    at += hit + 1;
                }
            }
        }
        if (found.Count > 1) throw new AmbiguousRamException(found.Count);
        return found.Count == 1 ? found.First() : null;
    }

    private static bool Validate(IHostMemory host, ulong ramBase, IReadOnlyList<MemorySignature> signatures)
    {
        var ram = new byte[C64.RamSize];
        return host.Read(ramBase, ram) == ram.Length && signatures.All(s => s.Matches(ram));
    }
}

/// <summary>Two or more complete copies of the game were found in one emulator.</summary>
public sealed class AmbiguousRamException(int count)
    : Exception($"Found {count} copies of the game in the emulator's memory, so it is not safe to write to either. Restart VICE and load the game again.");
