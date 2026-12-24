using BardsTaleTrainer.Game;
using CentauriAllianceTrainer.Game;
using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;
using GhostbustersTrainer.Game;
using GhostsNGoblinsTrainer.Game;
using JetSetWillyTrainer.Game;
using KaneTrainer.Game;
using KarateChampTrainer.Game;
using KaratekaTrainer.Game;
using KilledUntilDeadTrainer.Game;
using KungFuMasterTrainer.Game;
using LastNinjaTrainer.Game;
using MasterOfMagicTrainer.Game;
using MovieMonsterTrainer.Game;
using PhantomsOfTheAsteroidTrainer.Game;
using PitstopIITrainer.Game;
using RaidOverMoscowTrainer.Game;
using TransformersTrainer.Game;

namespace FormatCheck;

/// <summary>Every game definition and the features particular to each.</summary>
internal static class GameChecks
{
    public static readonly GameDefinition[] All =
    {
        GhostbustersGame.Definition,
        PhantomsGame.Definition,
        RaidOverMoscowGame.Definition,
        KungFuMasterGame.Definition,
        MasterOfMagicGame.Definition,
        BardsTaleGame.Definition,
        KaneGame.Definition,
        KaratekaGame.Definition,
        MovieMonsterGame.Definition,
        TransformersGame.Definition,
        JetSetWillyGame.Definition,
        CentauriAllianceGame.Definition,
        KilledUntilDeadGame.Definition,
        GhostsNGoblinsGame.Definition,
        KarateChampGame.Definition,
        PitstopIIGame.Definition,
        LastNinjaGame.Definition,
    };

    /// <summary>Rules every definition must obey.</summary>
    public static void Definitions()
    {
        foreach (var game in All)
        {
            Check.That(game.Signatures.Count >= 3 && game.Signatures.All(s => s.Bytes.Length >= 12), game.Name + ": enough signatures, each long enough");
            Check.That(game.JoystickPort is null or 1 or 2, game.Name + ": joystick port");
            Check.Equal(game.Fields.Count, game.Fields.Select(f => f.Key).Distinct().Count(), game.Name + ": field keys are unique");
            Check.Equal(game.Patches.Count, game.Patches.Select(p => p.Key).Distinct().Count(), game.Name + ": patch keys are unique");

            var sites = game.Patches.SelectMany(p => p.Sites).ToList();
            // A patch inside a signature would make the trainer stop recognising the game it had just patched.
            var changed = sites.SelectMany(s => Enumerable.Range(s.Address, s.Original.Length)).ToList();
            changed.AddRange(game.Fields.SelectMany(f => Enumerable.Range(f.Address, f.Codec.Length)));
            changed.AddRange(game.Flags.Select(f => f.Address));
            Check.Equal(changed.Count, changed.Distinct().Count(), game.Name + ": nothing the trainer writes overlaps");
            Check.That(!game.Signatures.Any(s => changed.Any(a => a >= s.Address && a < s.Address + s.Bytes.Length)), game.Name + ": signatures are never written to");

            foreach (var site in sites)
                Check.That(site.Original.Length == site.Patched.Length && !site.Original.SequenceEqual(site.Patched), $"{game.Name}: patch at ${site.Address:X4} changes something");
            foreach (var field in game.Fields)
            {
                foreach (long value in new[] { field.Minimum, field.Maximum })
                {
                    long allowed = field.Clamp(value);
                    var ram = new byte[C64.RamSize];
                    field.Encode(value).CopyTo(ram, field.Address);
                    Check.Equal(allowed, field.Read(ram), $"{game.Name}: {field.Name} round-trips {value}");
                }
                Check.That(field.Help.Length > 0, $"{game.Name}: {field.Name} is explained");
            }
            var (session, memory) = Fake.Session(game);
            foreach (var patch in game.Patches)
            {
                Check.Equal(PatchState.On, session.SetPatch(patch, true), $"{game.Name}: '{patch.Name}' goes on");
                Check.That(session.Tick(), $"{game.Name}: still recognised with '{patch.Name}' on");
            }
            foreach (var patch in game.Patches) session.SetPatch(patch, false);
            Check.That(memory.Ram.SequenceEqual(Fake.Image(game)), game.Name + ": turning every cheat off restores every byte");
        }
        for (int i = 0; i < All.Length; i++)
            for (int j = 0; j < All.Length; j++)
                Check.Equal(i == j, All[i].Matches(Fake.Image(All[j])), $"{All[i].Name} trainer and {All[j].Name}");
    }

    public static async Task Ghostbusters()
    {
        var game = GhostbustersGame.Definition;
        GameAction restock = game.Actions[0], rich = game.Actions[1], finale = game.Actions[2];
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;

        await restock.Run(session, default);
        Check.That(ram[0x3D] == 3 && ram[0x3E] == 0x99 && ram[0x6A] == 5 && ram[0x6B] == 5 && ram[0x69] == 5 && ram[0x6D] == 8, "restock");
        await rich.Run(session, default);
        Check.Equal("999999", Convert.ToHexString(ram, 0x57, 3), "rich");

        ram[GhostbustersGame.SceneAddress] = 0x0F;
        Check.That((await finale.Run(session, default)).Contains("first") && ram[0x5B] == 0, "finale refused in the shop");
        ram[GhostbustersGame.SceneAddress] = 0x12;
        session.SetPatch(game.Patch("energy"), true);
        Check.That((await finale.Run(session, default)).Contains("Turn off") && ram[0x5B] == 0, "finale refused while energy can't rise");
        session.SetPatch(game.Patch("energy"), false);
        session.Freeze(game.Field("pk"), 10);
        Check.That((await finale.Run(session, default)).Contains("Unfreeze") && ram[0x5B] == 0, "finale refused while energy is frozen");
        session.Unfreeze(game.Field("pk"));
        await finale.Run(session, default);
        Check.That(ram[0x5B] == 0x99 && ram[0x5A] == 0x90 && ram[0x57] == 0x99, "finale raises energy and leaves enough money alone");
        new byte[] { 0x01, 0x00, 0x00 }.CopyTo(ram, 0x51);
        new byte[] { 0x00, 0x99, 0x00 }.CopyTo(ram, 0x57);
        Check.That((await finale.Run(session, default)).Contains("raised") && Convert.ToHexString(ram, 0x57, 3) == "010000", "finale tops up the money to the starting balance");
        ram[GhostbustersGame.SceneAddress] = GhostbustersGame.FinaleScene;
        Check.That((await finale.Run(session, default)).Contains("already"), "finale isn't started twice");
        memory.Broken = true;
        Check.That((await finale.Run(session, default)).Contains("no longer") && (await restock.Run(session, default)).Contains("no longer"), "actions notice that the game has gone");
    }

