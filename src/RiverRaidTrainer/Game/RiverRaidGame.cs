using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace RiverRaidTrainer.Game;

public static class RiverRaidGame
{
    /// <summary>What the game is doing: <see cref="NoGame"/>, 0 while a jet is flying, $31 while one waits to take off.</summary>
    public const int StateAddress = 0x86;

    /// <summary>Title screen, option screen, demonstration or game over.</summary>
    public const byte NoGame = 0xFF;

    /// <summary>The fine part of the fuel. Each frame takes some of it, and a borrow takes one from the fuel itself.</summary>
    public const int FuelFractionAddress = 0x6C;

    /// <summary>The digit beside PLANES in the game's copy of the panel, which is drawn only when the count changes.</summary>
    public const int PanelJetsAddress = 0x054D;

    /// <summary>The panel's character for the digit 0.</summary>
    public const byte PanelZero = 0xC0;

    /// <summary>What each of the twelve things on the river is: 7 to 13 are enemy craft, 14 a bridge, 15 a fuel depot.</summary>
    public const int ObjectTypesAddress = 0x0090;

    /// <summary>How many more steps each explosion has to run.</summary>
    public const int ObjectTimersAddress = 0x0596;

    public const int ObjectCount = 12;

    /// <summary>The first frame of an explosion, as the game writes it when a missile hits.</summary>
    public const byte Explosion = 2;

    /// <summary>The length the game gives an explosion.</summary>
    public const byte ExplosionSteps = 6;

    private const byte FirstEnemy = 7, LastEnemy = 13;

    private const string Gone = "The game is no longer running.";
    private const string NotStarted = "Start a game first: press F1 on the title screen.";

    private static readonly GameField Jets = new("jets", "Jets in reserve", 0x7A, ValueCodec.Byte, 0, 9,
        "The number beside PLANES. The panel itself catches up the next time a jet is lost or won; the button on the Cheats tab changes both at once.");

    private static readonly GameField Fuel = new("fuel", "Fuel", 0x6B, ValueCodec.Byte, 0, 255,
        "255 is a full tank. The warning sounds below 64 and the jet comes down at 0.");

    private static readonly GameField Score = new("score", "Score", 0x73, ValueCodec.BcdHighFirst(3), 0, 9_999_990,
        "The score of the player who is flying, kept in tens. The game ends the moment it would pass 9,999,990, so leave some room.") { Scale = 10 };

    private static readonly GameField Bridge = new("bridge", "Bridge", 0x71, ValueCodec.BcdHighFirst(2), 1, 9999,
        "The number beside BRIDGE: the next bridge to destroy.");

    private static readonly GameField Section = new("section", "River section", 0x70, ValueCodec.Byte, 1, 80,
        "How far down the river the game takes you to be. It decides how scarce fuel is and what the enemy does, from the next stretch of river drawn. It stops rising at 80.");

    private static readonly GameField OtherJets = new("otherjets", "Jets in reserve (other player)", 0x85, ValueCodec.Byte, 0, 9,
        "The waiting player's jets in a two-player game.");

    private static readonly GameField OtherScore = new("otherscore", "Score (other player)", 0x7E, ValueCodec.BcdHighFirst(3), 0, 9_999_990,
        "The waiting player's score in a two-player game. The panel shows it when their turn comes.") { Scale = 10 };

