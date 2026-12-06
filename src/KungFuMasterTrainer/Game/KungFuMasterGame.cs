using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace KungFuMasterTrainer.Game;

/// <summary>Kung-Fu Master (Data East / US Gold, 1985). Addresses are explained in docs/KungFuMaster.md.</summary>
public static class KungFuMasterGame
{
    /// <summary>Game mode byte: 0 = paused, 1 = attract/demo, 2 = options screen, 3 = active gameplay.</summary>
    public const int ModeAddress = 0x0562;

    /// <summary>Entity slot index of the active floor boss ($FF when no boss is on screen).</summary>
    public const int BossSlotAddress = 0x0554;

    /// <summary>Base address of the entity energy array (slot 0 is Thomas; slots 1..5 are enemies and bosses).</summary>
    public const int EntityEnergyBase = 0x0545;

    private static readonly GameField Lives = new("lives", "Lives remaining", 0x0551, ValueCodec.Byte, 0, 7,
        "Reserve lives for Player 1. A new game starts with 2.");

    private static readonly GameField Energy = new("energy", "Player energy", 0x0545, ValueCodec.Byte, 0, 36,
        "Thomas's health bar. Standard full energy is 16; values up to 36 extend the bar.");

    private static readonly GameField Time = new("time", "Stage timer", 0x052B, ValueCodec.BcdLowFirst(2), 0, 7999,
        "Four-digit stage countdown. Each floor starts at 2000 (maximum 7999).");

    private static readonly GameField Score = new("score", "Player 1 score", 0x052D, ValueCodec.BcdLowFirst(3), 0, 999_999,
        "Six-digit score for Player 1.");

    private static readonly GameField HighScore = new("high", "High score", 0x053B, ValueCodec.BcdLowFirst(3), 0, 999_999,
        "Top score shown on the status bar.");

    private static readonly GameField Floor = new("floor", "Current floor", 0x0542, ValueCodec.Byte, 1, 5,
        "Active temple floor (1 to 5). Use the floor buttons on the right to keep the player record in step.");

    private static readonly GameField Player1Floor = new("p1floor", "Player 1 saved floor", 0x0543, ValueCodec.Byte, 1, 5,
        "Floor restored when Player 1 respawns.");

    private static readonly GameField Difficulty = new("difficulty", "Difficulty level", 0x056B, ValueCodec.Byte, 1, 5,
        "Chosen on the options screen before starting (1 = easiest, 5 = hardest).");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Kung-Fu Master", "Data East / US Gold, 1985", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x8000, "78A2FF9AD8200A8620461320D18320091458"), // main entry and initialization
            new(0xAD9D, "AD6205C901F05CAD86050A0A0AAABD2F"),     // score addition and extra life check
            new(0xAC58, "AD2C051008A9008D2B058D2C05A004A9"),     // status bar timer renderer
        },
        new[] { Lives, Energy, Time, Score, HighScore, Floor, Player1Floor, Difficulty },
        new GamePatch[]
        {
            new("lives", "Unlimited lives", "Dying never reduces your remaining lives.",
                new PatchSite(0xB02C, "DE5105", "EAEAEA")),
            new("energy", "Unlimited energy", "Grapplers, knives, projectiles and bosses deal no damage.",
                new PatchSite(0xAFEF, "E502", "EAEA")),
            new("time", "Freeze the stage clock", "The 2000-unit countdown never ticks down.",
                new PatchSite(0xAC3B, "E901", "E900")),
            new("onehit", "One-hit kills (enemies and bosses)", "A single punch or kick defeats any enemy or floor guardian.",
                new PatchSite(0x98C7, "DE4505", "A900EA"), new PatchSite(0xB137, "DE4505", "A900EA")),
        },
        new GameAction[]
        {
            new("Refill energy and time", "Restores full player energy (36) and resets the clock to 2000.", Refill),
            new("Weaken floor boss", "Drops the current boss's energy to 1 so the next hit finishes him.", WeakenBoss),
            JumpToFloor(1, "First floor — stick fighter boss."),
            JumpToFloor(2, "Second floor — boomerang thrower boss."),
            JumpToFloor(3, "Third floor — giant boss."),
            JumpToFloor(4, "Fourth floor — wizard boss."),
            JumpToFloor(5, "Fifth floor — Mr. X and Sylvia."),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "If you load the FAC crack, press N at the 'Prepare for disk' prompt and N at the 'Infinite lives' prompt.",
            "In the game's attract mode, press Space to open the options screen, then press F7 to start a one-player game.",
            "Walk toward the boss at the end of each floor (left on odd floors, right on even floors) and climb the stairs.",
            "Hold fire while pushing left or right to punch, or push up/down with fire for high, standing and crouching kicks.",
            "Shake the joystick left and right rapidly to break free when a grappler grabs Thomas.",
        });

    private const string Gone = "The game is no longer running.";

    private static Task<string> Refill(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Energy, 36) && session.Set(Time, 2000)
            ? "Energy is at 36 and the stage timer is back at 2000." : Gone);

    private static Task<string> WeakenBoss(TrainerSession session, CancellationToken ct)
    {
        byte? slot = session.ReadByte(BossSlotAddress);
        if (slot is null) return Task.FromResult(Gone);
        if (slot is 0 or >= 6) return Task.FromResult("No floor boss is active right now.");
        return Task.FromResult(session.Write(EntityEnergyBase + slot.Value, 1)
            ? "Boss energy is now 1. Land one more hit to finish the floor." : Gone);
    }

    private static GameAction JumpToFloor(int floor, string help) => new($"Set floor {floor}", help, (session, _) =>
    {
        bool ok = session.Set(Floor, floor) && session.Set(Player1Floor, floor);
        return Task.FromResult(ok ? $"Floor set to {floor}. Clear or restart the current life to load the floor layout." : Gone);
    });
}