    public static async Task RaidOverMoscow()
    {
        var game = RaidOverMoscowGame.Definition;
        var time = game.Field("time");
        Check.That(time.Clamp(575) == 559 && time.Clamp(957) == 957 && time.Clamp(5000) == 959 && time.Clamp(60) == 59, "time limit has no 75th second");

        var jump = game.Actions[0];
        var (session, memory) = Fake.Session(game);
        Check.That((await jump.Run(session, default)).Contains("left them alone") && memory.Writes.Count == 0, "jump refused when the shortcut code isn't there");

        RaidOverMoscowGame.ShortcutCode.CopyTo(memory.Ram, RaidOverMoscowGame.ShortcutAddress);
        Check.That((await jump.Run(session, default)).Contains("Nothing happened"), "jump reports when the map isn't running");
        Check.That(Restored(memory), "and puts the code back");

        // A stand-in for the map screen: run the patched LDA/STA as the 6510 would.
        foreach (var (action, code) in game.Actions.Zip(new byte[] { 0xC0, 0x82, 0x81, 0x88 }))
        {
            using var stop = new CancellationTokenSource();
            byte seen = 0;
            var machine = Task.Run(async () =>
            {
                var ram = memory.Ram;
                while (!stop.IsCancellationRequested)
                {
                    if (ram[0x9EBF] == 0xA9 && ram[0x9EC1] == 0x8D) ram[ram[0x9EC2] | ram[0x9EC3] << 8] = seen = ram[0x9EC0];
                    await Task.Delay(5);
                }
            });
            string said = await action.Run(session, default);
            stop.Cancel();
            await machine;
            Check.That(said.StartsWith("Going to") && seen == code, $"{action.Name}: {said}");
            Check.That(Restored(memory), action.Name + " puts the code back");
        }

        using var cancelled = new CancellationTokenSource(60);
        try { await jump.Run(session, cancelled.Token); } catch (OperationCanceledException) { }
        Check.That(Restored(memory), "a cancelled jump puts the code back");
    }

    private static bool Restored(ArrayMemory memory) =>
        memory.Ram.AsSpan(RaidOverMoscowGame.ShortcutAddress, 5).SequenceEqual(RaidOverMoscowGame.ShortcutCode) && memory.Ram[RaidOverMoscowGame.MarkerAddress] == 0;

    public static async Task Phantoms()
    {
        var game = PhantomsGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;

        // A little world: every map cell is block 1 (empty) except one cell of block 2 (solid).
        for (int row = 0; row < 128; row++)
        {
            int at = 0xE000 + row * 64;
            (ram[0x42FC + row], ram[0x437C + row]) = ((byte)at, (byte)(at >> 8));
            ram.AsSpan(at, 64).Fill(1);
        }
        (ram[0x43FC + 1], ram[0x44FC + 1], ram[0x43FC + 2], ram[0x44FC + 2]) = (0x00, 0xB8, 0x80, 0xB8);
        ram.AsSpan(0xB880, 80).Fill(0x33);
        ram[0xE000 + 10 * 64 + 5] = 2;
        for (int i = 0; i < AsteroidMap.ItemCount; i++)
        {
            (ram[0x6489 + i], ram[0x64F3 + i]) = ((byte)(i % 50 + 1), (byte)(i % 10));
            (ram[0x6631 + i], ram[0x669B + i]) = ((byte)(i + 4), (byte)(i % 8));
            ram[0x67D9 + i] = 1;
            (ram[0x6843 + i], ram[0x68AD + i]) = ((byte)i, 0xB9);
            ram[0xB900 + i] = 0x61;
            ram[0x6917 + i] = (byte)i;
        }
        new byte[] { 4, 29, 7, 30 }.CopyTo(ram, 0xAA);
        ram[0x8C] = 36;
        Teleporter.OriginalHook.CopyTo(ram, Teleporter.HookAddress);

        var characters = AsteroidMap.ReadCharacters(ram);
        Check.Equal(640 * 1024, characters.Length, "map size");
        Check.That(characters[80 * 640 + 50] == 0x33 && characters[87 * 640 + 59] == 0x33 && characters[88 * 640 + 59] == 0 && characters[87 * 640 + 60] == 0 && characters[80 * 640 + 49] == 0, "a block lands on its own cells and no others");
        Check.Equal(80, characters.Count(c => c != 0), "and only once");
        Check.Equal(new MapPoint(294 + 20, 247 + 8), AsteroidMap.ReadPlayer(ram), "player position");
        ram[0xAA] = 12;
        Check.Equal(null, AsteroidMap.ReadPlayer(ram), "no player between games");
        ram[0xAA] = 4;

        Check.That(AsteroidMap.HasRoom(characters, new(200, 200)), "room in the open");
        Check.That(!AsteroidMap.HasRoom(characters, new(61, 84)) && AsteroidMap.HasRoom(characters, new(62, 84)) && !AsteroidMap.HasRoom(characters, new(48, 84)) && AsteroidMap.HasRoom(characters, new(47, 84)), "no room within two characters of rock");
        Check.That(!AsteroidMap.HasRoom(characters, new(1, 200)) && !AsteroidMap.HasRoom(characters, new(200, 1023)), "no room off the map");

        var items = AsteroidMap.ReadItems(ram);
        Check.That(items.Count(i => i.Kind == AsteroidItemKind.Uranium) == 36 && items.Count(i => i.Kind == AsteroidItemKind.Fuel) == 20
            && items.Count(i => i.Kind == AsteroidItemKind.Energy) == 30 && items.Count(i => i.Kind == AsteroidItemKind.Oxygen) == 20, "objects of each kind");
        Check.Equal(new MapPoint(1 * 10 + 20, 4 * 8 + 9), new MapPoint(items[0].X, items[0].Y), "object position");

        // Teleporting: the routine must be whole before the hook, and the request must come last.
        Check.Equal(46, Teleporter.Routine.Length, "the routine fills its gap exactly");
        Check.Equal((byte)(Teleporter.Routine.Length - 3 - 5), Teleporter.Routine[4], "its first branch reaches the final jump");
        memory.Writes.Clear();
        Check.That((await Teleporter.GoTo(session, new(300, 300)))?.Contains("didn't respond") == true, "a game that isn't running is reported");
        var order = memory.Writes.Select(w => w.Address).ToList();
        Check.That(order.IndexOf(Teleporter.RoutineAddress) < order.IndexOf(Teleporter.HookAddress) && order.IndexOf(Teleporter.HookAddress) < order.IndexOf(Teleporter.DestinationAddress), "routine, then hook, then destination");
        Check.Equal(0, ram[Teleporter.RequestAddress], "an unanswered request is withdrawn");
        Check.Equal("9C7E", Convert.ToHexString(ram, Teleporter.HookAddress + 1, 2), "the hook points at the routine");

        using (var stop = new CancellationTokenSource())
        {
            var machine = Task.Run(async () =>
            {
                while (!stop.IsCancellationRequested)
                {
                    if (ram[0x3F6] != 0) { ram.AsSpan(0x3F0, 4).CopyTo(ram.AsSpan(0xAA)); ram[0x3F6] = 0; }
                    await Task.Delay(5);
                }
            });
            memory.Writes.Clear();
            Check.Equal(null, await Teleporter.GoTo(session, new(317, 305)), "teleport to a point");
            Check.Equal(new MapPoint(317, 305), AsteroidMap.ReadPlayer(ram), "and the player is there");
            Check.That(memory.Writes.All(w => w.Address is Teleporter.DestinationAddress or Teleporter.RequestAddress), "the routine is only installed once");
            Check.Equal(null, await Teleporter.GoToItem(session, 8), "teleport to an object");
            Check.Equal(new MapPoint(9 * 10 + 8 + 2, 12 * 8 + 0), AsteroidMap.ReadCorner(ram), "in the middle of its pick-up range");
            await Teleporter.GoToItem(session, 5);
            Check.Equal(new MapPoint(6 * 10 + 5 + 2, 9 * 8 + 5 + 1), AsteroidMap.ReadCorner(ram), "or at its own landing place");
            Check.Equal(null, await Teleporter.GoToExit(session), "teleport to the exit");
            Check.Equal(new MapPoint(535, 872), AsteroidMap.ReadCorner(ram), "onto the middle of the pad");
            Check.That((await Teleporter.GoTo(session, new(5, 300)))?.Contains("edge") == true, "not off the edge");

            string said = await game.Actions[1].Run(session, default);
            Check.That(said.StartsWith("Sent you"), "next uranium: " + said);
            said = await game.Actions[3].Run(session, default);
            Check.That(said.Contains("won't work until you find the other 36"), "exit too early: " + said);
            said = await game.Actions[2].Run(session, default);
            Check.That(said.Contains("36 pieces") && ram[0x8C] == 0 && ram.AsSpan(0x67D9, 36).IndexOfAnyExcept((byte)0) < 0 && ram[0x67D9 + 36] == 1, "collect all: " + said);
            Check.That(ram.AsSpan(0xB900, 36).IndexOfAnyExcept((byte)0) < 0 && ram[0xB900 + 36] == 0x61 && ram.AsSpan(0x6F0, 36).IndexOfAnyExcept((byte)0x97) < 0, "tiles erased and panel filled");
            Check.That((await game.Actions[2].Run(session, default)).Contains("none left") && (await game.Actions[1].Run(session, default)).Contains("all the uranium"), "nothing left to collect");
            Check.That((await game.Actions[3].Run(session, default)).Contains("Well done"), "exit with everything");
            stop.Cancel();
            await machine;
        }

        var (other, different) = Fake.Session(game);
        different.Ram[Teleporter.RoutineAddress + 3] = 0x77;
        different.Writes.Clear();
        Check.That(Teleporter.Install(other)?.Contains("left alone") == true && different.Writes.Count == 0, "won't overwrite code in the gap");
        different.Ram[Teleporter.RoutineAddress + 3] = 0;
        different.Ram[Teleporter.HookAddress] = 0x4C;
        Check.That(Teleporter.Install(other)?.Contains("different main loop") == true && different.Writes.Count == 0, "won't hook an unfamiliar main loop");
    }

