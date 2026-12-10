using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace FormatCheck;

/// <summary>Number formats, the RAM locator and the session engine.</summary>
internal static class CoreChecks
{
    public static void Codecs()
    {
        Check.Equal("123456", Convert.ToHexString(ValueCodec.BcdHighFirst(3).Encode(123_456)), "BCD, high pair first");
        Check.Equal("3412", Convert.ToHexString(ValueCodec.BcdLowFirst(2).Encode(1234)), "BCD, low pair first");
        Check.Equal("00000007060504", Convert.ToHexString(ValueCodec.Digits(7).Encode(7654)), "one digit per byte");
        Check.Equal("3412", Convert.ToHexString(ValueCodec.Word.Encode(0x1234)), "16-bit, low byte first");
        Check.Equal("1234", Convert.ToHexString(ValueCodec.WordHighFirst.Encode(0x1234)), "16-bit, high byte first");
        Check.Equal(0x270FL, ValueCodec.WordHighFirst.Decode(new byte[] { 0x27, 0x0F }), "16-bit, high byte first, read");
        Check.Equal("FF", Convert.ToHexString(ValueCodec.Byte.Encode(255)), "byte");
        Check.Equal(null, ValueCodec.BcdHighFirst(1).Decode(new byte[] { 0x3A }), "a hex digit isn't decimal");
        Check.Equal(null, ValueCodec.Digits(2).Decode(new byte[] { 1, 10 }), "ten isn't a digit");
        Check.Equal("303730303130", Convert.ToHexString(ValueCodec.CharDigits(6).Encode(70_010)), "one digit per byte, as characters");
        Check.Equal(null, ValueCodec.CharDigits(2).Decode("1:"u8), "':' isn't a digit character");
        Check.Equal(null, ValueCodec.CharDigits(2).Decode(new byte[] { 0x31, 0x2F }), "nor is the character before '0'");
        foreach (var (name, codec) in new[] { ("BCD high", ValueCodec.BcdHighFirst(3)), ("BCD low", ValueCodec.BcdLowFirst(2)), ("digits", ValueCodec.Digits(4)), ("characters", ValueCodec.CharDigits(6)), ("word", ValueCodec.Word), ("word, high first", ValueCodec.WordHighFirst), ("byte", ValueCodec.Byte) })
        {
            foreach (long value in new[] { 0, 1, 9, 10, codec.Capacity / 2, codec.Capacity - 1, codec.Capacity })
                Check.Equal(value, codec.Decode(codec.Encode(value)), $"{name} round-trips {value}");
            Check.Throws<ArgumentOutOfRangeException>(() => codec.Encode(codec.Capacity + 1), $"{name} refuses to overflow");
            Check.Throws<ArgumentOutOfRangeException>(() => codec.Encode(-1), $"{name} refuses a negative number");
        }
    }

    private static readonly MemorySignature[] Signatures =
    {
        new(0x1000, "A1B2C3D4E5F60718"), new(0x2000, "1122334455667788"),
    };

    private static void Place(byte[] region, int ramOffset)
    {
        foreach (var s in Signatures) s.Bytes.CopyTo(region, ramOffset + s.Address);
    }

