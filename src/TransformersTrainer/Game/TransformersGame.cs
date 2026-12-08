using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace TransformersTrainer.Game;

/// <summary>Transformers (Denton Designs / Ocean, 1985). Addresses are explained in docs/Transformers.md.</summary>
public static class TransformersGame
{
    /// <summary>Which of the five Autobots is in play (0-4).</summary>
    public const int RobotAddress = 0xC868;

    /// <summary>Each Autobot's full shields, firepower and strength: five bytes each, in that order.</summary>
    public const int ShieldsMaxTable = 0xC934, FirepowerMaxTable = 0xC939, StrengthMaxTable = 0xC93E;

    private static readonly GameField Score = new("score", "Score", 0xC8A2, ValueCodec.BcdHighFirst(4), 0, 9_999_999,
        "Seven digits.");

    private static readonly GameField Shields = new("shields", "Shields", 0x8EF7, ValueCodec.Byte, 1, 127,
        "The red bar. Hits wear it down, and at none the Autobot is destroyed. It doesn't come back by itself.");

    private static readonly GameField Firepower = new("firepower", "Firepower", 0x8EF1, ValueCodec.Byte, 0, 127,
        "The green bar. Every shot uses one; at none your Autobot can't fire.");

    private static readonly GameField Strength = new("strength", "Strength", 0x8EF4, ValueCodec.Byte, 0, 127,
        "The blue bar. Moving uses it and standing still brings it back, up to the Autobot's own maximum. At none the shields start to drain.");

    private static readonly GameField Clock = new("clock", "Clock (mmss)", 0xC8A6, ValueCodec.BcdHighFirst(2), 0, 2959,
        "Minutes and seconds played, for example 1230 for 12:30. The game ends at 30:00.")
    { Adjust = value => value / 100 * 100 + Math.Min(value % 100, 59) };

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Transformers", "Denton Designs / Ocean, 1985", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x9014, "F818A203B9278F7DA2C89DA2C888CA10"), // add points to the score
            new(0x90BF, "ADF68ECDF78EF00AB005EEF68ED003"),   // move the shields bar toward the real value
            new(0xBA26, "AE68C8BD34C98DF78EBD39C98DF18E"),   // fill the bars for a newly chosen Autobot
            new(0x93CB, "A006ADA6C8D95094F0088810F838A200"), // once a minute: check the clock against a list
        },
        new[] { Score, Shields, Firepower, Strength, Clock },
        new GamePatch[]
        {
            new("shields", "Unlimited shields", "Hits, and running out of strength, no longer wear the shields down.",
                new PatchSite(0x8F84, "F9638F", "E900EA"), new PatchSite(0x8FB7, "F96B8F", "E900EA"),
                new PatchSite(0x8FDF, "E901", "E900")),
            new("firepower", "Unlimited firepower", "Shoot as often as you like.",
                new PatchSite(0xA539, "CE", "AD")),
            new("strength", "Unlimited strength", "Moving no longer tires your Autobot.",
                new PatchSite(0x9083, "FD4D8F", "E900EA")),
            new("time", "No time limit", "At 30:00 the clock starts again from 0:00 instead of ending the game.",
                new PatchSite(0x904B, "A0018CC783", "A0008CC783")),
        },
        new GameAction[]
        {
            new("Repair this Autobot", "Fills the three bars of the Autobot in play to its own maximum.", Repair),
            new("Turn back the clock", "Sets the clock to 0:00, so you have the full 30 minutes again.", (s, _) => Task.FromResult(
                s.Set(Clock, 0) ? "The clock is back at 0:00." : Gone)),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "With the five Autobots shown at the bottom, push left or right to choose one and press fire to send it in.",
            "Fire shoots once your Autobot has moved and faces a direction. Every shot uses firepower.",
            "Moving uses strength, which comes back while you stand still. With no strength the shields drain, and with no shields the Autobot is destroyed.",
            "The game ends when the clock reaches 30:00.",
        });

    private const string Gone = "The game is no longer running.";

    private static Task<string> Repair(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(RobotAddress) is not { } robot) return Task.FromResult(Gone);
        if (robot > 4) return Task.FromResult("No Autobot is in play. Choose one first.");
        if (session.ReadByte(ShieldsMaxTable + robot) is not { } shields || session.ReadByte(FirepowerMaxTable + robot) is not { } firepower
            || session.ReadByte(StrengthMaxTable + robot) is not { } strength)
            return Task.FromResult(Gone);
        bool ok = session.Set(Shields, shields) && session.Set(Firepower, firepower)
            && session.Write(Strength.Address, strength, 0); // strength is 16-bit, high byte first here
        return Task.FromResult(ok ? $"Shields {shields}, firepower {firepower}, strength {strength}." : Gone);
    }
}