    public static async Task KungFuMaster()
    {
        var game = KungFuMasterGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;

        string refill = await game.Actions[0].Run(session, default);
        Check.That(refill.Contains("36") && ram[0x0545] == 36 && ram[0x052B] == 0x00 && ram[0x052C] == 0x20, "refill energy and clock");

        ram[KungFuMasterGame.BossSlotAddress] = 0xFF;
        Check.That((await game.Actions[1].Run(session, default)).Contains("No floor boss"), "no boss yet");
        ram[KungFuMasterGame.BossSlotAddress] = 3;
        ram[KungFuMasterGame.EntityEnergyBase + 3] = 16;
        string boss = await game.Actions[1].Run(session, default);
        Check.That(boss.Contains("Boss") && ram[KungFuMasterGame.EntityEnergyBase + 3] == 1, "weaken boss");

        string f5 = await game.Actions[6].Run(session, default);
        Check.That(f5.Contains("Floor 5 is set") && ram[0x0542] == 5 && ram[0x0543] == 5, "select floor 5");

        memory.Broken = true;
        Check.That((await game.Actions[0].Run(session, default)).Contains("no longer"), "notices game stopped");
    }

    public static async Task MasterOfMagic()
    {
        var game = MasterOfMagicGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;

        await game.Actions[0].Run(session, default);
        Check.That(ram[0x4EC5] == 30 && ram[0x4E85] == 30 && ram[0x4F46] == 30 && ram[0x4F05] == 30, "refill body and mind");

        await game.Actions[1].Run(session, default);
        // $4ADA is object 25's place (in a container, worn), not a capacity: empowering must leave it alone.
        Check.That(ram[0x4D89] == 200 && ram[0x4DC7] == 200 && ram[0x4E05] == 200 && ram[0x4ADA] == 0, "empower hero");

        ram[MasterOfMagicGame.AmuletXAddress] = 31;
        ram[MasterOfMagicGame.AmuletYAddress] = 150;
        // Before a game the player's position reads 0, 0, and nothing is moved or ended.
        foreach (int i in new[] { 2, 3, 4, 5 })
            Check.That((await game.Actions[i].Run(session, default)).Contains("Start a game"), $"'{game.Actions[i].Name}' waits for a game");
        Check.That(ram[MasterOfMagicGame.AmuletXAddress] == 31 && ram[MasterOfMagicGame.QuestAddress] == 0, "nothing written before a game");

        ram[0x3F70] = 123;
        ram[0x3FB0] = 148;
        await game.Actions[2].Run(session, default);
        Check.That(ram[MasterOfMagicGame.AmuletXAddress] == 0 && ram[MasterOfMagicGame.AmuletYAddress] == 0, "claim amulet");

        await game.Actions[3].Run(session, default);
        Check.That(ram[0x3F70] == 31 && ram[0x3FB0] == 150, "teleport to amulet chamber");

        await game.Actions[4].Run(session, default);
        Check.That(ram[0x3F70] == 119 && ram[0x3FB0] == 150, "teleport to the pedestal, where $1B7F looks for the player");

        await game.Actions[5].Run(session, default);
        Check.Equal(MasterOfMagicGame.QuestDone, ram[MasterOfMagicGame.QuestAddress], "finish the quest");

        memory.Broken = true;
        Check.That((await game.Actions[0].Run(session, default)).Contains("no longer"), "notices game stopped");
    }

    /// <summary>
    /// St, IQ, Dx, Cn, Lk and the starting hits from a Bard's Tale record's four attribute bytes, unpacked the way
    /// the game's own $43A6 does it: three values in two bytes, five bits, five bits split 3 + 2, then five bits.
    /// </summary>
    public static int[] BardsTaleAttributes(byte[] r, int at) => new[]
    {
        r[at] >> 3, (r[at] & 7) << 2 | r[at + 1] >> 6, r[at + 1] & 0x1F,
        r[at + 2] >> 3, (r[at + 2] & 7) << 2 | r[at + 3] >> 6, r[at + 3] & 0x1F,
    };

