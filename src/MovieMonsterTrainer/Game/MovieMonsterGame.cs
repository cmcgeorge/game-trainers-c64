using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace MovieMonsterTrainer.Game;

/// <summary>The Movie Monster Game (Epyx, 1986). Addresses are explained in docs/MovieMonster.md.</summary>
public static class MovieMonsterGame
{
    /// <summary>The film's objective: 0 Escape, 1 Lunch, 2 Search, 3 Destroy landmark, 4 Beserk.</summary>
    public const int ObjectiveAddress = 0x13;

    /// <summary>Non-zero once the objective is met, so that leaving the city earns its bonus.</summary>
    public const int ObjectiveMetAddress = 0x1B;

    /// <summary>Endurance is a 16-bit number; the bar shows its high byte.</summary>
    public const int EnduranceLowAddress = 0xB6;

    /// <summary>Value of <see cref="ObjectiveAddress"/> in a Lunch film.</summary>
    public const int Lunch = 1;

    private static readonly string[] Objectives = { "Escape", "Lunch", "Search", "Destroy landmark", "Beserk" };

    private static readonly GameField Score = new("score", "Score", 0x15, ValueCodec.Digits(6), 0, 999_999,
        "The score in the panel.");

    private static readonly GameField Endurance = new("endurance", "Endurance", 0xB7, ValueCodec.Byte, 1, 255,
        "The bar in the panel; 255 is full. The monster dies when it runs out, and recovers slowly between attacks.");

    private static readonly GameField Hunger = new("hunger", "Hunger", 0xB8, ValueCodec.Byte, 0, 255,
        "Lunch films only. Every bite brings it down; the bite that would take it below zero leaves you full.");

    private static readonly GameField Scream = new("scream", "Scream power", 0x709E, ValueCodec.Byte, 0, 100,
        "Each scream uses some. At none the monster can't scream.");

    private static readonly GameField Weapon = new("weapon", "Weapon power", 0x709F, ValueCodec.Byte, 0, 100,
        "For the monster's own weapon: fire, goo, laser, web or the sonic weapon.");

    private static readonly GameField Atomize = new("atomize", "Atomize power", 0x70A0, ValueCodec.Byte, 0, 100,
        "For the atomize action.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "The Movie Monster Game", "Epyx, 1986", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x3F37, "CE9B70F009A598D021CE9B70D01CA611"), // recover endurance
            new(0x3DC3, "A000B91500D005C8C00590F6B9150018"), // print the score
            new(0x3FF4, "85B5B9E83F85B1B9EB3F85B2B9EE3F85"), // draw a bar in the panel
            new(0x394D, "CEFA70106EA93B8DFA70EEF970203B39"), // once a second: clock and panel
        },
        new[] { Score, Endurance, Hunger, Scream, Weapon, Atomize },
        new GamePatch[]
        {
            new("endurance", "Unlimited endurance", "Nothing wears the monster down.",
                new PatchSite(0x3F1A, "85", "A5"), new PatchSite(0x3F1C, "9001", "9000")),
            new("actions", "Unlimited special actions", "Screaming, the monster's weapon and atomizing never run out.",
                new PatchSite(0x3C45, "8D", "AD"), new PatchSite(0x3C66, "8D", "AD"),
                new PatchSite(0x3CAA, "8D", "AD"), new PatchSite(0x3D1B, "8D", "AD")),
        },
        new GameAction[]
        {
            new("Full endurance", "Fills the endurance bar.", (s, _) => Task.FromResult(
                s.Write(EnduranceLowAddress, 0xFF, 0xFF) ? "Endurance is full." : Gone)),
            new("Recharge special actions", "Scream, weapon and atomize power back to 100.", Recharge),
            new("Objective met", "Counts this film's objective as done, so leaving the city earns the bonus.", MeetObjective),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "On the Nostalgia disk, press Space at the intro. In the menu, move down to START GAME and press Return. Leave the two cheats at NO for the trainer, or set YES and the trainer shows them as on.",
            "On the marquee, push left or right to pick the monster, the city or the action, and up or down to change it. Fire starts the film; fire again skips the trailers.",
            "The trainer connects when the film starts. The marquee and the cinema are a different program.",
            "Fire does the action shown in the panel. To choose another, hold fire, push up or down, and let go.",
            "Leaving the city at any edge ends the film. It pays a bonus once the objective is met: straight away for Escape and Beserk, when you're full in Lunch, when the landmark falls in Destroy, and when you find your young one in Search.",
        });

    private const string Gone = "The game is no longer running.";

    private static Task<string> Recharge(TrainerSession session, CancellationToken ct)
    {
        bool ok = session.Set(Scream, 100) && session.Set(Weapon, 100) && session.Set(Atomize, 100);
        return Task.FromResult(ok ? "Scream, weapon and atomize power are back to 100." : Gone);
    }

    private static Task<string> MeetObjective(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(ObjectiveAddress) is not { } objective || session.ReadByte(ObjectiveMetAddress) is not { } met)
            return Task.FromResult(Gone);
        string name = objective < Objectives.Length ? Objectives[objective] : "this objective";
        if (met != 0) return Task.FromResult($"{name}: already done. Leave the city at any edge to collect the bonus.");
        bool ok = session.Write(ObjectiveMetAddress, 0xFF) && (objective != Lunch || session.Set(Hunger, 0));
        return Task.FromResult(ok ? $"{name}: done. Leave the city at any edge to collect the bonus." : Gone);
    }
}
