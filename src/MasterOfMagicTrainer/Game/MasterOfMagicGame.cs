using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace MasterOfMagicTrainer.Game;

/// <summary>Master of Magic (Mastertronic, 1985). Addresses are explained in docs/MasterOfMagic.md.</summary>
public static class MasterOfMagicGame
{
    /// <summary>Coordinates of the Amulet of Immortality (item slot 21). Setting both to 0 places it in your inventory.</summary>
    public const int AmuletXAddress = 0x3F85, AmuletYAddress = 0x3FC5;

    private static readonly GameField Body = new("body", "Body strength", 0x4EC5, ValueCodec.Byte, 0, 30,
        "Your physical health. At zero the game ends.");

    private static readonly GameField MaxBody = new("maxbody", "Max body strength", 0x4E85, ValueCodec.Byte, 1, 30,
        "Ceiling for natural healing and potions.");

    private static readonly GameField Mind = new("mind", "Mind (mana)", 0x4F46, ValueCodec.Byte, 0, 30,
        "Magical power spent whenever you cast a spell.");

    private static readonly GameField MaxMind = new("maxmind", "Max mind (mana)", 0x4F05, ValueCodec.Byte, 1, 30,
        "Ceiling for mana recovery.");

    private static readonly GameField Attack = new("attack", "Attack power", 0x4D89, ValueCodec.Byte, 0, 255,
        "Base melee strike power before weapon bonuses (starts at 18).");

    private static readonly GameField Defense = new("defense", "Defense rating", 0x4DC7, ValueCodec.Byte, 0, 255,
        "Reduces incoming monster blows (starts at 40).");

    private static readonly GameField Dexterity = new("dexterity", "Dexterity", 0x4E05, ValueCodec.Byte, 0, 255,
        "Hit accuracy in combat (starts at 25).");

    private static readonly GameField Capacity = new("capacity", "Carry capacity", 0x4ADA, ValueCodec.Byte, 1, 15,
        "How many objects you can carry at once without rings or chests (starts at 1, up to 15).");

    private static readonly GameField PlayerX = new("x", "Cavern X", 0x3F70, ValueCodec.Byte, 0, 255,
        "Horizontal tile coordinate in the caverns (starts at 123).");

    private static readonly GameField PlayerY = new("y", "Cavern Y", 0x3FB0, ValueCodec.Byte, 0, 255,
        "Vertical tile coordinate in the caverns (starts at 148).");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Master of Magic", "Mastertronic, 1985", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x0810, "A9018DDB038DDA03A50129FE850120275B20"), // main initialization and entry
            new(0x24BC, "AEA703BD894D4A4A4A186D8A038D8A03"),     // combat damage calculation
            new(0x2BDE, "A000AD464F0A8DBB03ADBB03C9081009"),     // status bar mana and body bar renderer
        },
        new[] { Body, MaxBody, Mind, MaxMind, Attack, Defense, Dexterity, Capacity, PlayerX, PlayerY },
        new GamePatch[]
        {
            new("body", "Unlimited body strength", "Monsters and traps never lower your body strength.",
                new PatchSite(0x24D0, "ED8A03", "E900EA"), new PatchSite(0x2DF8, "4EC54E", "ADC54E")),
            new("mind", "Unlimited mind (mana)", "Spells and mental attacks never drain your mana.",
                new PatchSite(0x2E93, "FDD557", "E900EA"), new PatchSite(0x3A66, "CE464F", "AD464F"), new PatchSite(0x2E02, "4E464F", "AD464F")),
            new("onehit", "One-hit kills", "Any melee strike or offensive spell slays the target monster at once.",
                new PatchSite(0x2B49, "ED8A03", "A9FF18"), new PatchSite(0x3AEF, "EDA803", "E9FFEA")),
            new("clock", "Freeze the game clock", "Stops the status bar timer from advancing.",
                new PatchSite(0x2C50, "CEBC03", "60EAEA")),
        },
        new GameAction[]
        {
            new("Refill body and mind", "Restores body and mind to 30/30.", Refill),
            new("Empower hero", "Raises attack, defense and dexterity to 200 and carry capacity to 15.", Empower),
            new("Claim the Amulet of Immortality", "Places the Amulet of Immortality directly into your inventory.", ClaimAmulet),
            new("Teleport to the Amulet chamber", "Moves you to the cavern chamber holding the Amulet of Immortality (31, 150).", TeleportToAmulet),
            new("Teleport to the cavern entrance", "Moves you back to the starting chamber (123, 148) to win once you hold the Amulet.", TeleportToStart),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "On the Remember (+2) release, press Space at the crack intro, then answer the two trainer questions with N or Y. Our Unlimited body and mind patches use the same instructions and stay in sync.",
            "Push fire on the title screen to enter the caverns.",
            "Hold fire to open the action menu (Fight, Cast, Take, Drop, Use, Examine), push up or down to pick a command, and release fire.",
            "To win the game, retrieve the Amulet of Immortality and return to the starting chamber at (123, 148).",
        });

    private const string Gone = "The game is no longer running.";

    private static Task<string> Refill(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(MaxBody, 30) && session.Set(Body, 30) && session.Set(MaxMind, 30) && session.Set(Mind, 30)
            ? "Body and mind are back to 30/30." : Gone);

    private static Task<string> Empower(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Attack, 200) && session.Set(Defense, 200) && session.Set(Dexterity, 200) && session.Set(Capacity, 15)
            ? "Attack, defense and dexterity are at 200, and carry capacity is 15." : Gone);

    private static Task<string> ClaimAmulet(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Write(AmuletXAddress, 0) && session.Write(AmuletYAddress, 0)
            ? "The Amulet of Immortality is now in your inventory." : Gone);

    private static Task<string> TeleportToAmulet(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(PlayerX, 31) && session.Set(PlayerY, 150)
            ? "Teleported to the Amulet chamber at (31, 150)." : Gone);

    private static Task<string> TeleportToStart(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(PlayerX, 123) && session.Set(PlayerY, 148)
            ? "Teleported to the cavern entrance at (123, 148)." : Gone);
}
