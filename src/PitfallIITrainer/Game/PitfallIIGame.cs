using System.Diagnostics;
using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace PitfallIITrainer.Game;

/// <summary>Pitfall II: Lost Caverns (Activision, 1984). Addresses are explained in docs/PitfallII.md.</summary>
public static class PitfallIIGame
{
    /// <summary>The cavern is this many screens wide. The trainer numbers them from 1 at the left.</summary>
    public const int Screens = 8;

    /// <summary>Levels in the game's tables, numbered here from 1 at the jungle floor. The last two are the bottom river.</summary>
    public const int Levels = 29;

    /// <summary>The deepest level a move can aim for: the last one above the bottom river.</summary>
    public const int DeepestFloor = 27;

    /// <summary><c>$80</c> while a game is being played.</summary>
    public const int GameStateAddress = 0x02;

    /// <summary>The value of <see cref="GameStateAddress"/> during play.</summary>
    public const byte Playing = 0x80;

    /// <summary>Six bytes: Harry's X, his Y on screen, the cross's level, his row on screen, the top row and the fine scroll.</summary>
    public const int PositionAddress = 0x19;

    /// <summary>Harry's X on a screen, in two-pixel steps.</summary>
    public const int HarryXAddress = 0x19;

    /// <summary>Every cross is at this X, and it is where the game's flight back to a cross ends.</summary>
    public const byte CrossX = 0x31;

    /// <summary>The screen row the animated river is drawn on, or <c>$C0</c> for none.</summary>
    public const int WaterRowAddress = 0x28;

    /// <summary>Three bytes of packed decimal, lowest pair first.</summary>
    public const int ScoreAddress = 0x45;

    /// <summary>Bit 7 pauses the game.</summary>
    public const int PauseAddress = 0x4B;

    /// <summary>Not zero once Rhonda, Quickclaw and the diamond are all found.</summary>
    public const int WonAddress = 0x4C;

    /// <summary>The screen being drawn, 0 to 7.</summary>
    public const int NextScreenAddress = 0x4D;

    /// <summary>The screen Harry is on, 0 to 7.</summary>
    public const int ScreenAddress = 0x4E;

    /// <summary>The screen of the cross Harry returns to, 0 to 7.</summary>
    public const int CrossScreenAddress = 0x4F;

    /// <summary>The level of the cross Harry returns to, plus 2.</summary>
    public const int CrossLevelAddress = 0x1B;

    /// <summary>Not zero while the game redraws the screen for a change of screen, which takes four frames.</summary>
    public const int RedrawAddress = 0x51;

    /// <summary>The side Harry came onto the screen from: 1 for the left. The cave rat can only be caught when it is 1.</summary>
    public const int EnteredFromAddress = 0x52;

    /// <summary>Harry's height above the floor of his level.</summary>
    public const int HeightAddress = 0x99;

    /// <summary>A scroll the game still owes.</summary>
    public const int ScrollAddress = 0x9F;

    /// <summary>What Harry is doing. Bit 7 marks a state that has just begun.</summary>
    public const int HarryStateAddress = 0xA1;

    /// <summary>The state in which Harry floats back to his cross, through anything in the way.</summary>
    public const byte Flying = 0x18;

    /// <summary>Harry's picture and the countdown of the state he is in.</summary>
    public const int PoseAddress = 0xA4;

    /// <summary>Frames of shaking left after a hard landing.</summary>
    public const int ShakeAddress = 0xA6;

    /// <summary>One byte for each level and screen: the high four bits are the treasure, the low four the creature.</summary>
    public const int ObjectMapAddress = 0xA182;

    /// <summary>One byte for each level, with a bit for each screen where the treasure has been taken.</summary>
    public const int FoundAddress = 0x77;

    /// <summary>The cave rat has no treasure of its own, so it is marked found at a place that has none.</summary>
    public const int RatFoundAddress = 0x77;

    /// <summary>The bit of <see cref="RatFoundAddress"/> for the cave rat.</summary>
    public const byte RatFoundMask = 0x02;

    private const string Gone = "The game is no longer running.";

    private static readonly GameField Score = new("score", "Score", ScoreAddress, ValueCodec.BcdLowFirst(3), 0, 999_999,
        "A game starts with 4,000 and a perfect one ends with 199,000.");

    private static readonly GameField CrossScreen = new("crossscreen", "Cross: screen", CrossScreenAddress, new Numbered(1, -1, Screens), 1, Screens,
        "The screen of the cross Harry is carried back to, counted from 1 at the left.");

