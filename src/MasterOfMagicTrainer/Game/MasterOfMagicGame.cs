using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace MasterOfMagicTrainer.Game;

/// <summary>Master of Magic (Mastertronic, 1985). Addresses are explained in docs/MasterOfMagic.md.</summary>
public static class MasterOfMagicGame
{
    /// <summary>Coordinates of the Amulet of Immortality (object 21). Setting both to 0 places it in your inventory.</summary>
    public const int AmuletXAddress = 0x3F85, AmuletYAddress = 0x3FC5;

    /// <summary>Where the Amulet lies at the start, guarded by the Minotaur.</summary>
    public const int AmuletChamberX = 31, AmuletChamberY = 150;

    /// <summary>The pedestal by the black pool: putting the Amulet down while standing here wins ($1B7F).</summary>
    public const int PedestalX = 119, PedestalY = 150;

    /// <summary>Set to <see cref="QuestDone"/> when the Amulet is laid on the pedestal; the main loop then plays the ending.</summary>
    public const int QuestAddress = 0x03C7;

    /// <summary>The value of <see cref="QuestAddress"/> that ends the game in victory.</summary>
    public const byte QuestDone = 0x7B;

    private static readonly GameField Body = new("body", "Body strength", 0x4EC5, ValueCodec.Byte, 0, 30,
        "Your physical health. At zero the game ends. Only potions bring it back.");

    private static readonly GameField MaxBody = new("maxbody", "Max body strength", 0x4E85, ValueCodec.Byte, 1, 30,
        "The most a healing potion can bring your body strength up to.");

    private static readonly GameField Mind = new("mind", "Mind", 0x4F46, ValueCodec.Byte, 0, 30,
        "Your power to cast spells. Each spell costs some, and a spell kept going, such as the Magical Shield, keeps costing more.");

    private static readonly GameField MaxMind = new("maxmind", "Max mind", 0x4F05, ValueCodec.Byte, 1, 30,
        "The most a potion that restores mind can bring it up to.");

    private static readonly GameField Attack = new("attack", "Attack power", 0x4D89, ValueCodec.Byte, 0, 255,
        "Base melee strike power before weapon bonuses (starts at 18).");

    private static readonly GameField Defense = new("defense", "Defense rating", 0x4DC7, ValueCodec.Byte, 0, 255,
        "Reduces incoming monster blows (starts at 40).");

    private static readonly GameField Dexterity = new("dexterity", "Dexterity", 0x4E05, ValueCodec.Byte, 0, 255,
        "Hit accuracy in combat (starts at 25).");

    private static readonly GameField PlayerX = new("x", "Cavern X", 0x3F70, ValueCodec.Byte, 0, 255,
        "Where you stand across the caverns (123 at the start). The four levels lie side by side, 32 squares wide each. A new value moves you at once, so choose open floor.");