    public static async Task BardsTale()
    {
        var game = BardsTaleGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;

        Check.That((await game.Actions[0].Run(session, default)).Contains("no one"), "no party loaded yet");

        // Populate two active slots at $CB80 and $CC00
        int s1 = BardsTaleGame.Record(0);
        int s2 = BardsTaleGame.Record(1);
        ram[s1] = 0xC8;
        ram[s1 + 0x30] = 0x01; ram[s1 + 0x31] = 50;
        ram[s1 + 0x32] = 0x00; ram[s1 + 0x33] = 10;
        ram[s1 + 0x34] = 0x00; ram[s1 + 0x35] = 40;
        ram[s1 + 0x36] = 0x00; ram[s1 + 0x37] = 5;
        ram[s1 + 0x3E] = 3;
        ram[s2] = 0xC5;
        ram[s2 + 0x30] = 0x01; ram[s2 + 0x31] = 0x00;

        string heal = await game.Actions[0].Run(session, default);
        Check.That(heal.Contains("2 member") && ram[s1 + 0x3E] == 0 && game.Field("hits1").Read(ram) == 306 && game.Field("sp1").Read(ram) == 40 && game.Field("hits2").Read(ram) == 256,
            "heal and cure party, with hits high byte first");

        await game.Actions[1].Run(session, default);
        Check.That(ram[s1 + 0x30] == 0x27 && ram[s1 + 0x31] == 0x0F && game.Field("hits1").Read(ram) == 9_999 && game.Field("sp1").Read(ram) == 9_999, "9999 hits and sppt");

        await game.Actions[2].Run(session, default);
        Check.Equal(1_000_000L, game.Field("gold").Read(ram), "1,000,000 gold");
        Check.Equal(1_000_000L, game.Field("xp2").Read(ram), "1,000,000 xp");

        // La Fanta's bytes from the disk, and what the game's own sheet showed for them.
        Check.That(BardsTaleAttributes(new byte[] { 0x7C, 0x0E, 0x73, 0xD3 }, 0).SequenceEqual(new[] { 15, 16, 14, 14, 15, 19 }), "attributes unpack as the game's own sheet shows them");
        new byte[] { 0x7C, 0x2E, 0x73, 0xD3 }.CopyTo(ram, s1 + 0x10);
        await game.Actions[3].Run(session, default);
        Check.That(BardsTaleAttributes(ram, s1 + 0x10).SequenceEqual(new[] { 18, 18, 18, 18, 18, 19 }) && (ram[s1 + 0x11] & 0x20) != 0 && ram[s1 + 0x40] == 7 && ram[s1 + 0x43] == 7,
            "attributes 18, starting hits and the spare bit kept, spell levels 7: " + Convert.ToHexString(ram, s1 + 0x10, 4));

        memory.Broken = true;
        Check.That((await game.Actions[0].Run(session, default)).Contains("no longer"), "notices game stopped");
    }

    public static async Task Kane()
    {
        var game = KaneGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction nine = game.Actions[0], refill = game.Actions[1], lastBadGuy = game.Actions[2], finishRide = game.Actions[3];

        Check.That((await nine.Run(session, default)).Contains("nine") && ram[0x8FAC] == 9, "nine lives");
        KaneGame.BirdLabel.CopyTo(ram, KaneGame.PanelLabelAddress);
        ram[KaneGame.SceneAddress] = KaneGame.PlainsScene;
        Check.That((await nine.Run(session, default)).Contains("resets"), "nine lives warns that the bird hunt resets them");
        Check.That((await refill.Run(session, default)).Contains("ten") && ram[0x8FB0] == 0x10, "refill arrows, in packed decimal");

        Check.That((await lastBadGuy.Run(session, default)).Contains("only works") && ram[KaneGame.KilledAddress] == 0, "last bad guy refused outside the gunfight");
        ram[KaneGame.SceneAddress] = KaneGame.GunfightScene;
        KaneGame.GunfightLabel.CopyTo(ram, KaneGame.PanelLabelAddress);
        Check.That((await lastBadGuy.Run(session, default)).Contains("one bad guy") && ram[KaneGame.KilledAddress] == 0x11 && ram[KaneGame.LeftAddress] == 1, "last bad guy");

        Check.That((await finishRide.Run(session, default)).Contains("only works") && ram[KaneGame.RiddenAddress + 1] == 0, "finish refused outside the ride");
        ram[KaneGame.SceneAddress] = KaneGame.PlainsScene;
        Check.That((await finishRide.Run(session, default)).Contains("only works"), "finish refused in the bird hunt");
        KaneGame.RideLabel.CopyTo(ram, KaneGame.RideLabelAddress);
        Check.That((await finishRide.Run(session, default)).Contains("3.99") && ram[KaneGame.RiddenAddress] == 0x99 && ram[KaneGame.RiddenAddress + 1] == 0x03, "finish the ride");

        var clock = game.Field("clock");
        Check.That(clock.Clamp(175) == 159 && clock.Clamp(140) == 140 && clock.Clamp(1000) == 959, "ride clock has no 75th second");

        memory.Broken = true;
        Check.That((await nine.Run(session, default)).Contains("no longer") && (await lastBadGuy.Run(session, default)).Contains("no longer"), "notices game stopped");
    }

    public static async Task Karateka()
    {
        var game = KaratekaGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction refill = game.Actions[0], full = game.Actions[1], weaken = game.Actions[2];

        Check.That((await refill.Run(session, default)).Contains("No fight") && ram[0xB6] == 0, "refill refused between fights");
        Check.That((await weaken.Run(session, default)).Contains("no one") && memory.Writes.Count == 0, "weaken refused with no opponent");

        (ram[0xB0], ram[0xB6], ram[0xB1], ram[0xB7], ram[KaratekaGame.OpponentAliveAddress]) = (10, 3, 18, 18, 1);
        Check.That((await refill.Run(session, default)).Contains("10") && ram[0xB6] == 10, "refill to the current maximum");
        Check.That((await weaken.Run(session, default)).Contains("one arrow") && ram[0xB7] == 1, "weaken leaves one arrow");
        await full.Run(session, default);
        Check.That(ram[0xB0] == 14 && ram[0xB6] == 14, "full strength raises the maximum to 14");
        (ram[0xB0], ram[0xB6]) = (23, 5);
        await full.Run(session, default);
        Check.That(ram[0xB0] == 23 && ram[0xB6] == 23, "full strength never lowers a bigger maximum");

        Check.That(game.Fields.All(f => f.Minimum >= 1), "no energy can be set to 0, where blows stop landing");

        memory.Broken = true;
        Check.That((await refill.Run(session, default)).Contains("no longer") && (await weaken.Run(session, default)).Contains("no longer"), "notices game stopped");
    }

    public static async Task MovieMonster()
    {
        var game = MovieMonsterGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction endurance = game.Actions[0], recharge = game.Actions[1], objective = game.Actions[2];

        await endurance.Run(session, default);
        Check.That(ram[0xB6] == 0xFF && ram[0xB7] == 0xFF, "full endurance");
        await recharge.Run(session, default);
        Check.That(ram[0x709E] == 100 && ram[0x709F] == 100 && ram[0x70A0] == 100, "recharge special actions");

        (ram[MovieMonsterGame.ObjectiveAddress], ram[0xB8]) = (MovieMonsterGame.Lunch, 200);
        Check.That((await objective.Run(session, default)).StartsWith("Lunch: done") && ram[MovieMonsterGame.ObjectiveMetAddress] == 0xFF && ram[0xB8] == 0, "lunch eaten");
        Check.That((await objective.Run(session, default)).Contains("already"), "objective not met twice");
        (ram[MovieMonsterGame.ObjectiveAddress], ram[MovieMonsterGame.ObjectiveMetAddress], ram[0xB8]) = (3, 0, 0);
        Check.That((await objective.Run(session, default)).StartsWith("Destroy landmark: done") && ram[MovieMonsterGame.ObjectiveMetAddress] == 0xFF, "landmark counted as destroyed");

        memory.Broken = true;
        Check.That((await objective.Run(session, default)).Contains("no longer") && (await endurance.Run(session, default)).Contains("no longer"), "notices game stopped");
    }