    public static void Locator()
    {
        var host = new FakeHost();
        Place(host.Add(0x7FF6_0000_0000, 0x50000, isImage: true), 0x8A0);
        Check.Equal(0x7FF6_0000_08A0UL, RamLocator.Find(host, Signatures), "found at an odd offset in module data");

        host = new FakeHost();
        Place(host.Add(0x10000, 0x400000, isImage: false), 0x12340);
        Check.Equal(0x10000UL + 0x12340, RamLocator.Find(host, Signatures), "found on the heap when it isn't in a module");

        // The anchor must be seen wherever it falls across the 1 MB read boundary.
        for (int shift = -9; shift <= 2; shift++)
        {
            host = new FakeHost();
            int offset = (1 << 20) - 0x1000 + shift;
            Place(host.Add(0x100000, 0x300000, isImage: true), offset);
            Check.Equal(0x100000UL + (ulong)offset, RamLocator.Find(host, Signatures), $"anchor {shift} bytes from a read boundary");
        }

        host = new FakeHost();
        var region = host.Add(0x100000, 0x200000, isImage: true);
        Signatures[0].Bytes.CopyTo(region, 0x50000);
        Place(region, 0x100100);
        Check.Equal(0x200100UL, RamLocator.Find(host, Signatures), "a stray copy of the anchor is ignored");

        host = new FakeHost();
        region = host.Add(0x100000, 0x100000, isImage: true);
        Signatures[0].Bytes.CopyTo(region, 0x20000);
        Check.Equal(null, RamLocator.Find(host, Signatures), "the anchor alone isn't enough");
        Check.Equal(null, RamLocator.Find(new FakeHost(), Signatures), "nothing in an empty process");

        host = new FakeHost();
        Signatures[0].Bytes.CopyTo(host.Add(0x200, 0x20000, isImage: true), 0);
        Check.Equal(null, RamLocator.Find(host, Signatures), "an anchor too close to address zero doesn't wrap round");

        host = new FakeHost();
        Place(host.Add(0x100000, 0x40000, isImage: true), 0x10000);
        host.UnreadableFrom = 0x110000 + 0x8000;
        Check.Equal(null, RamLocator.Find(host, Signatures), "an image that can't be read in full is refused");

        host = new FakeHost();
        Place(host.Add(0x100000, 0x20000, isImage: true), 0x100);
        Place(host.Add(0x900000, 0x20000, isImage: true), 0x100);
        Check.Throws<AmbiguousRamException>(() => RamLocator.Find(host, Signatures), "two complete copies are refused");

        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        Check.Throws<OperationCanceledException>(() => RamLocator.Find(host, Signatures, cancelled.Token), "searching can be cancelled");
        Check.Throws<ArgumentException>(() => RamLocator.Find(host, Signatures.Take(1).ToList()), "one signature isn't enough to search with");
    }

