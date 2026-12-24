using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace CommandoTrainer.Game;

/// <summary>Commando (Elite Systems, 1985). Addresses are explained in docs/Commando.md.</summary>
public static class CommandoGame
{
    /// <summary>The panel under the playfield: "SCORE" starts here while a game is being played.</summary>
    public const int PanelAddress = 0xE348;

    /// <summary>The two grenade digits and the two men digits on the panel.</summary>
    public const int PanelGrenadesAddress = 0xE359, PanelMenAddress = 0xE361;

    /// <summary>"SCORE" in the game's own character set, where A is $5B.</summary>
    public static readonly byte[] ScoreLabel = { 0x6D, 0x5D, 0x69, 0x6C, 0x5F };

    /// <summary>The panel's character for 0. The other digits follow it.</summary>
    public const byte PanelZero = 0x21;

    /// <summary>0 while Super Joe is alive, 1 when he has been hit, 2 when he has fallen into a trench or the river.</summary>
    public const int DeadAddress = 0x0503;

    /// <summary>1 once the area is won and Super Joe is running to the gate by himself.</summary>
    public const int FinishingAddress = 0x04F7;

    /// <summary>Soldiers from the gate who are on screen now. The game counts them afresh every frame.</summary>
    public const int GateSoldiersAliveAddress = 0x04F4;

    /// <summary>Zero-page pointer to the area's list of the map rows at which its fixed objects appear, ending in $FF.</summary>
    public const int ObjectRowsPointer = 0x24;

    /// <summary>Index of the next entry of that list. The entry is used when its row is the one at the top of the screen.</summary>
    public const int ObjectIndexAddress = 0x04E8;

    /// <summary>The row Go to the gate moves to: just short of the gate, so that everything placed there still appears.</summary>
    public const byte GateApproachRow = 3;

    private const string Gone = "The game is no longer running.";

    private static readonly GameField Score = new("score", "Score", 0x04F8, ValueCodec.BcdLowFirst(2), 0, 999_900,
        "Kept in hundreds, so it is rounded down to a multiple of 100. The panel catches up the next time you score.") { Scale = 100 };

    private static readonly GameField HighScore = new("high", "High score", 0x0F36, ValueCodec.BcdHighFirst(2), 0, 999_900,
        "Top of the score table, also kept in hundreds. The panel shows it when the next man starts.") { Scale = 100 };

    private static readonly GameField Men = new("men", "Men", 0x0500, ValueCodec.Byte, 1, 9,
        "As the panel counts them: 1 is your last man. The panel catches up when a man is lost or won.");

    private static readonly GameField Grenades = new("grenades", "Grenades", 0x04FF, ValueCodec.BcdHighFirst(1), 0, 99,
        "The panel catches up with your next throw.");

    private static readonly GameField Rows = new("rows", "Rows to the gate", 0x0403, ValueCodec.Byte, 1, 165,
        "How far the area still has to scroll, in rows of the map: 175 or 166 at the start and 0 at the gate. Set it and take a step forward, and the screen jumps there.");

    private static readonly GameField GateSoldiers = new("gate", "Gate soldiers to come", 0x04EF, ValueCodec.Byte, 0, 20,
        "Soldiers still to pour out of the gate at the end of the area. At 0 the area is won as soon as none of them is left on screen.");