    public static async Task Transformers()
    {
        var game = TransformersGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction repair = game.Actions[0], clock = game.Actions[1];

        ram[TransformersGame.RobotAddress] = 6;
        Check.That((await repair.Run(session, default)).Contains("No Autobot") && ram[0x8EF7] == 0, "repair refused with no Autobot in play");
        ram[TransformersGame.RobotAddress] = 4;
        (ram[TransformersGame.ShieldsMaxTable + 4], ram[TransformersGame.FirepowerMaxTable + 4], ram[TransformersGame.StrengthMaxTable + 4]) = (127, 102, 127);
        (ram[0x8EF7], ram[0x8EF1], ram[0x8EF4], ram[0x8EF5]) = (3, 1, 2, 0x80);
        string said = await repair.Run(session, default);
        Check.That(said.Contains("127") && ram[0x8EF7] == 127 && ram[0x8EF1] == 102 && ram[0x8EF4] == 127 && ram[0x8EF5] == 0, "repair to the Autobot's own maximum: " + said);

        new byte[] { 0x29, 0x41 }.CopyTo(ram, 0xC8A6);
        await clock.Run(session, default);
        Check.That(ram[0xC8A6] == 0 && ram[0xC8A7] == 0, "clock back to 0:00");
        Check.That(game.Field("clock").Clamp(1275) == 1259, "clock has no 75th second");

        memory.Broken = true;
        Check.That((await repair.Run(session, default)).Contains("no longer"), "notices game stopped");
    }

