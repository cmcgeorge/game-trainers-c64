using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace JetSetWillyTrainer.Game;

/// <summary>Jet Set Willy (Software Projects, 1985). Addresses are explained in docs/JetSetWilly.md.</summary>
public static class JetSetWillyGame
{
    /// <summary>The room Willy is in, 0-59.</summary>
    public const int RoomAddress = 0x0E;

    /// <summary>Spare lives. Losing a life with none left makes this $FF and ends the game.</summary>
    public const int LivesAddress = 0x41;

    /// <summary>Non-zero once Maria has left the Master Bedroom.</summary>
    public const int MariaGoneAddress = 0x0400;

    /// <summary>Maria leaves when a pick-up brings the count of items to this.</summary>
    public const int ItemsForMaria = 50;

    /// <summary>The Master Bedroom, where Maria waits.</summary>
    public const int BedroomRoom = 35;

    /// <summary>What an action says when the game has gone.</summary>
    internal const string Gone = "The game is no longer running.";

    private static readonly GameField Lives = new("lives", "Spare lives", LivesAddress, ValueCodec.Byte, 0, 10,
        "The dancing Willies under the panel. Lose a life with none left and the game is over. A smaller number shows after the next life is lost.");

    private static readonly GameField Items = new("items", "Items collected", 0x0401, ValueCodec.BcdHighFirst(1), 0, Mansion.ItemCount,
        "Out of 80. Maria leaves the Master Bedroom when a pick-up brings this to 50; a number set here doesn't move her, so use Send Maria to bed. The panel shows it after the next pick-up.");

    private static readonly GameField Clock = new("clock", "Clock (hhmmss)", 0x37, ValueCodec.CharDigits(6), 0, 11_59_59,
        "The time on the panel. Type it as one number, for example 93000 for 9:30:00. The game starts at 7:00:00 and ends at 12:00:00.")
    {
        Adjust = value => value / 10000 * 10000 + Math.Min(value / 100 % 100, 59) * 100 + Math.Min(value % 100, 59),
        Format = value => $"{value / 10000}:{value / 100 % 100:00}:{value % 100:00}",
    };

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Jet Set Willy", "Software Projects, 1985", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x3460, "A53C8D477FA53B8D467FA93A8D457F"),          // draw the clock
            new(0x1647, "78F818AD010469018D0104C950D005"),          // count an item, and send Maria to bed at 50
            new(0x38EF, "A9008D15D0AD20D048A9018D20D0A94A8D13D4"),  // lose a life
            new(0x2E7C, "A5338557A5518559A54F855BA51C8558A50E855C"), // remember where Willy entered the room
        },
        new[] { Lives, Items, Clock },
        new GamePatch[]
        {
            new("lives", "Unlimited lives", "Losing a life no longer takes a Willy away.",
                new PatchSite(0x3977, "C641A541", "A541A541")),
            new("guardians", "Guardians can't hurt you", "Willy walks through everything that moves: guardians, arrows and Maria.",
                new PatchSite(0x3397, "2901F020", "2900F020")),
            new("hazards", "Hazards can't hurt you", "The deadly scenery that doesn't move becomes harmless, and Willy walks through it.",
                new PatchSite(0x11A4, "D0034CF015", "D0032CF015"), new PatchSite(0x11F5, "D0034CF015", "D0032CF015"),
                new PatchSite(0x12DC, "D0034CF015", "D0032CF015"), new PatchSite(0x132B, "D0034CF015", "D0032CF015"),
                new PatchSite(0x14AB, "D0034CF015", "D0032CF015"), new PatchSite(0x1B9A, "D0034CF015", "D0034CB31B")),
            new("falls", "Survive any fall", "Willy can drop any distance and land safely.",
                new PatchSite(0x1220, "A9FF8553", "A9008553")),
            new("clock", "Stop the clock", "Time stands still, so the game never reaches 12:00.",
                new PatchSite(0x3450, "F637B537", "A937B537")),
        },
        new GameAction[]
        {
            new("Send Maria to bed", "Maria leaves the Master Bedroom, as she does when you pick up the 50th item.", SendMariaToBed),
            new("Turn back the clock", "Sets the clock to 7:00:00, the time the game starts.", TurnBackTheClock),
        },
        new[]
        {
            "The joystick goes in port 2: left and right walk, fire jumps.",
            "This copy starts with a scrolling message: press Space. It then asks three questions, Unlimited lives, Stop time and Sprite collision; type Y or N for each. Any you answer Y show up here as cheats that are on.",
            "On the title screen press Return to start. During play, the keys A to L pause the game and Space carries on.",
            "Pick up the items scattered around the mansion. When the 50th is picked up Maria leaves the Master Bedroom, and the way to the bed is open.",
            "The clock starts at 7:00:00 and the game ends at 12:00:00, about five hours of play.",
            "Rooms lists every room and the items left in it. Go takes Willy there, onto the nearest floor that no guardian or arrow can reach. In a few rooms every floor is in reach: the trainer says so, and Willy should move off quickly.",
            "After losing a life Willy goes back to where he came into the room. If that place kills him again at once, turn on the cheats, or Go to another room.",
        });

    /// <summary>
    /// Whether a game is under way. On the title screen the room is left over from loading (above 59), or from the
    /// last game, which ended with the lives at $FF.
    /// </summary>
    public static bool InPlay(ReadOnlySpan<byte> ram) => ram[RoomAddress] < Mansion.RoomCount && ram[LivesAddress] < 0x80;

    /// <summary>Why an action can't be done now, or null if it can: the game has gone, or isn't under way.</summary>
    private static string? NotInPlay(TrainerSession session) =>
        session.ReadByte(RoomAddress) is null ? Gone : InPlay(session.Snapshot()) ? null : NewGameFirst;

    private const string NewGameFirst = "Start a game first.";

    private static Task<string> TurnBackTheClock(TrainerSession session, CancellationToken ct) => Task.FromResult(
        NotInPlay(session) ?? (session.Set(Clock, 7_00_00) ? "The clock is back at 7:00:00." : Gone));

    private static Task<string> SendMariaToBed(TrainerSession session, CancellationToken ct)
    {
        if (NotInPlay(session) is { } problem) return Task.FromResult(problem);
        if (session.ReadByte(MariaGoneAddress) is not { } gone || session.ReadByte(RoomAddress) is not { } room) return Task.FromResult(Gone);
        if (gone != 0) return Task.FromResult("Maria has already gone to bed.");
        if (!session.Write(MariaGoneAddress, 1)) return Task.FromResult(Gone);
        return Task.FromResult(room == BedroomRoom
            ? "Maria has gone to bed, but while Willy is in the Master Bedroom she stays where she is, and she can still kill him. Leave the room and come back."
            : "Maria has gone to bed, and the Master Bedroom is open.");
    }
}
