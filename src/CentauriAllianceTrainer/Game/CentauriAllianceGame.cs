using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace CentauriAllianceTrainer.Game;

/// <summary>Centauri Alliance (Brøderbund, 1990). Addresses are explained in docs/CentauriAlliance.md.</summary>
public static class CentauriAllianceGame
{
    /// <summary>What an action says when the game has gone.</summary>
    internal const string Gone = "The game is no longer running.";

    private const string NoParty = "There is no one in the party yet. Band some characters at Alliance HQ first.";

    private static GameField Life(int member) => new($"life{member + 1}", $"LIFE, member {member + 1}",
        Party.Record(member) + Party.Life, ValueCodec.Word, 0, 999,
        $"Member {member + 1}'s LIFE points. At 0 the member dies. The roster (press 0) shows the new number.");

    private static GameField Psi(int member) => new($"psi{member + 1}", $"PSI, member {member + 1}",
        Party.Record(member) + Party.Psi, ValueCodec.Word, 0, 999,
        $"Member {member + 1}'s PSI points, spent on psionics and technical abilities. The roster (press 0) shows the new number.");

    private static readonly GameField Credits = new("credits", "Credits, member 1", Party.Record(0) + Party.Credits,
        ValueCodec.Digits(Party.Digits), 0, 999_999,
        "Money carried by the first member. Shops can pool everyone's credits, so one rich member can pay for the party.");

    private static readonly GameField North = new("north", "Points north", World.NorthAddress, ValueCodec.Byte, 0, World.Size - 1,
        "How far north of the reference marker (the south-west corner) the party stands. A change shows when the party next turns or steps; the Map tab moves the party at once.");

    private static readonly GameField East = new("east", "Points east", World.EastAddress, ValueCodec.Byte, 0, World.Size - 1,
        "How far east of the reference marker the party stands. A change shows when the party next turns or steps.");

    private static readonly GameField Facing = new("facing", "Facing", World.FacingAddress, ValueCodec.Byte, 0, 3,
        "0 north, 1 east, 2 south, 3 west. A change shows when the party next turns or steps.")
    {
        Format = World.FacingName,
    };

