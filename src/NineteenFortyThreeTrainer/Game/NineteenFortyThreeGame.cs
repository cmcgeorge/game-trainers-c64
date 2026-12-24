using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace NineteenFortyThreeTrainer.Game;

/// <summary>1943: One Year After (Greve Graphics / American Action, 1986). Addresses are explained in docs/1943.md.</summary>
public static class NineteenFortyThreeGame
{
    /// <summary>The interrupt vector. It points at <see cref="GameInterrupt"/> while a game is being flown, and at the title screen's handler otherwise.</summary>
    public const int InterruptVectorAddress = 0x0314;

    /// <summary>The handler that scrolls the sea.</summary>
    public const int GameInterrupt = 0x0A7E;

    /// <summary>Which piece of the map is scrolling in: 0 is the 1943 lettering, 1 to 100 are ships and islands, and then it starts again at 1.</summary>
    public const int MapPieceAddress = 0x042B;

    /// <summary>Rows of open sea still to come before the next piece. It follows <see cref="MapPieceAddress"/> in memory.</summary>
    public const int SeaRowsAddress = 0x042C;

    /// <summary>Rows of the current piece still to scroll in. 0 over open sea.</summary>
    public const int PieceRowsAddress = 0x042D;

    /// <summary>Where each piece's rows are kept, two bytes a piece.</summary>
    public const int PieceTableAddress = 0x1427;

    /// <summary>The number at which the map starts again.</summary>
    public const int PieceCountAddress = 0x2D1D;

    /// <summary>The two pieces the plane lands on: the aircraft carrier and the island with the airfield.</summary>
    public const int CarrierPiece = 0xABA4, AirfieldPiece = 0x80E8;

    /// <summary>Screen cells holding the top halves of the plane symbols (lives) and the loop symbols, lowest first. The bottom half is one row further down.</summary>
    public static readonly int[] LifeSymbols = { 0x4B44, 0x4AF4, 0x4AA4 }, LoopSymbols = { 0x4B41, 0x4AF1, 0x4AA1 };

    /// <summary>Characters of the two symbols.</summary>
    public const byte LifeTop = 0xD6, LifeBottom = 0xD7, LoopTop = 0xD8, LoopBottom = 0xD9;

    /// <summary>One screen row.</summary>
    public const int Row = 40;

    private const string Gone = "The game is no longer running.";

    private static readonly GameField Score = new("score", "Score", 0x2CF7, ValueCodec.CharDigits(5), 0, 99_999,
        "Shown at the top right. The game counts in tens and stops adding at 99,990.");

    private static readonly GameField Top = new("top", "Top score", 0x2D27, ValueCodec.CharDigits(5), 0, 99_999,
        "First place in the table on the title screen. It shows the next time the table is drawn, after a game ends.");

    // More than three would make the game rub out symbols outside its table, which lands in the map data.
    private static readonly GameField Lives = new("lives", "Lives", 0x0070, ValueCodec.Byte, 1, 3,
        "Planes left, counting the one you are flying. The game never has more than three.");

    private static readonly GameField Loops = new("loops", "Loops", 0x0071, ValueCodec.Byte, 0, 3,
        "Loops left. Every landing and every lost plane brings them back to three.");

    private static readonly GameField Stage = new("stage", "Stage", 0x09B2, ValueCodec.CharDigits(3), 0, 999,
        "The number painted on the deck at the last landing. The next landing adds one.");

