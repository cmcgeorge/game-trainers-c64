using System.Text;
using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace PitfallAdvTrainer.Game;

/// <summary>
/// Pitfall Adv (Mark D. Rejhon, 1986). The game is a BASIC program, so its "code" is the tokenised text at $0801 and
/// every address here points into a BASIC line. They are explained in docs/PitfallAdv.md.
/// </summary>
public static class PitfallAdvGame
{
    /// <summary>The line BASIC is running, low byte first.</summary>
    public const int CurrentLineAddress = 0x0039;

    /// <summary>$00 while a program runs, $80 at the READY prompt.</summary>
    public const int DirectModeAddress = 0x009D;

    /// <summary>The KERNAL's keyboard buffer.</summary>
    public const int KeyBufferAddress = 0x0277;

    /// <summary>How many keys wait in the keyboard buffer.</summary>
    public const int KeyCountAddress = 0x00C6;

    /// <summary>The cursor's row when the INPUT under way began.</summary>
    public const int InputRowAddress = 0x00C9;

    /// <summary>The cursor's column when the INPUT under way began.</summary>
    public const int InputColumnAddress = 0x00CA;

    /// <summary>The cursor's column now.</summary>
    public const int CursorColumnAddress = 0x00D3;

    /// <summary>The cursor's row now.</summary>
    public const int CursorRowAddress = 0x00D6;

    /// <summary>A question the game asks: the BASIC line of its INPUT, the words on screen, and the answer that goes on.</summary>
    public sealed record Question(int Line, string Text, string Answer);

    /// <summary>Every INPUT in the program, in the order a winning game meets them.</summary>
    public static IReadOnlyList<Question> Questions { get; } = new Question[]
    {
        new(940, "PRESS RETURN TO START", ""),
        new(1060, "1.WALK AHEAD", "YES"),
        new(1560, "2.PICK UP RING", "YES"),
        new(1630, "3.JUMP OVER OR JUMP IN", "IN"),
        new(1960, "4.WALK AHEAD", "YES"),
        new(2340, "5.CLIMB DOWN OR GO ON", "DOWN"),
        new(2430, "6.PICK UP DIAMOND", "YES"),
        new(2510, "7.WALK AHEAD", "YES"),
        new(2680, "8.SWIM AHEAD", "YES"),
        new(2750, "9.DODGE OR GO BACK FROM ELECTRIC EEL", "DODGE"),
        new(2910, "10.GET UP FROM WATER", "YES"),
        new(3090, "11.PICK UP MONEY", "YES"),
        new(3160, "12.JUMP OVER TWO TIMES", "YES"),
        new(3300, "13.WALK AHEAD", "YES"),
        new(3650, "14.JUMP IN OR JUMP OVER", "IN"),
        new(3830, "15.PICK UP KEY", "YES"),
        new(3960, "16.OPEN DOORS AND ENTER", "YES"),
        new(4190, "WHAT WORD", "DIAMONDS"),
        new(1750, "WANT TO PLAY AGAIN", "YES"),
    };

    private const string Gone = "The game is no longer running.";

    private static readonly GameField JungleWalk = new("walk1", "Jungle walk (steps)", 0x1223, ValueCodec.CharDigits(2), 1, 99,
        "The walk after question 1. The game sets 20 steps, about 9 seconds. A new number counts from the next time the walk starts.");

    private static readonly GameField TunnelWalk = new("walk2", "Tunnel walk (steps)", 0x19E7, ValueCodec.CharDigits(2), 1, 99,
        "The walk after question 4. The game sets 30 steps, about 8 seconds.");

    private static readonly GameField CavernWalk = new("walk3", "Cavern walk (steps)", 0x25F9, ValueCodec.CharDigits(2), 1, 99,
        "The walk after question 13. The game sets 42 steps, about 9 seconds.");

    private static readonly GameField CrownWalk = new("walk4", "Walk to the crown (steps)", 0x2EC6, ValueCodec.CharDigits(2), 1, 99,
        "The last walk, after the puzzle. The game sets 20 steps, about 10 seconds.");

    private static readonly GameField ScorePause = new("pause", "Score screen pause", 0x3598, ValueCodec.CharDigits(4), 0, 9999,
        "How long the final score stays on screen, in turns of an empty loop. The game sets 8000, about 20 seconds; 1000 is about 2.");

    private static readonly GameField Line = new("line", "Where the game is", CurrentLineAddress, ValueCodec.Word, 0, 65535,
        "The question on screen, or the BASIC line being run between questions.")
    {
        ReadOnly = true,
        Format = Describe,
    };