    private static readonly GameField Port = new("port", "Planet or port", World.PortAddress, ValueCodec.Byte, 0, World.Ports.Count - 1,
        "Where the starship last set the party down. Travel by starport to change it.")
    {
        ReadOnly = true,
        Format = World.PortName,
    };

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Centauri Alliance", "Brøderbund, 1990", JoystickPort: null,
        new MemorySignature[]
        {
            new(0x11CC, "8E57128C591248A20086CEC900D006"),  // print a character
            new(0x442C, "A632BD6F464A4A4A4A2907F007"),      // load a resource from disk
            new(0x4505, "8532A5F085FFA5F1857FA5F48596"),    // move the party to another map
            new(0x0F7A, "A206B12FD008E001F004C8CAD0F41869"), // print a six-digit number
        },
        Enumerable.Range(0, Party.Size).Select(Life)
            .Concat(Enumerable.Range(0, Party.Size).Select(Psi))
            .Concat(new[] { Credits, North, East, Facing, Port })
            .ToArray(),
        new GamePatch[]
        {
            new("hurt", "The party can't be hurt", "Blows, shots and psionic attacks in battle do no harm, nor do the hazardous floors some maps have.",
                new PatchSite(0x9ACB, "A5751012A63A", "4C129B12A63A"),   // battle: apply damage to a member
                new PatchSite(0x866A, "B002A900912F", "B002A900B12F")),  // hazard squares
            new("psi", "Unlimited PSI", "Psionics and technical abilities cost nothing, and work even with no PSI points left.",
                new PatchSite(0x8F1B, "A01AD12F9018", "A01A18EA9018"),       // psionics while exploring: enough points?
                new PatchSite(0x8F5C, "912FA9008DBF95", "B12FA9008DBF95"),   // ... and pay
                new PatchSite(0xE3E9, "A01AD12F9008", "A01A18EA9008"),       // psionics in battle: enough points?
                new PatchSite(0xE41A, "912FA572301620", "B12FA572301620"),   // ... and pay
                new PatchSite(0x68F4, "A52AD007A529CD1AB09002", "1860D007A529CD1AB09002")), // technical abilities
            new("onehit", "One-hit kills", "Any blow, shot or psionic attack that does damage kills the foe it hits.",
                new PatchSite(0x9A23, "A53FD146B00F", "A53FC901B00F")),
            new("ammo", "Unlimited ammunition", "Guns, power packs and thrown weapons never run out, and guns never jam for want of rounds.",
                new PatchSite(0x1B08, "38E901912FD01B", "38E900912FD01B")),
            new("shop", "Free shopping and training", "The Armory, the Academy and the Bio-Maintenance technicians take no credits. You still get what you pay for.",
                new PatchSite(0x5ACB, "38E5508529A52AE551852AA56CE580", "38E9008529A52AE900852AA56CE900")),
            new("encounters", "No random encounters", "Fights no longer start at random as the party walks. Battles that are part of the story still happen.",
                new PatchSite(0x8851, "A58AD000A5F0", "1860D000A5F0")),
        },
        new GameAction[]
        {
            new("Heal and revive the party", "Brings back the dead and the stunned, and fills everyone's LIFE and PSI to their maximum.", HealParty),
            new("Give everyone 999,999 credits", "Fills every member's credits. Mechanoids and aliens carry none, so they are left alone.", FillCredits),
            new("Ready everyone for training", "Clears the experience every character still needs, so the Academy will train them now.", ReadyForTraining),
            new("Reveal this map", "Marks every square of the current map as seen, so the game's own map (V) shows all of it.", RevealMap),
        },
        new[]
        {
            "Centauri Alliance is played from the keyboard. In VICE the C64's left-arrow key, which the game calls ESC, is End on a PC keyboard; Esc is RUN/STOP.",
            "Boot from caboot.d64. Press Space to skip the cracker's intro and the story, and wait for the game to finish loading (about two minutes at normal speed; warp mode helps). Then put in the ROSTER disk when asked.",
            "In this set the roster disk is carost1.d64. The scenario disks are carost4 (Scenario 1), carost5 (Scenario 2), carost2 (Scenario 3) and carost3 (Scenario 4). The game asks for each by number; swap it in with VICE's Attach disk image (Alt+8).",
            "On the roster disk choose Begin to start at Lunabase. At Alliance HQ, Band loads characters: type ALLIES for the ready-made party, or Create your own.",
            "Walking: I forward, K kicks through a door, J and L turn, V shows the game's own map. 0 shows the party, 1 to 8 a character, P psionics, T technical abilities, A activates an item, Ctrl-S saves.",
            "Psionics are used by typing a five-letter code; for example SPSEN tells you where you are.",
            "Experience counts down: when a character's reaches 0, the Academy can train them. Ready everyone for training does that at once.",
            "The Map tab shows the map the party is on. Click a square to go there; the game redraws when it has arrived. Events on that square happen as if you had walked in.",
            "Seven doors in the ports (on Omicron VII, Veladron II, Port Minkar, Chronum, Andrini Cluster, Gamma Base and Tau Eridani) lead to a building whose code the game looks for on track 0, which no disk has. It then asks for the ROSTER disk forever, so stay out, or save first. The Map tab marks them.",
            "Copies of carost3.d64 and carost5.d64 like the ones this trainer was written with are missing the events of Scenarios 2 and 4 (the shops, stairs and story there). The maps on them are intact, but those places can't be played properly from these disks.",
        });

    private static Task<string> HealParty(TrainerSession session, CancellationToken ct) => Task.FromResult(ForEachMember(session, bool? (ram, record) =>
    {
        int lifeMax = ram[record + Party.LifeMaximum] | ram[record + Party.LifeMaximum + 1] << 8;
        int psiMax = ram[record + Party.PsiMaximum] | ram[record + Party.PsiMaximum + 1] << 8;
        // A member brought back with no LIFE would die again at once, so give at least one point.
        lifeMax = Math.Max(lifeMax, 1);
        return session.Write(record + Party.Life, (byte)lifeMax, (byte)(lifeMax >> 8))
            && session.Write(record + Party.Psi, (byte)psiMax, (byte)(psiMax >> 8))
            && session.Write(record + Party.Condition, Party.Alive);
    }, count => $"Healed {count} member(s). Press 0 to see the roster."));

    private static Task<string> FillCredits(TrainerSession session, CancellationToken ct) => Task.FromResult(ForEachMember(session, (ram, record) =>
        // Mechanoids, aliens, illusions and constructs have no money; their records use these bytes for other things.
        ram[record + Party.Kind] >= 2 ? null : session.Write(record + Party.Credits, 9, 9, 9, 9, 9, 9),
        count => $"Gave {count} member(s) 999,999 credits."));

    private static Task<string> ReadyForTraining(TrainerSession session, CancellationToken ct) => Task.FromResult(ForEachMember(session, (ram, record) =>
        ram[record + Party.Kind] >= 2 ? null : session.Write(record + Party.Experience, new byte[Party.Digits]),
        count => $"{count} member(s) are ready for training. Visit the Academy at any Alliance port."));

    private static Task<string> RevealMap(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(World.NorthWalls) is null) return Task.FromResult(Gone);
        var ram = session.Snapshot();
        if (World.Identify(ram) is not { } map) return Task.FromResult("No map is loaded yet. Leave Alliance HQ first.");
        // The seen marks share bytes with the north walls and the encounter marks, so keep those as they are.
        var plane = ram.AsSpan(World.NorthWalls, World.Size * World.Size).ToArray();
        for (int i = 0; i < plane.Length; i++) plane[i] |= 0x40;
        return Task.FromResult(session.Write(World.NorthWalls, plane)
            ? $"All of {map.Name} is marked as seen. Press V to look at it."
            : Gone);
    }

    /// <summary>
    /// Runs <paramref name="change"/> on every member present, and reports how many it changed. The change returns
    /// true when it wrote, false when the game had gone, and null for a member it leaves alone.
    /// </summary>
    private static string ForEachMember(TrainerSession session, Func<byte[], int, bool?> change, Func<int, string> done)
    {
        if (session.ReadByte(Party.FirstRecord) is null) return Gone;
        var ram = session.Snapshot();
        int present = 0, changed = 0;
        for (int member = 0; member < Party.Size; member++)
        {
            if (!Party.IsPresent(ram, member)) continue;
            present++;
            switch (change(ram, Party.Record(member)))
            {
                case false: return Gone;
                case true: changed++; break;
            }
        }
        return present == 0 ? NoParty : changed == 0 ? "No one in the party has anything to change." : done(changed);
    }
}