    public static async Task JetSetWilly()
    {
        var game = JetSetWillyGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction maria = game.Actions[0], rewind = game.Actions[1];

        var clock = game.Field("clock");
        Check.That(clock.Clamp(7_75_80) == 7_59_59 && clock.Clamp(12_00_00) == 11_59_59 && clock.Clamp(9_30_00) == 9_30_00, "clock has no 60th minute or second, and stops short of 12:00");
        Check.That(clock.Show(7_00_24) == "7:00:24" && clock.Show(11_59_59) == "11:59:59" && game.Field("items").Show(1234) == 1234.ToString("N0"), "the clock is shown as a time, other values as numbers");
        Check.That((await rewind.Run(session, default)).Contains("7:00:00") && Convert.ToHexString(ram, 0x37, 6) == "303730303030", "turn back the clock, written as characters");

        ram[JetSetWillyGame.RoomAddress] = 132;
        Check.That((await maria.Run(session, default)).Contains("Start a game") && ram[JetSetWillyGame.MariaGoneAddress] == 0 && (await rewind.Run(session, default)).Contains("Start a game"), "actions wait for a game to start");
        ram[JetSetWillyGame.RoomAddress] = 33;
        Check.That((await maria.Run(session, default)).Contains("open") && ram[JetSetWillyGame.MariaGoneAddress] == 1, "send Maria to bed");
        Check.That((await maria.Run(session, default)).Contains("already"), "Maria isn't sent twice");
        (ram[JetSetWillyGame.MariaGoneAddress], ram[JetSetWillyGame.RoomAddress]) = (0, JetSetWillyGame.BedroomRoom);
        Check.That((await maria.Run(session, default)).Contains("can still kill him"), "warns that Maria stays while Willy is in the bedroom");

        // The teleporter's routine and data must stay clear of everything else the trainer writes or relies on.
        var routine = Enumerable.Range(RoomTeleporter.RoutineAddress, RoomTeleporter.Routine.Length).ToHashSet();
        Check.That(!game.Signatures.Any(s => Enumerable.Range(s.Address, s.Bytes.Length).Any(routine.Contains))
            && !game.Patches.SelectMany(p => p.Sites).Any(s => Enumerable.Range(s.Address, s.Original.Length).Any(routine.Contains))
            && !game.Fields.Any(f => Enumerable.Range(f.Address, f.Codec.Length).Any(routine.Contains)), "the teleporter overlaps nothing");
        Check.Equal(RoomTeleporter.OriginalCode.Length, RoomTeleporter.Routine.Length, "the teleporter is as long as the code it replaces");

        // A made-up room 31 (rooms from 30 up are kept from $E000): a floor on row 10, columns 4-12, with a hazard
        // above it, a stair over one end and a conveyor over the other; and a lone wall on row 14.
        const int room = 31, bare = 32;
        int record = Mansion.RecordAddress(room);
        Check.Equal(0xE100, record, "rooms from 30 up are kept from $E000");
        Check.Equal(0xB500, Mansion.RecordAddress(5), "rooms below 30 are kept from $B000");
        "   I'M SURE  I'VE SEEN THIS   "u8.CopyTo(ram.AsSpan(record));
        void Put(int x, int y, Cell cell)
        {
            int at = record + 0x20 + y * 8 + x / 4, shift = 6 - 2 * (x % 4);
            ram[at] = (byte)(ram[at] & ~(3 << shift) | (int)cell << shift);
        }
        for (int x = 4; x <= 12; x++) Put(x, 10, Cell.Floor);
        Put(8, 9, Cell.Hazard);
        Put(20, 14, Cell.Wall);
        Put(21, 14, Cell.Wall);
        new byte[] { 3, 10, 10, 9, 5, 0x01 }.CopyTo(ram, record + 0xD0);
        Check.Equal("I'm Sure I've Seen This", Mansion.RoomName(ram, room), "room names in ordinary capitals, with single spaces");
        Check.Equal(Cell.Hazard, Mansion.CellAt(ram, room, 8, 9), "a cell of the map");
        var fittings = Mansion.Fittings(ram, room);
        Check.That(fittings.SetEquals(new RoomPoint[] { new(10, 10), new(11, 10), new(12, 10), new(5, 9) }), "conveyor and stairs cells");
        ram[record + 0xD3] = 0x80;
        Check.Equal(3, Mansion.Fittings(ram, room).Count, "a stair row with bit 7 set means no stairs");
        ram[record + 0xD3] = 9;
        new byte[] { 12, 6, 0x83 }.CopyTo(ram, Mansion.RecordAddress(bare) + 0xD3);
        Check.That(Mansion.Fittings(ram, bare).SetEquals(new RoomPoint[] { new(6, 12), new(5, 13), new(4, 14) }), "stairs running down to the left");

        Check.Equal(new Landing(new RoomPoint(6, 8), true), Mansion.LandingSpot(ram, room, new RoomPoint(0, 0)), "the one place on the floor clear of the hazard, the stair and the conveyor");
        Check.Equal(new Landing(new RoomPoint(20, 12), true), Mansion.LandingSpot(ram, room, new RoomPoint(25, 13)), "the nearest place to stand");
        Check.Equal(null, Mansion.LandingSpot(ram, bare, new RoomPoint(0, 0)), "nowhere to stand in a room with no floor");

        // A guardian walking along row 12 between columns 18 and 24, starting at column 22: entry 5 of the table.
        (ram[record + 0xE0], ram[record + 0xE1]) = (5, 1);
        new byte[] { 0x80, 22, 12, 0x4A, 24, 7, 1, 18 }.CopyTo(ram, Mansion.GuardianTable + 5 * 8);
        var walker = Mansion.Guardians(ram, room).Single();
        Check.That(walker == new Guardian(true, new RoomPoint(22, 12), 18, 24), "a guardian from the table");
        Check.That(walker.Reach(new RoomPoint(20, 12)) == 0 && walker.Reach(new RoomPoint(17, 12)) == 3 && walker.Reach(new RoomPoint(20, 8)) is null && walker.Reach(new RoomPoint(27, 12)) is null, "how far it must walk to reach Willy");
        Check.Equal(new Landing(new RoomPoint(6, 8), true), Mansion.LandingSpot(ram, room, new RoomPoint(25, 13)), "a place no guardian reaches comes before a nearer one");
        new byte[] { room, 50, 0, 9 }.CopyTo(ram, Mansion.ArrowTable + 4 * 4);
        Check.That(Mansion.ArrowRows(ram, room).SequenceEqual(new[] { 9 }), "arrows from the table");
        Check.Equal(new Landing(new RoomPoint(6, 8), false), Mansion.LandingSpot(ram, room, new RoomPoint(25, 13)), "an arrow is better than a guardian that is already there");
        ram[Mansion.ArrowTable + 4 * 4] = 0;
        // A second guardian climbing column 6 from row 2 to row 9: now every place is in reach.
        (ram[record + 0xE0], ram[record + 0xE1]) = (4, 2);
        new byte[] { 0x00, 6, 2, 0x7A, 9, 3, 2, 2 }.CopyTo(ram, Mansion.GuardianTable + 4 * 8);
        Check.Equal(new Landing(new RoomPoint(6, 8), false), Mansion.LandingSpot(ram, room, new RoomPoint(25, 13)), "with every place in reach, the one a guardian takes longest to get to");
        (ram[record + 0xE0], ram[record + 0xE1]) = (0, 0);

        ram[JetSetWillyGame.MariaGoneAddress] = 0;
        Check.That(Mansion.Guardians(ram, JetSetWillyGame.BedroomRoom).SequenceEqual(new[] { new Guardian(false, Mansion.Maria, 11, 11) }), "Maria counts as a guardian");
        ram[JetSetWillyGame.MariaGoneAddress] = 1;
        Check.Equal(0, Mansion.Guardians(ram, JetSetWillyGame.BedroomRoom).Count, "until she goes to bed");

        Check.Equal(0, Mansion.ReadItems(ram).Count, "no items until the game sets up its table");
        (ram[Mansion.ItemTablePointer], ram[Mansion.ItemTablePointer + 1]) = (0xC3, 0x22);
        for (int i = 0; i < Mansion.ItemCount; i++) new byte[] { (byte)(i % 60), 3, 4, (byte)(i % 7 == 0 ? 0xFF : 0) }.CopyTo(ram, 0x22C3 + i * 4);
        var items = Mansion.ReadItems(ram);
        Check.That(items.Count == Mansion.ItemCount && items[7] == new MansionItem(7, 7, 3, 4, true) && !items[8].Collected && items[79].Room == 19, "the item table");

        Check.That((await RoomTeleporter.GoTo(session, room, default)).Contains("different code") && ram[RoomTeleporter.RoutineAddress] == 0, "the teleporter leaves unfamiliar code alone");
        Check.That((await RoomTeleporter.GoTo(session, Mansion.RoomCount, default)).Contains("no such room"), "there are 60 rooms");
        int writes = memory.Writes.Count;
        (ram[JetSetWillyGame.RoomAddress], ram[JetSetWillyGame.LivesAddress]) = (132, 0);
        Check.That((await RoomTeleporter.GoTo(session, room, default)).Contains("Start a game"), "no teleport on the title screen");
        (ram[JetSetWillyGame.RoomAddress], ram[JetSetWillyGame.LivesAddress]) = (35, 0xFF);
        Check.That((await RoomTeleporter.GoTo(session, room, default)).Contains("Start a game") && memory.Writes.Count == writes, "nor after the game is over, and nothing is written");
        ram[JetSetWillyGame.LivesAddress] = 0;

        RoomTeleporter.OriginalCode.CopyTo(ram, RoomTeleporter.RoutineAddress);
        Check.That((await RoomTeleporter.GoTo(session, bare, default)).Contains("nowhere to stand") && ram[RoomTeleporter.RequestAddress] == 0, "no request when there is nowhere to stand");
        Check.That(ram.AsSpan(RoomTeleporter.RoutineAddress, RoomTeleporter.Routine.Length).SequenceEqual(RoomTeleporter.Routine), "the routine is installed");
        var installing = memory.Writes.Where(w => w.Address >= RoomTeleporter.RoutineAddress && w.Address < RoomTeleporter.RequestAddress).ToList();
        Check.That(installing.Count == 2 && installing[^1].Address == RoomTeleporter.RoutineAddress && installing[^1].Data.Length == 1, "its first byte goes in last");

        // A stand-in for the game's main loop, doing what the routine does with a request.
        using var stop = new CancellationTokenSource();
        var machine = Task.Run(async () =>
        {
            while (!stop.IsCancellationRequested)
            {
                if (ram[RoomTeleporter.RequestAddress] is > 0 and var request)
                {
                    (ram[JetSetWillyGame.RoomAddress], ram[Mansion.ColumnAddress], ram[Mansion.HeightAddress]) = ((byte)(request - 1), ram[RoomTeleporter.ColumnAddress], ram[RoomTeleporter.HeightAddress]);
                    ram[RoomTeleporter.RequestAddress] = 0;
                }
                await Task.Delay(5);
            }
        });
        (ram[Mansion.ColumnAddress], ram[Mansion.HeightAddress]) = (0, 0);
        string went = await RoomTeleporter.GoTo(session, room, default);
        Check.That(went == "Willy is in I'm Sure I've Seen This." && ram[JetSetWillyGame.RoomAddress] == room && ram[Mansion.ColumnAddress] == 6 && ram[Mansion.HeightAddress] == 64, "go to a room: " + went);
        (ram[record + 0xE0], ram[record + 0xE1]) = (4, 2);
        went = await RoomTeleporter.GoTo(session, room, default);
        Check.That(went.Contains("get moving") && ram[Mansion.ColumnAddress] == 6, "warns when every place is in reach: " + went);
        session.SetPatch(game.Patch("guardians"), true);
        went = await RoomTeleporter.GoTo(session, room, default);
        Check.That(!went.Contains("get moving"), "but not when guardians are harmless");
        session.SetPatch(game.Patch("guardians"), false);
        (ram[record + 0xE0], ram[record + 0xE1]) = (0, 0);
        stop.Cancel();
        await machine;

        Check.That((await RoomTeleporter.GoTo(session, room, default)).Contains("didn't respond") && ram[RoomTeleporter.RequestAddress] == 0, "a request the game doesn't take is withdrawn");
        Check.That(ram.AsSpan(RoomTeleporter.RoutineAddress, RoomTeleporter.RequestAddress - RoomTeleporter.RoutineAddress).SequenceEqual(RoomTeleporter.Routine.AsSpan(0, RoomTeleporter.RequestAddress - RoomTeleporter.RoutineAddress)), "the routine stays installed");

        memory.Broken = true;
        Check.That((await maria.Run(session, default)).Contains("no longer") && (await RoomTeleporter.GoTo(session, room, default)).Contains("no longer"), "notices that the game has gone");
    }

