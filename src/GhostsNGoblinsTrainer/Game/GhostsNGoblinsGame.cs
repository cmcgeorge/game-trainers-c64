using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace GhostsNGoblinsTrainer.Game;

public static class GhostsNGoblinsGame
{
    public const int ArmourAddress = 0x3527;

    public const byte SteelArmour = 0x40;

    private const string Gone = "The game is no longer running.";

    private static readonly GameField Score = new("score", "Score", 0x3598, ValueCodec.BcdHighFirst(2), 0, 999_900,
        "Kept in hundreds, so it is rounded down to a multiple of 100.") { Scale = 100 };

    private static readonly GameField HighScore = new("high", "High score", 0x0D78, ValueCodec.BcdHighFirst(2), 0, 999_900,
        "Top score on the table, also kept in hundreds.") { Scale = 100 };

    private static readonly GameField Lives = new("lives", "Lives", 0x359A, ValueCodec.Byte, 0, 99,
        "Remaining knights. The row of helmets updates when a life is lost or gained.");

    private static readonly GameField Clock = new("clock", "Clock (mss)", 0x359B, ValueCodec.BcdHighFirst(2), 0, 959,
        "Minutes and seconds left on the stage clock, for example 300 for 3:00.")
    {
        Adjust = value => value / 100 * 100 + Math.Min(value % 100, 59),
        Format = value => $"{value / 100}:{value % 100:00}",
    };

    private static readonly GameField Weapon = new("weapon", "Weapon", 0x3528, ValueCodec.Byte, 1, 5,
        "1 lance, 2 torch, 3 sword, 4 axe, 5 shield.");

    private static readonly GameField Stage = new("stage", "Stage", 0x3536, ValueCodec.Byte, 0, 3,
        "0 graveyard and forest, 1 ice palace and village, 2 clouds and fire bridge, 3 caverns and castle.");

    public static GameDefinition Definition { get; } = new(
        "Ghosts 'n Goblins", "Elite Systems, 1986", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x0954, "A2068A0AA8AD9835D9780D904CD008AD"),
            new(0x0F88, "F8186D99358D99359010AD9835186901"),
            new(0x28E0, "A9408D27358DA134A90E8D91348DB134"),
        },
        new[] { Score, HighScore, Lives, Clock, Weapon, Stage },
        new GamePatch[]
        {
            new("lives", "Unlimited lives", "Dying or running out of time never takes a knight away.",
                new PatchSite(0x0936, "CE9A35", "AD9A35")),
            new("invincible", "Invincibility", "Monsters, projectiles and traps pass right through Sir Arthur.",
                new PatchSite(0x1141, "A9FC", "60FC")),
            new("armour", "Keep steel armour", "Taking a hit never strips Arthur down to his boxers.",
                new PatchSite(0x1166, "6940", "6900")),
            new("clock", "Freeze the stage clock", "The countdown at the top left stops ticking.",
                new PatchSite(0x0F3C, "E901", "E900")),
            new("weapon", "Keep current weapon", "Weapon pickups will not replace the weapon you carry.",
                new PatchSite(0x172D, "8D2835", "AD2835")),
        },
        new GameAction[]
        {
            new("Restore steel armour", "Puts Arthur back in steel armour if he was knocked down to his boxers.", RestoreArmour),
            new("Reset clock to 3:00", "Sets the stage countdown back to three minutes.", ResetClock),
            new("Equip sword", "Gives Arthur the fast-flying sword (weapon 3).", (s, _) => Equip(s, 3, "sword")),
            new("Equip shield", "Gives Arthur the shield (weapon 5), the best weapon against the dragon.", (s, _) => Equip(s, 5, "shield")),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "On the Remember (+7) disk, press Space at the intro and again at the instructions. Then press H for the plain game, or T and answer its cheat questions. Any you answer Y show up here as cheats that are on.",
            "Press fire on the title screen to start.",
        });

    private static Task<string> RestoreArmour(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Write(ArmourAddress, SteelArmour) ? "Steel armour restored." : Gone);

    private static Task<string> ResetClock(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Clock, 300) ? "Stage clock reset to 3:00." : Gone);

    private static Task<string> Equip(TrainerSession session, int weapon, string name) =>
        Task.FromResult(session.Set(Weapon, weapon) ? $"Equipped the {name}." : Gone);
}