    private static readonly GameField CrossLevel = new("crosslevel", "Cross: level", CrossLevelAddress, new Numbered(1, 2, DeepestFloor), 1, DeepestFloor,
        "The level of that cross. 1 is the jungle floor and 27 the lowest floor.");

    private static readonly GameField HarryScreen = new("screen", "Harry: screen", ScreenAddress, new Numbered(1, -1, Screens), 1, Screens,
        "The screen Harry is on, counted from 1 at the left.") { ReadOnly = true };

    private static readonly GameField HarryLevel = new("level", "Harry: level", 0x1C, new Numbered(3, 0, Levels), 1, Levels,
        "The level Harry is on. 1 is the jungle floor; 28 and 29 are the river at the bottom.") { ReadOnly = true };

    private static readonly GamePatch SafeScore = new("score", "The score never goes down", "Falls and the flight back to a cross cost no points.",
        new PatchSite(0x9C23, "4C369C", "4C509C"),
        new PatchSite(0x9C30, "E907", "E900"));

    private static readonly string FoundHelp =
        "Tick one and it is gone from the cavern and counts as found, without its points. The game ends once all three are found and Harry next picks something up.";

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Pitfall II: Lost Caverns", "Activision, 1984", JoystickPort: 1,
        new MemorySignature[]
        {
            new(0x9C52, "240210157013F8850D29F01865468546"), // add a treasure's points to the score
            new(0x9A0E, "A51EC9028A651D850DA8B97400A44E19"), // mark a treasure as found
            new(0x87D2, "A5782901F020A57C2908F01AA5852902"), // have Quickclaw, Rhonda and the diamond all been found?
            new(0x90CC, "A54FC54EF014B01AA94385A4C619A912"), // fly back towards the cross
        },
        new[] { Score, CrossScreen, CrossLevel, HarryScreen, HarryLevel },
        new GamePatch[]
        {
            new("harmless", "Creatures can't hurt Harry", "Frogs, bats, condors, scorpions and eels pass through him, and he is never sent back to a cross.",
                new PatchSite(0x9AB9, "85A1", "A5A1")),
            new("balloon", "Bats can't burst the balloon", "Nothing that touches Harry or his balloon ends the ride.",
                new PatchSite(0x9AA0, "A5A129", "4CC69A")),
            SafeScore,
        },
        new GameAction[]
        {
            new("Go to the cross", "Takes Harry at once to the cross shown on the Values tab, at no cost in points. Freeze a screen and a level there to go anywhere.", GoToCross),
            new("Go to Rhonda", "Takes Harry to his niece on screen 4, level 6.", (s, ct) => GoTo(s, 4, 6, "Harry is with Rhonda", keepCross: true, ct)),
            new("Go to the Raj diamond", "Takes Harry to screen 2, level 15. The diamond is a few steps to his right.", (s, ct) => GoTo(s, 2, 15, "The Raj diamond is a few steps to the right", keepCross: true, ct)),
            new("Go to Quickclaw", "Takes Harry to the lion on screen 1, level 2, which ends the game if Rhonda and the diamond have been found.", (s, ct) => GoTo(s, 1, 2, "Harry is with Quickclaw", keepCross: true, ct)),
            new("What is left to find?", "Counts the gold bars found and says where the nearest one left is, and where Rhonda, Quickclaw, the diamond and the cave rat are.", WhatIsLeft),
        },
        new[]
        {
            "The joystick goes in port 1.",
            "On the Remember release, press Space at the intro. At the instructions press RUN/STOP (Esc in VICE), or Space to read them first. Press fire at the title picture, then answer N to its one question, or Y to start with Creatures can't hurt Harry already on.",
            "Press F1 to start a game, or to start again at any time. RUN/STOP (Esc in VICE) pauses and resumes it. RESTORE (Page Up in VICE) gives up and goes back to the title screen.",
            "Fire jumps. To go down a ladder, pull back just before the hole; to go up, push forward. Hold fire and a direction to jump a gap.",
            "To catch a balloon, stand on a ledge of the tall shaft on screen 5 and jump as it passes overhead. Left and right steer it, forward speeds it up and back slows it down.",
            "Touch every red cross you pass. A creature's touch carries Harry back to the last one, and every moment of the trip costs points.",
            "The game ends when Rhonda, the Raj diamond and Quickclaw have all been found.",
        })
    {
        Flags = new GameFlags[]
        {
            new("Found already", 0x78, new GameFlag[] { new(0x01, "Quickclaw") }, FoundHelp),
            new("Found already", 0x7C, new GameFlag[] { new(0x08, "Rhonda") }, FoundHelp),
            new("Found already", 0x85, new GameFlag[] { new(0x02, "The Raj diamond") }, FoundHelp),
        },
    };

    /// <summary>The level Harry is on, 1 at the jungle floor, or null when the bytes make no sense.</summary>
    public static long? Level(ReadOnlySpan<byte> ram) => HarryLevel.Read(ram);

    private static Task<string> GoToCross(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(GameStateAddress) is null) return Task.FromResult(Gone);
        var ram = session.Snapshot();
        // A frozen value is the player's choice. The game writes its own cross over it for as long as Harry stands on one.
        if ((session.FrozenValue(CrossScreen) ?? CrossScreen.Read(ram)) is not { } screen || (session.FrozenValue(CrossLevel) ?? CrossLevel.Read(ram)) is not { } level)
            return Task.FromResult("The cross isn't set to a place in the cavern. Start a game first: press F1 on the title screen.");
        return GoTo(session, (int)screen, (int)level, "Harry is at the cross", keepCross: false, ct);
    }

    /// <summary>
    /// Moves Harry with the game's own flight back to a cross. In that state nothing can touch him and the ground
    /// doesn't matter, and the game sets him down itself. The trainer only moves the view first, so the flight is
    /// a few frames long, and borrows its own cheat for the seven points a frame the flight would cost.
    /// </summary>
    private static async Task<string> GoTo(TrainerSession session, int screen, int level, string arrived, bool keepCross, CancellationToken ct)
    {
        if (session.ReadByte(GameStateAddress) is not { } game) return Gone;
        var ram = session.Snapshot();
        if (game != Playing || ram[WonAddress] != 0) return "Start a game first: press F1 on the title screen.";
        if ((ram[PauseAddress] & 0x80) != 0) return "The game is paused. Press RUN/STOP (Esc in VICE) and try again.";
        if (!await Wait(session, r => r[RedrawAddress] == 0, 1000, ct))
            return session.ReadByte(GameStateAddress) is null ? Gone : "The game is busy changing screens. Try again.";

        ram = session.Snapshot();
        byte crossScreen = ram[CrossScreenAddress], crossLevel = ram[CrossLevelAddress];
        byte to = (byte)(screen - 1);
        bool borrowed = SafeScore.GetState(ram) == PatchState.Off;
        if (borrowed) session.SetPatch(SafeScore, true);
        try
        {
            // The cross first, so the flight has somewhere to go, then the flight itself: from then on the old screen's
            // creatures and holes can do nothing to him. While Harry stands on a real cross the game writes that cross
            // back every frame until he is flying, so the destination is written again afterwards, and the flight is
            // started again if a frame in between ended it where he stood.
            bool ok = session.Write(CrossLevelAddress, (byte)(level + 2)) && session.Write(CrossScreenAddress, to)
                && session.Write(PoseAddress, 0x42, 0x00) && session.Write(HarryStateAddress, Flying)
                && session.Write(CrossLevelAddress, (byte)(level + 2)) && session.Write(CrossScreenAddress, to);
            if (ok && session.ReadByte(HarryStateAddress) is { } state && (state & 0x7F) != Flying)
                ok = session.Write(PoseAddress, 0x42, 0x00) && session.Write(HarryStateAddress, Flying);
            ok = ok
                && session.Write(HeightAddress, 0) && session.Write(ScrollAddress, 0) && session.Write(ShakeAddress, 0)
                // The view a new game starts with, moved down: Harry on the second floor from the top of the screen.
                && session.Write(PositionAddress, 0x16, 0x7F, (byte)(level + 2), 1, (byte)level, 8)
                && session.Write(WaterRowAddress, 0xC0)
                // The game's own change of screen: draw the screen named here, then load its creatures and treasures.
                && session.Write(NextScreenAddress, to) && session.Write(EnteredFromAddress, 1) && session.Write(RedrawAddress, 1);
            if (!ok) return Gone;

            // The change of screen puts Harry at the screen's edge, a 27-frame flight from the cross. Once it is done,
            // put him where every cross is and the flight ends on its next frame. Look again until it has: a write
            // that lands before the game's own is simply made again.
            bool landed = false;
            var clock = Stopwatch.StartNew();
            while (!landed && clock.ElapsedMilliseconds < 3000)
            {
                await Task.Delay(15, ct);
                if (session.ReadByte(GameStateAddress) is null) return Gone;
                ram = session.Snapshot();
                if (ram[RedrawAddress] != 0 || ram[ScreenAddress] != to) continue;
                if ((ram[HarryStateAddress] & 0x7F) != Flying) landed = true;
                else if (ram[HarryXAddress] != CrossX) session.Write(HarryXAddress, CrossX);
            }

            if (keepCross)
            {
                // The move borrowed the cross to steer by. Put back the one Harry really touched last.
                session.Write(CrossScreenAddress, crossScreen);
                session.Write(CrossLevelAddress, crossLevel);
            }
            return landed ? $"{arrived}: screen {screen}, level {level}."
                : "The game didn't finish the move. If Harry is still in the air, unpause the game.";
        }
        finally
        {
            if (borrowed) session.SetPatch(SafeScore, false);
        }
    }

    private static async Task<bool> Wait(TrainerSession session, Func<byte[], bool> done, int milliseconds, CancellationToken ct)
    {
        var clock = Stopwatch.StartNew();
        while (true)
        {
            if (session.ReadByte(GameStateAddress) is null) return false;
            if (done(session.Snapshot())) return true;
            if (clock.ElapsedMilliseconds >= milliseconds) return false;
            await Task.Delay(15, ct);
        }
    }

    private static Task<string> WhatIsLeft(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(GameStateAddress) is null) return Task.FromResult(Gone);
        var ram = session.Snapshot();
        int here = ram[ScreenAddress] + 1;
        long there = Level(ram) ?? 1;
        int gold = 0, found = 0;
        (int Screen, int Level)? nearest = null;
        var missing = new List<string>();
        for (int level = 1; level <= Levels; level++)
            for (int screen = 1; screen <= Screens; screen++)
            {
                int cell = ram[ObjectMapAddress + (level - 1) * Screens + screen - 1];
                bool taken = (ram[FoundAddress + level - 1] & 1 << screen - 1) != 0;
                string where = $" (screen {screen}, level {level})";
                switch (cell >> 4)
                {
                    case 1 when !taken: missing.Add("Quickclaw" + where); break;
                    case 2 when !taken: missing.Add("Rhonda" + where); break;
                    case 5 when !taken: missing.Add("the Raj diamond" + where); break;
                    case 3 or 4:
                        gold++;
                        if (taken) found++;
                        else if (nearest is not { } n || Distance(screen, level) < Distance(n.Screen, n.Level)) nearest = (screen, level);
                        break;
                }
                if ((cell & 0x0F) == 4 && (ram[RatFoundAddress] & RatFoundMask) == 0) missing.Add("the cave rat" + where);
            }
        string bars = $"{found} of {gold} gold bars found" + (nearest is { } bar ? $"; the nearest one left is on screen {bar.Screen}, level {bar.Level}." : ".");
        return Task.FromResult(missing.Count == 0 ? bars + " Everything else has been found." : bars + " Still to find: " + string.Join(", ", missing) + ".");

        // A screen across is a longer walk than a level down, but this is only to choose which bar to name.
        long Distance(int screen, int level) => Math.Abs(screen - here) * 3 + Math.Abs(level - there);
    }

    /// <summary>
    /// A place counted from 1 for the player and kept by the game as one or three bytes: a screen (byte + 1), a cross's
    /// level (byte - 2), or Harry's level, which the game holds as his row on screen, the screen's top row and the
    /// fine scroll (the rows move up one once the scroll reaches 2).
    /// </summary>
    private sealed class Numbered(int length, int stored, int capacity) : ValueCodec
    {
        public override int Length => length;
        public override long Capacity => capacity;

        public override long? Decode(ReadOnlySpan<byte> bytes)
        {
            long value = length == 3 ? bytes[0] + bytes[1] + (bytes[2] >= 2 ? 1 : 0) - 2 : bytes[0] - stored;
            return value >= 1 && value <= capacity ? value : null;
        }

        protected override void EncodeCore(long value, Span<byte> bytes)
        {
            if (length == 3) (bytes[0], bytes[1], bytes[2]) = (1, (byte)value, 8);
            else bytes[0] = (byte)(value + stored);
        }
    }
}