    public static async Task CentauriAlliance()
    {
        var game = CentauriAllianceGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction heal = game.Actions[0], credits = game.Actions[1], training = game.Actions[2], reveal = game.Actions[3];

        Check.That(game.Field("facing").Show(2) == "South" && game.Field("port").Show(10) == "Keppa Var" && game.Field("port").ReadOnly, "facing and port are shown as words, and the port can't be set");
        Check.That((await heal.Run(session, default)).Contains("no one"), "actions need a party");

        // Two members: a dead human with LIFE 20 and PSI 9 at most, and a mechanoid with no PSI.
        int first = Party.Record(0), second = Party.Record(1);
        new byte[] { 0xE1, 0xEC, 0xF0, 0xE8, 0xE1, 0xFF }.CopyTo(ram, first);
        new byte[] { 20, 0, 0, 0, 9, 0, 0, 0 }.CopyTo(ram, first + Party.LifeMaximum);
        ram[first + Party.Condition] = Party.Dead;
        new byte[] { 0, 0, 1, 2, 3, 4 }.CopyTo(ram, first + Party.Experience);
        new byte[] { 0xCD, 0xE5, 0xE3, 0xE8, 0xFF }.CopyTo(ram, second);
        new byte[] { 0, 0, 0, 0, 0, 0 }.CopyTo(ram, second + Party.LifeMaximum);
        ram[second + Party.Kind] = 2;
        new byte[] { 7, 7, 7, 7, 7, 7 }.CopyTo(ram, second + Party.Credits);
        Check.Equal("Alpha", Party.Name(ram, 0), "names are shown with a capital");
        Check.Equal("", Party.Name(ram, 7), "an empty place has no name");

        Check.That((await heal.Run(session, default)).Contains("2 member") && ram[first + Party.Condition] == Party.Alive
            && Party.Word(ram, 0, Party.Life) == 20 && Party.Word(ram, 0, Party.Psi) == 9 && Party.Word(ram, 1, Party.Life) == 1, "heal brings back the dead with full LIFE and PSI, and never leaves anyone at 0");
        Check.That((await credits.Run(session, default)).Contains("1 member") && Convert.ToHexString(ram, first + Party.Credits, 6) == "090909090909"
            && Convert.ToHexString(ram, second + Party.Credits, 6) == "070707070707", "credits go to characters, not mechanoids");
        Check.That((await training.Run(session, default)).Contains("1 member") && ram.AsSpan(first + Party.Experience, 6).IndexOfAnyExcept((byte)0) < 0, "experience still needed is cleared");
        Check.That((await reveal.Run(session, default)).Contains("No map"), "reveal needs a map the trainer knows");

        // A square at 5 north, 3 east: wall to the north, a door to the east, an event, a hazard, a possible fight.
        int i = World.Index(5, 3);
        Check.Equal(10 * 16 + 3, i, "row 0 of each plane is the northern edge");
        ram[World.NorthWalls + i] = 0x80 | 0x20;
        ram[World.EastWalls + i] = 0x80 | 0x26;
        ram[World.SouthWalls + i] = 0x40;
        ram[World.WestWalls + i] = 0x40 | 0x28;
        Check.That(World.Walls(ram, 5, 3).SequenceEqual(new byte[] { 0x20, 0x26, 0x00, 0x28 }), "the walls of a square, without the flag bits");
        Check.That(!World.IsDoor(0x20) && World.IsDoor(0x26) && World.IsDoor(0x21) && !World.IsDoor(0x28) && !World.IsDoor(0x02), "doors are walls with bit 0 or 1");
        Check.Equal(Square.Encounter | Square.Event | Square.Hazard | Square.Teleport, World.Contents(ram, 5, 3), "what a square holds");
        new byte[] { 5, 3, 0xFF, 0xFF }.CopyTo(ram, World.EventSquares);
        ram[World.Events] = 0x05;
        Check.That(World.EventAt(ram, 5, 3) == 5 && World.EventAt(ram, 3, 5) is null && World.DescribeEvent(5) == "Alliance Armory" && World.DescribeEvent(0x99).Contains("$99"), "events and their names");
        Check.That(World.AllMaps.Count() == 50 && World.AllMaps.Select(m => m.Resource).Distinct().Count() == 50, "fifty maps, each named once");

        Check.That((await PartyMover.GoTo(session, 3, 4, default) ?? "").Contains("walking around") && ram[World.NorthAddress] == 0, "the party is moved only while it is walking around");
        World.ExplorerCode.CopyTo(ram, World.ExplorerAddress);
        Check.That(!World.IsExploring(ram), "the walking loop must also be waiting for a key");
        ram[World.WaitingFlag] = 1;
        Check.That(World.IsExploring(ram), "the walking loop, waiting for a key, is recognised");
        ram[World.BusyFlag] = 1;
        Check.That(!World.IsExploring(ram), "not in Alliance HQ or a battle");
        (ram[World.BusyFlag], ram[World.ReturningFlag]) = (0, 1);
        Check.That(!World.IsExploring(ram), "not while the character sheet is open");
        ram[World.ReturningFlag] = 0;
        var moving = PartyMover.GoTo(session, 3, 4, default);
        await Task.Delay(150);
        Check.That(ram[World.NorthAddress] == 3 && ram[World.EastAddress] == 4 && ram[World.KeyCount] == 2 && ram[World.KeyBuffer] == 0xCA && ram[World.KeyBuffer + 1] == 0xCC, "the new position, then J and L for the game to redraw");
        ram[World.KeyCount] = 0;
        Check.Equal(null, await moving, "arrives when the game takes the keys");
        Check.That(!World.IsExploring(ram.Select((b, k) => k == World.KeyCount ? (byte)1 : b).ToArray()), "not while keys are waiting");
        Check.That((await PartyMover.GoTo(session, 16, 0, default) ?? "").Contains("off the map"), "squares off the map are refused");
        Check.That((await PartyMover.GoTo(session, 1, 1, default) ?? "").Contains("didn't redraw") && ram[World.KeyCount] == 0, "keys the game doesn't take are taken back");

        memory.Broken = true;
        Check.That((await heal.Run(session, default)).Contains("no longer") && (await PartyMover.GoTo(session, 1, 1, default) ?? "").Contains("no longer"), "notices that the game has gone");
    }

