using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace FormatCheck;

/// <summary>Counts checks and prints the ones that fail.</summary>
internal static class Check
{
    public static int Passed { get; private set; }
    public static int Failed { get; private set; }

    public static void That(bool condition, string what)
    {
        if (condition) { Passed++; return; }
        Failed++;
        Console.WriteLine("  FAIL " + what);
    }

    public static void Equal<T>(T expected, T actual, string what) =>
        That(EqualityComparer<T>.Default.Equals(expected, actual), $"{what}: expected {expected}, got {actual}");

    public static void Throws<T>(Action action, string what) where T : Exception
    {
        try { action(); That(false, what + ": nothing was thrown"); }
        catch (T) { That(true, what); }
    }
}

/// <summary>Builds C64 images that look like a game, without containing one.</summary>
internal static class Fake
{
    /// <summary>A 64 KB image with the game's signatures and the original bytes of every patch, and nothing else.</summary>
    public static byte[] Image(GameDefinition game)
    {
        var ram = new byte[C64.RamSize];
        foreach (var signature in game.Signatures) signature.Bytes.CopyTo(ram, signature.Address);
        foreach (var site in game.Patches.SelectMany(p => p.Sites)) site.Original.CopyTo(ram, site.Address);
        return ram;
    }

    /// <summary>A session attached to <see cref="Image"/>.</summary>
    public static (TrainerSession Session, ArrayMemory Memory) Session(GameDefinition game)
    {
        var memory = new ArrayMemory(Image(game));
        var session = new TrainerSession(game);
        Check.That(session.Attach(memory), game.Name + ": session attaches to an image of the game");
        return (session, memory);
    }
}

/// <summary>A made-up process: a few regions at chosen host addresses.</summary>
internal sealed class FakeHost : IHostMemory
{
    private readonly List<(ulong Base, byte[] Data, bool IsImage)> _regions = new();

    /// <summary>Host addresses at or above this can't be read, as if a page had been released.</summary>
    public ulong UnreadableFrom { get; set; } = ulong.MaxValue;

    public byte[] Add(ulong address, int size, bool isImage)
    {
        var data = new byte[size];
        _regions.Add((address, data, isImage));
        _regions.Sort((a, b) => a.Base.CompareTo(b.Base));
        return data;
    }

    public IEnumerable<HostRegion> WritableRegions() => _regions.Select(r => new HostRegion(r.Base, (ulong)r.Data.Length, r.IsImage));

    public int Read(ulong address, Span<byte> buffer)
    {
        if (address + (ulong)buffer.Length > UnreadableFrom) return 0;
        foreach (var (start, data, _) in _regions)
        {
            if (address < start || address >= start + (ulong)data.Length) continue;
            int offset = (int)(address - start), count = Math.Min(buffer.Length, data.Length - offset);
            data.AsSpan(offset, count).CopyTo(buffer);
            return count;
        }
        return 0;
    }
}