    /// <summary>Everything the trainer knows about the game.</summary>
    public static GameDefinition Definition { get; } = new(
        "Pitfall Adv", "Mark D. Rejhon, 1986", JoystickPort: null,
        new MemorySignature[]
        {
            // "PITFALL ADV 1986" in line 140, "THIS IS AN ADVEN" in line 900, "UNSCRAMBLE THESE" in line 4120, and the
            // end of the program, so that a line of a different length anywhere moves at least one of them.
            new(0x096C, "50495446414C4C204144562031393836"),
            new(0x1000, "5448495320495320414E20414456454E"),
            new(0x2DD4, "554E534352414D424C45205448455345"),
            new(0x359C, "3A825700AB3556138920313638300000"),
        },
        new[] { JungleWalk, TunnelWalk, CavernWalk, CrownWalk, ScorePause, Line },
        new GamePatch[]
        {
            new("wrong", "Wrong answers don't end the game",
                "A losing answer at question 3, 5, 7, 8, 9, 10, 12, 14 or 16 is taken as the right one, and the game goes on.",
                new PatchSite(0x1740, "31363630", "31383430"),
                new PatchSite(0x1D8A, "32333434", "32333530"),
                new PatchSite(0x1F84, "32353430", "32353635"),
                new PatchSite(0x20D0, "32353430", "32373030"),
                new PatchSite(0x216F, "32373830", "32383130"),
                new PatchSite(0x22ED, "32393430", "32393730"),
                new PatchSite(0x24EF, "32393430", "33313830"),
                new PatchSite(0x28BE, "33363830", "33373130"),
                new PatchSite(0x2C0F, "4F24B22259455322", "4F24B24F24202020")),
            new("door", "The doors open without the key", "Question 16 lets you in even if you left the key behind at question 15.",
                new PatchSite(0x2C5C, "4E24B22259455322", "4E24B24E24202020")),
            new("puzzle", "Any word solves the puzzle", "Whatever you type at WHAT WORD is accepted, and you walk on to the crown.",
                new PatchSite(0x2E7A, "34323330", "34323630")),
            new("treasures", "Every treasure counts at the end",
                "The final score lists the ring, the diamond and the money, 500 points each, whether you picked them up or not.",
                new PatchSite(0x3482, "34383030", "34373735"),
                new PatchSite(0x34D4, "34383530", "34383230"),
                new PatchSite(0x3529, "34393130", "34383730")),
        },
        new GameAction[]
        {
            new("Type the right answer", "Types the answer that goes on at the question on screen and presses RETURN. At WANT TO PLAY AGAIN it types YES.", TypeAnswer),
            new("Shorten every walk", "Cuts the four walking scenes to one step each. A walk already under way finishes at its old length.", ShortenWalks),
            new("Restore the walks", "Puts the four walks back to 20, 30, 42 and 20 steps.", RestoreWalks),
        },
        new[]
        {
            "The game is played from the keyboard: type an answer and press RETURN. It doesn't use a joystick.",
            "After loading it shows HELLO for about seven seconds and then waits for RETURN. From then on every screen ends in a numbered question.",
            "Type answers in full: YES, NO, IN, OVER, DOWN, GO ON, DODGE or BACK. The game only looks for the losing word at each question, so anything else goes on.",
            "The trainer changes the game's BASIC lines in memory. If you stop the program and change a line yourself, the trainer no longer recognises it: load the game again.",
        });

    /// <summary>What a BASIC line number means to the player.</summary>
    public static string Describe(long line)
    {
        // The words are the game's own, so the player can match them to the screen.
        if (Questions.FirstOrDefault(q => q.Line == line) is { } question)
            return question.Answer.Length == 0 ? question.Text : question.Text + "?";
        return line switch
        {
            < 940 => "Title",
            >= 4260 and < 4690 => "Walking to the crown",
            >= 4690 and <= 4950 => "Final score",
            >= 0xFF00 => "Stopped at READY",
            _ => $"Line {line}",
        };
    }

    private static Task<string> TypeAnswer(TrainerSession session, CancellationToken ct)
    {
        if (session.Read(Line) is not { } line) return Task.FromResult(Gone);
        var ram = session.Snapshot();
        // BASIC keeps the last line number after a program stops, so ask whether one is running as well.
        if (ram[DirectModeAddress] != 0 || Questions.FirstOrDefault(q => q.Line == line) is not { } question)
            return Task.FromResult("The game isn't asking anything right now. Wait for a question mark, then press this again.");
        // INPUT reads the screen line, not the keys, so letters already there would be joined to the answer.
        if (ram[CursorColumnAddress] != ram[InputColumnAddress] || ram[CursorRowAddress] != ram[InputRowAddress])
            return Task.FromResult("Delete what you have typed after the question mark, then press this again.");

        var keys = Encoding.ASCII.GetBytes(question.Answer + "\r");
        // The count goes in last: the KERNAL starts taking keys as soon as it is above zero.
        if (!session.Write(KeyBufferAddress, keys) || !session.Write(KeyCountAddress, (byte)keys.Length)) return Task.FromResult(Gone);
        return Task.FromResult(question.Answer.Length == 0
            ? "Pressed RETURN to start the game."
            : $"Typed {question.Answer} at \"{question.Text}\".");
    }

    private static Task<string> ShortenWalks(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(SetWalks(session, 1, 1, 1, 1) ? "Every walk now takes one step." : Gone);

    private static Task<string> RestoreWalks(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(SetWalks(session, 20, 30, 42, 20) ? "The walks are back to 20, 30, 42 and 20 steps." : Gone);

    private static bool SetWalks(TrainerSession session, int jungle, int tunnel, int cavern, int crown) =>
        session.Set(JungleWalk, jungle) && session.Set(TunnelWalk, tunnel) && session.Set(CavernWalk, cavern) && session.Set(CrownWalk, crown);
}
