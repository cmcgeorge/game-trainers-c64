using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace LastNinjaTrainer.Game;

public static class LastNinjaGame
{
    public const int EnergyTargetAddress = 0x00C7;

    public const int SavedLivesAddress = 0x00DF;

    private const string Gone = "The game is no longer running.";

    private static readonly GameField Lives = new("lives", "Lives", 0x009B, ValueCodec.Byte, 1, 99,
        "Remaining ninjas.");

    private static readonly GameField Energy = new("energy", "Health", 0x00C8, ValueCodec.Byte, 1, 32,
        "Armakuni's health bar (1 to 32).");

    private static readonly GameField FoeDamage = new("foedamage", "Enemy damage taken", 0x02B9, ValueCodec.Byte, 0, 32,
        "Damage dealt to the current guard (0 full health to 32 defeated).");

    private static readonly GameField Room = new("room", "Screen number", 0x00A2, ValueCodec.Byte, 1, 30,
        "Current screen within the level (1 at the start of the level).");

    private static readonly GameField Stars = new("stars", "Shurikens", 0x03FA, ValueCodec.Byte, 0, 255,
        "Remaining throwing stars once collected.");

    private static readonly GameField SmokeBombs = new("smoke", "Smoke bombs", 0x03FB, ValueCodec.Byte, 0, 255,
        "Remaining smoke bombs once collected.");

    public static GameDefinition Definition { get; } = new(
        "The Last Ninja", "System 3, 1987", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x5452, "A007A9009910029948029918028810F4"),
            new(0x63CB, "48BD2B65851085128514BD2C6585111869048515"),
            new(0x6E79, "A9FF8D00DCAD00DC49FF85B5AD01DCC9FFF00D"),
        },
        new[] { Lives, Energy, FoeDamage, Room, Stars, SmokeBombs },
        new GamePatch[]
        {
            new("lives", "Unlimited lives", "Dying in traps, water or combat never subtracts a life.",
                new PatchSite(0x7887, "C69B", "C59B")),
            new("energy", "Unlimited health", "Enemy strikes and projectiles never reduce Armakuni's health bar.",
                new PatchSite(0x6D7B, "49FF", "60EA")),
            new("onehit", "One-hit kills", "Any blow you land immediately defeats the opposing guard.",
                new PatchSite(0x6D98, "6DB902", "A920EA")),
        },
        new GameAction[]
        {
            new("Refill health", "Restores Armakuni's health bar to 32.", RefillHealth),
            new("Defeat current guard", "Sets the opposing guard's damage taken to 32.", DefeatGuard),
            new("Stock 99 shurikens and smoke bombs", "Sets both shurikens and smoke bombs to 99.", StockAmmo),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "Boot side A (LNINJA1A.D64) in drive 8. When the loader asks for the next disk side, attach LNINJA1B.D64, LNINJA1C.D64 or LNINJA1D.D64 in drive 8 and press fire.",
            "Diagonals walk along the paths, and up, down, left and right take small steps. With fire held, directions punch, kick, throw or somersault, and a diagonal bends down to pick up what is in front of you.",
            "Space changes weapon, and F3 and F5 change the object in your hand. F1 turns the music on or off and F7 pauses. RUN/STOP, which is Esc on a PC keyboard, costs you a life.",
        });

    private static Task<string> RefillHealth(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Energy, 32) && session.Write(EnergyTargetAddress, 32)
            ? "Health restored to 32." : Gone);

    private static Task<string> DefeatGuard(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(FoeDamage, 32) ? "Guard defeated." : Gone);

    private static Task<string> StockAmmo(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(SmokeBombs, 99) && session.Set(Stars, 99)
            ? "Shurikens and smoke bombs stocked to 99." : Gone);
}