    private static readonly GameField Pace = new("pace", "Pace (higher is slower)", 0x2D1C, ValueCodec.Byte, 1, 255,
        "A delay that sets how fast the planes and bullets move, yours included. A game starts at 140, and from the second lap of the map the game halves it three times a lap.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "1943: One Year After", "Greve Graphics / American Action, 1986", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x0C66, "AD15D02903C900F056ADF94BC98CD029"), // Space starts a loop if the plane is flying level
            new(0x16CD, "A9038570A204BDC7168531BDC8168532"), // three lives, and their symbols
            new(0x1AE0, "BDF72CC939D004CA10F660A203BDF72C"), // add ten points
            new(0x1BE4, "AE3D1CAD7702293F180ADD3E1CD006E8"), // the title screen follows the hidden code as it is typed
        },
        new[] { Score, Top, Lives, Loops, Stage, Pace },
        new GamePatch[]
        {
            // Not code but the flag the game's own cheat sets, so a cheat typed on the title screen shows here as on.
            new("lives", "Unlimited lives", "Being shot down never takes a plane away. This is the game's own hidden cheat.",
                new PatchSite(0x2D19, "00", "80")),
            new("invincible", "Invincibility", "Enemy planes, their bullets and POW signs pass through your plane.",
                new PatchSite(0x194B, "AD", "60")),
            new("loops", "Unlimited loops", "Flying a loop never uses one up.",
                new PatchSite(0x0C81, "C67120AD16", "A5712CAD16")),
            new("autofire", "Autofire", "Hold the fire button down to keep shooting.",
                new PatchSite(0x0FB3, "300A", "3000")),
            new("holdfire", "Enemies hold their fire", "Enemy planes never shoot. They can still ram you.",
                new PatchSite(0x1A37, "AD", "60")),
            new("bomber", "Bombers go down with one hit", "The big bomber takes one hit instead of three.",
                new PatchSite(0x18AC, "A59B", "A900")),
        },
        new GameAction[]
        {
            new("Refill lives and loops", "Three planes and three loops, with their symbols drawn at the right of the screen.", Refill),
            new("Fly to the next carrier", "Over open sea: brings the next aircraft carrier into view, where the stage ends.", NextCarrier),
        },
        new[]
        {
            "The joystick goes in port 2. Space flies a loop, and RUN/STOP (Esc in VICE) pauses the game until you move the joystick.",
            "This is not Capcom's 1943: The Battle of Midway. It is a Swedish game from a year earlier, sold as 1943: One Year After and later as '43: One Year After.",
            "Press fire on the title screen. The plane then waits over the 1943 lettering: move the joystick or press fire and it flies on to the first carrier. The game lands and takes off for you.",
            "Shoot the white planes. Each leaves a POW sign, and shooting that as well gives 100 points, 200 points or a blast that clears the sky, depending on its colour. Never fly into a POW sign: it costs a plane.",
            "The big bomber comes up from behind, straight up the middle. It takes three hits and gives back a lost plane.",
            "The plane and loop symbols are redrawn only when one is lost or won, so a number set on the Values tab doesn't show at once. Refill lives and loops redraws them.",
        });

    /// <summary>Whether a game is being flown, as opposed to the title screen or the name entry.</summary>
    public static bool InFlight(ReadOnlySpan<byte> ram) =>
        ram[InterruptVectorAddress] == (GameInterrupt & 0xFF) && ram[InterruptVectorAddress + 1] == GameInterrupt >> 8;

    /// <summary>The map data address of a piece.</summary>
    public static int PieceAt(ReadOnlySpan<byte> ram, int piece) =>
        ram[PieceTableAddress + 2 * piece] | ram[PieceTableAddress + 2 * piece + 1] << 8;

    private static Task<string> Refill(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(InterruptVectorAddress) is null) return Task.FromResult(Gone);
        // The same cells hold the high-score table on the title screen.
        if (!InFlight(session.Snapshot())) return Task.FromResult("Start a game first.");
        bool ok = session.Set(Lives, Lives.Maximum) && session.Set(Loops, Loops.Maximum);
        foreach (int cell in LifeSymbols) ok = ok && session.Write(cell, LifeTop) && session.Write(cell + Row, LifeBottom);
        foreach (int cell in LoopSymbols) ok = ok && session.Write(cell, LoopTop) && session.Write(cell + Row, LoopBottom);
        return Task.FromResult(ok ? "Three planes and three loops, as at the start of a game." : Gone);
    }

    private static Task<string> NextCarrier(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(MapPieceAddress) is not { } piece) return Task.FromResult(Gone);
        var ram = session.Snapshot();
        int count = ram[PieceCountAddress];
        if (!InFlight(ram) || piece >= count) return Task.FromResult("Start a game first.");
        // Cutting a piece short would leave half an island on the screen, and during a landing the game is counting rows.
        if (ram[PieceRowsAddress] != 0) return Task.FromResult("Wait for open sea: an island or a ship is still coming into view.");
        if (PieceAt(ram, piece) is CarrierPiece or AirfieldPiece) return Task.FromResult("You have only just landed. Try again a few seconds after take-off.");

        // With no carrier left on this lap the map starts again, and it starts with one.
        int target = count;
        for (int i = piece + 1; i < count && target == count; i++)
            if (PieceAt(ram, i) == CarrierPiece) target = i;
        // The game steps on to the next piece when the sea rows run out. Both bytes go in one write.
        return Task.FromResult(session.Write(MapPieceAddress, (byte)(target - 1), 0)
            ? "The next carrier is coming into view. The game lands you on it and the next stage begins." : Gone);
    }
}