    public static GameDefinition Definition { get; } = new(
        "River Raid", "Activision, 1984", JoystickPort: 1,
        new MemorySignature[]
        {
            new(0x92A9, "18AC7D05A57429F085C0B925A1F86575"),
            new(0x8652, "AD01074AA56CB00638E9204C6286E927"),
            new(0x9181, "A5092901F01345878587A20AB57048B5"),
            // The panel's GAME BRIDGE label, which the game copies here when it starts. While a release's own menu
            // is on screen this is still text, so the trainer waits for the game itself.
            new(0x0500, "AEAFB0B1B2B3B4B5B6B7B8B9"),
        },
        new[] { Jets, Fuel, Score, Bridge, Section, OtherJets, OtherScore },
        new GamePatch[]
        {
            new("planes", "Unlimited jets", "Bringing out a new jet never takes one from the reserve.",
                new PatchSite(0x8592, "88", "EA")),
            new("fuel", "Unlimited fuel", "The fuel gauge stops falling.",
                new PatchSite(0x866E, "C66B", "246B")),
            new("enemies", "Fly through enemy craft", "Ships, helicopters, balloons and jets pass through you. You can still shoot them, and what they fire still hits.",
                new PatchSite(0x9B4F, "9017A5", "4C689B")),
            new("bridges", "Fly through bridges", "A bridge you haven't shot lets you through. It isn't destroyed, so it doesn't count as passed.",
                new PatchSite(0x9B47, "8DA5054C759A", "A9008DA505EA")),
            new("banks", "Fly over the river banks", "Touching land no longer destroys the jet.",
                new PatchSite(0x9B70, "8DA505", "2CA505")),
            new("everything", "Nothing destroys the jet", "Banks, bridges, enemy craft and enemy fire all leave the jet flying. Craft and bridges it touches blow up, for no points.",
                new PatchSite(0x8642, "F004A9", "4C5286")),
        },
        new GameAction[]
        {
            new("Refuel", "Fills the tank.", Refuel),
            new("Nine jets in reserve", "Gives the player who is flying nine jets in reserve, the most the game allows, and shows it on the panel.", NineJets),
            new("Clear the river", "Blows up every enemy craft on screen. Bridges and fuel depots are left alone, and nothing is scored.", ClearRiver),
        },
        new[]
        {
            "The joystick goes in port 1. In a two-player game the second player uses port 2.",
            "On the Remember release, press Space at the intro and again at the picture that follows, then RUN/STOP (Esc in VICE) at the instructions. Its menu then offers five cheats: move with the cursor keys, change an answer with Return, and press Return on START THE GAME. Any you answer yes show up here as cheats that are on.",
            "On the title screen, F3 chooses one of eight games and F1 starts it. Press fire or move the joystick to take off.",
            "Up flies faster and down slower. RUN/STOP pauses, and RUN/STOP again or any joystick move carries on.",
        });

    /// <summary>Whether a game is under way, rather than the title, the option screen, the demonstration or game over.</summary>
    public static bool InPlay(ReadOnlySpan<byte> ram) => ram[StateAddress] != NoGame;

    private static Task<string> Refuel(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Write(FuelFractionAddress, 0xFF) && session.Set(Fuel, 255) ? "Tank filled." : Gone);

    private static Task<string> NineJets(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(StateAddress) is not { } state) return Task.FromResult(Gone);
        if (state == NoGame) return Task.FromResult(NotStarted);
        return Task.FromResult(session.Set(Jets, 9) && session.Write(PanelJetsAddress, PanelZero + 9)
            ? "Nine jets in reserve." : Gone);
    }

    private static Task<string> ClearRiver(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(StateAddress) is not { } state) return Task.FromResult(Gone);
        if (state == NoGame) return Task.FromResult(NotStarted);
        int cleared = 0;
        for (int slot = 0; slot < ObjectCount; slot++)
        {
            // The game moves the whole table along by one as things scroll down, so look again just before writing.
            if (session.ReadByte(ObjectTypesAddress + slot) is not { } type) return Task.FromResult(Gone);
            if (type is < FirstEnemy or > LastEnemy) continue;
            // The timer first: an explosion that starts without one would last for most of a minute.
            if (!session.Write(ObjectTimersAddress + slot, ExplosionSteps) || !session.Write(ObjectTypesAddress + slot, Explosion))
                return Task.FromResult(Gone);
            cleared++;
        }
        return Task.FromResult(cleared switch
        {
            0 => "There were no enemy craft on screen.",
            1 => "Blew up one enemy craft.",
            _ => $"Blew up {cleared} enemy craft.",
        });
    }
}