    public static void Sessions()
    {
        var score = new GameField("score", "Score", 0x3000, ValueCodec.BcdLowFirst(2), 0, 500_000, "") { Scale = 100 };
        var lives = new GameField("lives", "Lives", 0x3010, ValueCodec.Byte, 1, 9, "");
        var shown = new GameField("shown", "Shown", 0x3020, ValueCodec.Byte, 0, 9, "") { ReadOnly = true };
        var patch = new GamePatch("p", "P", "", new PatchSite(0x4000, "CE0030", "AD0030"), new PatchSite(0x4100, "C6FE", "EAEA"));
        var flags = new GameFlags("F", 0x3030, new GameFlag[] { new(0x02, "two"), new(0x40, "forty") }, "");
        var game = new GameDefinition("Test", "", 2, Signatures, new[] { score, lives, shown }, new[] { patch }, Array.Empty<GameAction>(), Array.Empty<string>()) { Flags = new[] { flags } };

        var empty = new TrainerSession(game);
        Check.That(!empty.Attach(new ArrayMemory(new byte[C64.RamSize])), "doesn't attach to a machine without the game");
        Check.That(!empty.IsAttached && !empty.Set(lives, 5) && !empty.Tick(), "does nothing while detached");

        var (session, memory) = Fake.Session(game);
        Check.That(session.Set(lives, 5) && memory.Ram[0x3010] == 5, "sets a value");
        Check.That(session.Set(lives, 99) && memory.Ram[0x3010] == 9, "limits a value that is too big");
        Check.That(session.Set(lives, 0) && memory.Ram[0x3010] == 1, "limits a value that is too small");
        Check.That(session.Set(score, 123_456) && session.Read(score) == 123_400, "rounds to the game's own units");
        Check.That(!session.Set(shown, 3) && memory.Ram[0x3020] == 0, "doesn't write a read-only field");

        memory.Writes.Clear();
        session.Freeze(lives, 7);
        Check.That(session.Tick() && memory.Ram[0x3010] == 7, "freezing writes the value");
        memory.Writes.Clear();
        session.Tick();
        Check.Equal(0, memory.Writes.Count, "a frozen value that hasn't changed isn't rewritten");
        memory.Ram[0x3010] = 2;
        session.Tick();
        Check.Equal((byte)7, memory.Ram[0x3010], "a frozen value is put back");
        session.Set(lives, 4);
        session.Tick();
        Check.Equal((byte)4, memory.Ram[0x3010], "setting a frozen value freezes the new one");
        session.Unfreeze(lives);
        memory.Ram[0x3010] = 1;
        session.Tick();
        Check.Equal((byte)1, memory.Ram[0x3010], "unfreezing lets it change");
        session.Freeze(shown, 3);
        Check.Equal(null, session.FrozenValue(shown), "a read-only field can't be frozen");

        Check.Equal(PatchState.Off, patch.GetState(memory.Ram), "patch starts off");
        Check.Equal(PatchState.On, session.SetPatch(patch, true), "patch goes on");
        Check.That(memory.Ram[0x4000] == 0xAD && memory.Ram[0x4101] == 0xEA, "both sites are changed");
        memory.Ram[0x4000] = 0xCE;
        Check.Equal(PatchState.Partial, patch.GetState(memory.Ram), "half a patch is reported as such");
        session.Tick();
        Check.Equal(PatchState.On, patch.GetState(memory.Ram), "a patch the game has reloaded over is re-applied");
        memory.Ram[0x4000] = 0x60;
        session.Tick();
        Check.That(memory.Ram[0x4000] == 0x60 && patch.GetState(memory.Ram) == PatchState.On, "unfamiliar code is left alone");
        session.SetPatch(patch, false);
        Check.That(memory.Ram[0x4000] == 0x60 && memory.Ram[0x4100] == 0xC6, "turning off restores only what was patched");
        memory.Ram[0x4100] = 0x60;
        Check.Equal(PatchState.Unknown, patch.GetState(memory.Ram), "no recognised code at all");

        memory.Ram[0x3030] = 0x81;
        session.SetFlag(flags, flags.Items[1], true);
        Check.Equal((byte)0xC1, memory.Ram[0x3030], "setting a flag keeps the others");
        session.SetFlag(flags, flags.Items[1], false);
        Check.Equal((byte)0x81, memory.Ram[0x3030], "clearing a flag keeps the others");

        // Another program is loaded between two polls: nothing may be written to it.
        session.Freeze(lives, 9);
        memory.Ram[0x2000] ^= 0xFF;
        memory.Ram[0x3010] = 3;
        memory.Writes.Clear();
        Check.That(!session.Set(lives, 8) && !session.Write(0x3010, 8) && !session.SetFlag(flags, flags.Items[0], true), "writes are refused once the game has gone");
        session.SetPatch(patch, true);
        Check.That(!session.Tick() && !session.IsAttached && memory.Writes.Count == 0 && memory.Ram[0x3010] == 3, "and the session lets go without touching anything");
        memory.Ram[0x2000] ^= 0xFF;
        memory.Ram[0x4100] = 0xC6;
        memory.Ram[0x4000] = 0xCE;
        Check.That(session.Attach(memory) && session.Tick() && memory.Ram[0x3010] == 9 && patch.GetState(memory.Ram) == PatchState.On, "after a reload the player's choices come back");
        memory.Broken = true;
        Check.That(!session.Tick() && !session.IsAttached, "notices that the emulator has closed");

        Check.Throws<ArgumentException>(() => _ = new PatchSite(0, "EAEA", "EA"), "a patch can't change length");
        Check.Throws<ArgumentException>(() => _ = new ArrayMemory(new byte[10]), "an image must be 64 KB");
    }
}