    private static readonly GameField PlayerY = new("y", "Cavern Y", 0x3FB0, ValueCodec.Byte, 0, 255,
        "Where you stand the other way (148 at the start). A new value moves you at once, so choose open floor.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Master of Magic", "Mastertronic, 1985", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x0810, "A9018DDB038DDA03A50129FE850120275B20"), // main initialization and entry
            new(0x24BC, "AEA703BD894D4A4A4A186D8A038D8A03"),     // combat damage calculation
            new(0x2BDE, "A000AD464F0A8DBB03ADBB03C9081009"),     // status bar mana and body bar renderer
        },
        new[] { Body, MaxBody, Mind, MaxMind, Attack, Defense, Dexterity, PlayerX, PlayerY },
        new GamePatch[]
        {
            new("body", "Unlimited body strength", "Monsters' blows, and the potion that halves body strength, do you no harm.",
                new PatchSite(0x24D0, "ED8A03", "E900EA"), new PatchSite(0x2DF8, "4EC54E", "ADC54E")),
            new("mind", "Unlimited mind", "Casting costs nothing, a spell kept going costs no more, and the potion that halves your mind does nothing.",
                new PatchSite(0x2E93, "FDD557", "E900EA"), new PatchSite(0x3A66, "CE464F", "AD464F"), new PatchSite(0x2E02, "4E464F", "AD464F")),
            new("onehit", "One-hit kills", "Any melee strike or offensive spell slays the target monster at once.",
                new PatchSite(0x2B49, "ED8A03", "A9FF18"), new PatchSite(0x3AEF, "EDA803", "E9FFEA")),
            new("clock", "Freeze the game clock", "Stops the clock at the top right. The game has no time limit, so this only matters if you are timing yourself.",
                new PatchSite(0x2C50, "CEBC03", "60EAEA")),
        },
        new GameAction[]
        {
            new("Refill body and mind", "Restores body and mind to 30/30.", Refill),
            new("Empower hero", "Raises attack, defense and dexterity to 200.", Empower),
            new("Claim the Amulet of Immortality", "Places the Amulet of Immortality directly into your inventory.", ClaimAmulet),
            new("Teleport to the Amulet chamber", $"Moves you to where the Amulet lies, guarded by the Minotaur ({AmuletChamberX}, {AmuletChamberY}).", TeleportToAmulet),
            new("Teleport to the pedestal", $"Moves you beside the black pool ({PedestalX}, {PedestalY}). Put the Amulet down here to win.", TeleportToPedestal),
            new("Finish the quest", "Thelric takes his Amulet and sends you home: the game's own ending.", FinishQuest),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "On the Remember (+2) release, press Space at the intro. On the page that follows, Space reads the instructions and RUN/STOP (Esc in VICE) starts the game.",
            "Before the game it asks two questions. Answer N to leave unlimited body and mind to the trainer, or Y and the trainer shows them as on: they are the same changes.",
            "Fire leaves the demonstration and starts the game.",
            "The menu across the middle of the screen shows what you can do. Move its flashing cursor with the joystick and press fire to choose. RUN walks, and more choices appear as you go: Pick Up, Put Down, Attack, Cast and so on.",
            $"To win, bring the Amulet of Immortality to the pedestal by the black pool where you began ({PedestalX}, {PedestalY}) and put it down there.",
        });

    private const string Gone = "The game is no longer running.";

    private const string StartFirst = "Start a game first.";

    private static Task<string> Refill(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(MaxBody, 30) && session.Set(Body, 30) && session.Set(MaxMind, 30) && session.Set(Mind, 30)
            ? "Body and mind are back to 30/30." : Gone);

    private static Task<string> Empower(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Attack, 200) && session.Set(Defense, 200) && session.Set(Dexterity, 200)
            ? "Attack, defense and dexterity are at 200." : Gone);

    private static Task<string> ClaimAmulet(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(NotInPlay(session) ?? (session.Write(AmuletXAddress, 0) && session.Write(AmuletYAddress, 0)
            ? "The Amulet of Immortality is now in your inventory." : Gone));

    private static Task<string> TeleportToAmulet(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(NotInPlay(session) ?? (session.Set(PlayerX, AmuletChamberX) && session.Set(PlayerY, AmuletChamberY)
            ? $"Teleported to the Amulet chamber at ({AmuletChamberX}, {AmuletChamberY}). The Minotaur is close." : Gone));

    private static Task<string> TeleportToPedestal(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(NotInPlay(session) ?? (session.Set(PlayerX, PedestalX) && session.Set(PlayerY, PedestalY)
            ? "You are at the pedestal. Put the Amulet down here to win." : Gone));

    private static Task<string> FinishQuest(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(NotInPlay(session) ?? (session.Write(QuestAddress, QuestDone)
            ? "Thelric has his Amulet. Watch the message window for the ending." : Gone));

    /// <summary>Why a position can't be changed now, or null if it can. Before a game your position reads 0, 0.</summary>
    private static string? NotInPlay(TrainerSession session) =>
        session.ReadByte(PlayerX.Address) is not { } x || session.ReadByte(PlayerY.Address) is not { } y ? Gone
        : x == 0 && y == 0 ? StartFirst : null;
}