    public static async Task KilledUntilDead()
    {
        var game = KilledUntilDeadGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction rewind = game.Actions[0], unlock = game.Actions[1], reveal = game.Actions[2];

        Check.That(game.Field("halfhour").Show(0) == "12:00 PM (0)" && game.Field("halfhour").Show(13) == "6:30 PM (13)"
            && game.Field("killer1").Show(3) == "Sydney Meanstreet" && game.Field("weapon1").Show(4) == "Bomb" && game.Field("room1").Show(8) == "Patio", "half-hour slots and plot bytes are formatted");
        Check.That((await rewind.Run(session, default)).Contains("Start a mystery") && (await unlock.Run(session, default)).Contains("Start a mystery"), "actions wait for a case to load");

        // Load a mystery header: Sydney Meanstreet (3) plans to murder Agatha Maypole (0) with a Bomb (4) in the Patio (8).
        (ram[KilledUntilDeadGame.CaseLoadedPointer], ram[KilledUntilDeadGame.CaseLoadedPointer + 1]) = (0xE8, 0xA7);
        new byte[] { 3, 0, 4, 8, 24, 3, 0, 4, 8 }.CopyTo(ram, KilledUntilDeadGame.PrimaryPlotAddress);
        "04:45"u8.CopyTo(ram.AsSpan(KilledUntilDeadGame.ClockTextAddress));
        (ram[KilledUntilDeadGame.HalfHourAddress], ram[KilledUntilDeadGame.SecondCounterAddress], ram[KilledUntilDeadGame.DeadlineAddress]) = (9, 1, 0x3F);

        Check.That((await rewind.Run(session, default)).Contains("12:00 PM")
            && ram.AsSpan(KilledUntilDeadGame.ClockTextAddress, 5).SequenceEqual("12:00"u8)
            && ram[KilledUntilDeadGame.HalfHourAddress] == 0
            && ram[KilledUntilDeadGame.SecondCounterAddress] == 0
            && ram[KilledUntilDeadGame.DeadlineAddress] == 0, "rewind resets clock text, half-hour slot and deadline");

        new byte[] { 5, 5, 5, 5, 5, 5, 5, 5, 5 }.CopyTo(ram, KilledUntilDeadGame.AlarmCooldownAddress);
        Check.That((await unlock.Run(session, default)).Contains("unlocked")
            && ram.AsSpan(KilledUntilDeadGame.PasswordStateAddress, 5).IndexOfAnyExcept((byte)0xFF) < 0
            && ram.AsSpan(KilledUntilDeadGame.AlarmCooldownAddress, 9).IndexOfAnyExcept((byte)0) < 0
            && ram[KilledUntilDeadGame.CooperationAddress] == 5, "unlock opens phones, clears alarms and raises cooperation");

        string solved = await reveal.Run(session, default);
        Check.That(solved.Contains("Sydney Meanstreet") && solved.Contains("Agatha Maypole") && solved.Contains("Bomb") && solved.Contains("Patio"), "reveal reports the single-plot solution: " + solved);
        new byte[] { 1, 2, 0, 5 }.CopyTo(ram, KilledUntilDeadGame.SecondaryPlotAddress);
        solved = await reveal.Run(session, default);
        Check.That(solved.Contains("Primary plot") && solved.Contains("Secondary plot") && solved.Contains("Lord Peter Flimsey"), "reveal reports both plots when they differ: " + solved);

        memory.Broken = true;
        Check.That((await rewind.Run(session, default)).Contains("no longer") && (await unlock.Run(session, default)).Contains("no longer") && (await reveal.Run(session, default)).Contains("no longer"), "notices that the game has gone");
    }

    public static async Task GhostsNGoblins()
    {
        var game = GhostsNGoblinsGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction armour = game.Actions[0], clock = game.Actions[1], sword = game.Actions[2], shield = game.Actions[3];

        var clockField = game.Field("clock");
        Check.That(clockField.Clamp(375) == 359 && clockField.Show(258) == "2:58", "clock clamps seconds and formats mss");

        ram[GhostsNGoblinsGame.ArmourAddress] = 0x80;
        Check.That((await armour.Run(session, default)).Contains("restored") && ram[GhostsNGoblinsGame.ArmourAddress] == GhostsNGoblinsGame.SteelArmour, "restore steel armour");
        Check.That((await clock.Run(session, default)).Contains("3:00") && ram[0x359B] == 0x03 && ram[0x359C] == 0x00, "reset stage clock to 3:00");
        Check.That((await sword.Run(session, default)).Contains("sword") && ram[0x3528] == 3, "equip sword");
        Check.That((await shield.Run(session, default)).Contains("shield") && ram[0x3528] == 5, "equip shield");

        memory.Broken = true;
        Check.That((await armour.Run(session, default)).Contains("no longer") && (await clock.Run(session, default)).Contains("no longer"), "notices that the game has gone");
    }

    public static async Task KarateChamp()
    {
        var game = KarateChampGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction win = game.Actions[0], clock = game.Actions[1];

        (ram[0x40C2], ram[0x40C3]) = (1, 3);
        Check.That((await win.Run(session, default)).Contains("4 half-points") && ram[0x40C2] == 4 && ram[0x40C3] == 0, "win round awards 4 half-points and clears opponent");
        Check.That((await clock.Run(session, default)).Contains("30") && ram[0x40BC] == 0x30, "reset round clock to 30");

        memory.Broken = true;
        Check.That((await win.Run(session, default)).Contains("no longer") && (await clock.Run(session, default)).Contains("no longer"), "notices that the game has gone");
    }

    public static async Task PitstopII()
    {
        var game = PitstopIIGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction service = game.Actions[0], drain = game.Actions[1], finalLap = game.Actions[2];

        (ram[0x039A], ram[0x0380], ram[0x0382], ram[0x0384], ram[0x0386]) = (12, 5, 6, 4, 3);
        Check.That((await service.Run(session, default)).Contains("72") && ram[0x039A] == 72
            && ram[0x0380] == 0 && ram[0x0382] == 0 && ram[0x0384] == 0 && ram[0x0386] == 0, "full pit service refills fuel and refreshes tyres");

        ram[0x039B] = 60;
        Check.That((await drain.Run(session, default)).Contains("drained") && ram[0x039B] == 0, "drain opponent fuel");

        ram[0x0078] = 123;
        Check.That((await finalLap.Run(session, default)).Contains("Start a race"), "final lap refused before race starts");
        (ram[0x0078], ram[0x61EE]) = (6, 1);
        Check.That((await finalLap.Run(session, default)).Contains("5 of 6") && ram[0x61EE] == 5, "advance to final lap");

        memory.Broken = true;
        Check.That((await service.Run(session, default)).Contains("no longer") && (await finalLap.Run(session, default)).Contains("no longer"), "notices that the game has gone");
    }

    public static async Task LastNinja()
    {
        var game = LastNinjaGame.Definition;
        var (session, memory) = Fake.Session(game);
        var ram = memory.Ram;
        GameAction heal = game.Actions[0], defeat = game.Actions[1], stock = game.Actions[2];

        (ram[0x00C8], ram[LastNinjaGame.EnergyTargetAddress]) = (10, 10);
        Check.That((await heal.Run(session, default)).Contains("32") && ram[0x00C8] == 32 && ram[LastNinjaGame.EnergyTargetAddress] == 32, "refill health and target bar");
        Check.That((await defeat.Run(session, default)).Contains("defeated") && ram[0x02B9] == 32, "defeat current guard");
        Check.That((await stock.Run(session, default)).Contains("99") && ram[0x03FA] == 99 && ram[0x03FB] == 99, "stock shurikens and smoke bombs");

        memory.Broken = true;
        Check.That((await heal.Run(session, default)).Contains("no longer") && (await defeat.Run(session, default)).Contains("no longer"), "notices that the game has gone");
    }
}
