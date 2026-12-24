using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace KarateChampTrainer.Game;

public static class KarateChampGame
{
    private const string Gone = "The game is no longer running.";

    private static readonly GameField Score = new("score", "White score", 0x40E6, ValueCodec.BcdLowFirst(1), 0, 9_900,
        "First two digits of White's score, kept in hundreds.") { Scale = 100 };

    private static readonly GameField FoeScore = new("foescore", "Red score", 0x40E7, ValueCodec.BcdLowFirst(1), 0, 9_900,
        "First two digits of Red's score, kept in hundreds.") { Scale = 100 };

    private static readonly GameField Clock = new("clock", "Round clock", 0x40BC, ValueCodec.BcdLowFirst(1), 0, 30,
        "Seconds left in the round (starts at 30).");

    private static readonly GameField Points = new("points", "White half-points", 0x40C2, ValueCodec.Byte, 0, 4,
        "Half-points scored this round (0 to 4, where 4 is two full points and wins the round).");

    private static readonly GameField FoePoints = new("foepoints", "Red half-points", 0x40C3, ValueCodec.Byte, 0, 4,
        "Red's half-points scored this round (0 to 4).");

    private static readonly GameField Wins = new("wins", "Match wins", 0x40D5, ValueCodec.Byte, 0, 99,
        "Matches won by White.");

    private static readonly GameField Dan = new("dan", "Stage / Dan", 0x4094, ValueCodec.Byte, 1, 12,
        "Current stage, counting from 1.");

    public static GameDefinition Definition { get; } = new(
        "Karate Champ", "Data East, 1985", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x6666, "A2008EF040B10C4A4A4A4A209466A50A186908"),
            new(0x5C92, "187DE6409DE640A9007DE8409DE840A9007DEA409DEA4060"),
            new(0x6480, "BDC240C90490208EF1402055C5A9008D7D64A901"),
        },
        new[] { Score, FoeScore, Clock, Points, FoePoints, Wins, Dan },
        new GamePatch[]
        {
            new("clock", "Stop the round clock", "The 30-second round timer stays frozen.",
                new PatchSite(0x6810, "8DBC40", "ADBC40")),
            new("invincible", "Opponent can't score", "Red's kicks and punches never land on White.",
                new PatchSite(0x5CAD, "E001D008BDB04049019DB04060", "E001D00768684C3F5CEAEA60EA")),
            new("onehit", "One-hit round win", "Any scoring strike by White immediately awards two full points and wins the round.",
                new PatchSite(0x5C59, "B102", "A904")),
        },
        new GameAction[]
        {
            new("Win current round", "Gives White two full points (4 half-points) and clears Red's points.", WinRound),
            new("Reset round clock to 30", "Sets the round timer back to 30 seconds.", ResetClock),
        },
        new[]
        {
            "The joystick goes in port 2: directions move and block, and fire with a direction throws punches and kicks.",
            "On the Cyberpunx crack, press Space at the intro, then turn infinite time on or off with a joystick in port 2. If you turn it on, it shows up here as a cheat that is on.",
            "Press any key during the demonstration for the option menu. Space changes the highlighted line and Return accepts it; the last Return starts the game.",
        });

    private static Task<string> WinRound(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Points, 4) && session.Set(FoePoints, 0)
            ? "White now has 4 half-points (2 full points)." : Gone);

    private static Task<string> ResetClock(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Clock, 30) ? "Round clock reset to 30." : Gone);
}