    private static readonly GameField Area = new("area", "Area", 0x04F3, ValueCodec.Byte, 0, 255,
        "The game counts 0, 1, 3 for the three areas and carries on with 4, 5, 7 for the second time round. Use Finish this area to move on.")
    {
        ReadOnly = true,
        Format = AreaName,
    };

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Commando", "Elite Systems, 1985", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x136D, "F8186DF8048DF8049015ADF904186901"), // add points to the score, in decimal mode
            new(0x099C, "AD0005F0034CC208A2068A0AA8ADF904"), // after a man is lost: any left, or the score table
            new(0x38D7, "ADFF04F058AD01DCC9EFD051AD1D048D"), // throw a grenade when the space bar is down
            new(0x3E2C, "ADF30429030AAABDEE3E8DFB00BDEF3E"), // a new man starts at the last checkpoint passed
        },
        new[] { Score, HighScore, Men, Grenades, Rows, GateSoldiers, Area },
        new GamePatch[]
        {
            new("lives", "Unlimited men", "Losing a man never takes one off the count.",
                new PatchSite(0x0996, "CE0005", "AD0005")),
            new("invincible", "Invincibility", "Bullets, grenades and enemy soldiers pass straight through Super Joe.",
                new PatchSite(0x0919, "200F10", "2C0F10")),
            new("terrain", "Safe trenches and water", "Super Joe walks across trenches and the river instead of falling in.",
                new PatchSite(0x3C2A, "2904", "2900")),
            new("grenades", "Unlimited grenades", "Throwing a grenade doesn't use one up.",
                new PatchSite(0x3926, "E901", "E900")),
            new("holdfire", "Soldiers hold their fire", "Enemy soldiers stop shooting and throwing grenades. Touching one still kills.",
                new PatchSite(0x33D0, "BD", "60"),
                new PatchSite(0x32ED, "BD1204", "4C0133")),
        },
        new GameAction[]
        {
            new("Finish this area", "Jumps to the gate at the end of the area, opens it and sends Super Joe through.", FinishArea),
            new("Go to the gate", "Puts the gate a few steps ahead, with the whole of the last battle still to fight.", GoToGate),
            new("Refill grenades", "Gives Super Joe 99 grenades.", RefillGrenades),
            new("Nine men", "Sets the men on the panel to nine.", NineMen),
        },
        new[]
        {
            "The joystick goes in port 2. Press fire on the title screen to start.",
            "The space bar throws a grenade. So does the fire button of a second joystick in port 1.",
            "This copy has no intro and no cheat menu of its own: it loads straight to the title screen.",
            "There are three areas. Each ends at a gate, where twenty soldiers come out before it lets you through. After the third the game starts again from the first, with your score and men.",
            "You get another man every 10,000 points, and three grenades from every flashing box. A new man always has at least five grenades.",
            "The game has no pause key. VICE's own pause is Alt+P.",
            "The panel is redrawn only when something changes: the score when you next earn points, the grenades with your next throw, the men when one is lost or won. The Refill grenades and Nine men buttons update it at once.",
        });

    /// <summary>Whether a game is under way: the panel is on screen. The title screen and the score table have none.</summary>
    public static bool InPlay(ReadOnlySpan<byte> ram) => ram.Slice(PanelAddress, ScoreLabel.Length).SequenceEqual(ScoreLabel);

    private static string AreaName(long value)
    {
        string name = (value & 3) switch { 0 => "1st", 1 => "2nd", 3 => "3rd", _ => "–" };
        // 2 is the character set of the title and message screens, which the game selects through the same byte.
        return (value & 3) == 2 || value < 4 ? name : $"{name} (round {value / 4 + 1})";
    }

    /// <summary>Null when Super Joe is on his feet in a game, otherwise the reason a button can't be used.</summary>
    private static string? NotInPlay(TrainerSession session)
    {
        if (session.ReadByte(DeadAddress) is not { } dead) return Gone;
        if (!InPlay(session.Snapshot())) return "Start a game first.";
        return dead == 0 ? null : "Super Joe is down. Try again when the next man has started.";
    }

    private static Task<string> FinishArea(TrainerSession session, CancellationToken ct)
    {
        if (NotInPlay(session) is { } problem) return Task.FromResult(problem);
        if (session.ReadByte(FinishingAddress) != 0) return Task.FromResult("Super Joe is already on his way through the gate.");
        if (session.FrozenValue(Rows) is not null || session.FrozenValue(GateSoldiers) is not null)
            return Task.FromResult("Unfreeze Rows to the gate and Gate soldiers to come first.");
        bool waiting = session.ReadByte(GateSoldiersAliveAddress) is > 0;
        // The game draws the gate screen from the scroll position when the walk begins, so the position goes first.
        if (!session.Write(Rows.Address, 0) || !session.Write(GateSoldiers.Address, 0)) return Task.FromResult(Gone);
        return Task.FromResult(waiting
            ? "No more soldiers will come out. The gate opens as soon as the ones on screen are gone."
            : "The area is won. Super Joe runs through the gate by himself.");
    }

    private static Task<string> GoToGate(TrainerSession session, CancellationToken ct)
    {
        if (NotInPlay(session) is { } problem) return Task.FromResult(problem);
        if (session.ReadByte(FinishingAddress) != 0) return Task.FromResult("Super Joe is already on his way through the gate.");
        if (session.FrozenValue(Rows) is not null) return Task.FromResult("Unfreeze Rows to the gate first.");
        if (session.ReadByte(Rows.Address) is not { } rows) return Task.FromResult(Gone);
        if (rows <= GateApproachRow) return Task.FromResult("The gate is already in front of you.");
        // The game only uses a list entry whose row is exactly the one on screen, so after a jump it would wait for
        // ever at the entry it had reached. Move it on to the first one at or beyond the new row.
        var ram = session.Snapshot();
        int list = ram[ObjectRowsPointer] | ram[ObjectRowsPointer + 1] << 8, index = 0;
        while (index < 64 && list + index < C64.RamSize && ram[list + index] != 0xFF && ram[list + index] > GateApproachRow) index++;
        return Task.FromResult(session.Write(ObjectIndexAddress, (byte)index) && session.Write(Rows.Address, GateApproachRow)
            ? "The gate is a few steps ahead. Push the joystick up and the screen jumps there."
            : Gone);
    }

    private static Task<string> RefillGrenades(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(Grenades.Address) is null) return Task.FromResult(Gone);
        if (!InPlay(session.Snapshot())) return Task.FromResult("Start a game first.");
        bool ok = session.Set(Grenades, 99) && session.Write(PanelGrenadesAddress, PanelZero + 9, PanelZero + 9);
        return Task.FromResult(ok ? "Super Joe has 99 grenades." : Gone);
    }

    private static Task<string> NineMen(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(Men.Address) is null) return Task.FromResult(Gone);
        if (!InPlay(session.Snapshot())) return Task.FromResult("Start a game first.");
        bool ok = session.Set(Men, 9) && session.Write(PanelMenAddress, PanelZero, PanelZero + 9);
        return Task.FromResult(ok ? "You have nine men." : Gone);
    }
}
