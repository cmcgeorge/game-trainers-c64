using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace NineteenFortyTwoTrainer.Game;

/// <summary>1942 (Elite Systems, 1986). Addresses are explained in docs/1942.md.</summary>
public static class NineteenFortyTwoGame
{
    /// <summary>Planes left after the one in the air: 2 at the start of a game, $FF when the game is over.</summary>
    public const int LivesAddress = 0x006F;

    /// <summary>Rolls left, less one: 2 when the row shows RRR, $FF when there are none.</summary>
    public const int RollsAddress = 0x0070;

    /// <summary>Stages left, as in LAST 24 STAGE: 24 on the first stage, 1 on the last.</summary>
    public const int StageAddress = 0x0040;

    /// <summary>Times the 24 stages have been finished, plus one. Each time round a POW needs one more plane shot down.</summary>
    public const int LoopAddress = 0x00AA;

    /// <summary>1 while a game is being played, 0 on the title screen and while a message is up.</summary>
    public const int RunningAddress = 0x003D;

    /// <summary>1 while the player may steer. The game clears it when the plane is hit.</summary>
    public const int ControlAddress = 0x003E;

    /// <summary>1 while the plane is landing on the carrier at the end of a stage.</summary>
    public const int LandingAddress = 0x0042;

    /// <summary>1 from the moment the plane is hit until the next one is in the air.</summary>
    public const int DyingAddress = 0x006A;

    /// <summary>Frames of explosion left before the life is taken.</summary>
    public const int DyingTimerAddress = 0x006B;

    /// <summary>0 while the plane explodes, 1 while LIVES LEFT is on screen.</summary>
    public const int DyingStepAddress = 0x006C;

    /// <summary>Attack waves begun on this stage. Below 3, a lost plane starts the stage again from the carrier.</summary>
    public const int WaveAddress = 0x00C2;

    /// <summary>1 when the guns fire three bullets instead of two.</summary>
    public const int TripleAddress = 0x0097;

    /// <summary>The triple shot put aside while wingmen fly alongside. It comes back at the end of the stage.</summary>
    public const int SavedTripleAddress = 0x00BC;

    /// <summary>1 while the left wingman is there. The right one follows at the next address.</summary>
    public const int WingmanAddress = 0xCCF7;

    /// <summary>The <c>DEC $6F</c> that takes a life, which the stage skip has to allow for.</summary>
    public const int LifeCodeAddress = 0x0CDD;

    /// <summary>Twelve flags, one per enemy slot: seven small planes, three medium, one large and the giant bomber.</summary>
    public const int EnemyActiveAddress = 0xCE51;

    /// <summary>Twelve flags: 1 while that enemy is exploding.</summary>
    public const int EnemyExplodingAddress = 0xCDBE;

    /// <summary>Twelve explosion frame counters.</summary>
    public const int EnemyFrameAddress = 0xCDCA;

    /// <summary>The first byte of each enemy's 16-byte record: frames to wait before it flies in.</summary>
    public const int EnemyDelayAddress = 0xCE5D;

    /// <summary>The three screen cells of the ROLLS row, and the character drawn in them.</summary>
    public const int RollsRowAddress = 0x443E;

    public const int EnemySlots = 12;
    public const byte RollCharacter = 0x1C;
    public const int Stages = 24;

    private const string Gone = "The game is no longer running.";
    private const string NotFlying = "No plane is in the air. Press fire on the title screen to start a game, or wait for the next plane to take off.";

    private static readonly string[] Areas = { "the final area", "Leyte", "Rabaul", "Attu", "Marshall", "Midway" };

    private static readonly ValueCodec OneLess = new OneLessCodec();

    private static readonly GameField Score = new("score", "Score", 0x442B, ValueCodec.CharDigits(7), 0, 9_999_999,
        "The seven figures at the top left. Every 100,000 points bring another plane, up to six.");

    private static readonly GameField Lives = new("lives", "Lives", LivesAddress, OneLess, 1, 99,
        "Planes left, counting the one in the air. The row shows three at most and is redrawn when you lose a plane or roll.");

    private static readonly GameField Rolls = new("rolls", "Rolls", RollsAddress, OneLess, 0, 3,
        "Rolls left. The row is redrawn when you roll or lose a plane.");

    private static readonly GameField Stage = new("stage", "Stages left", StageAddress, ValueCodec.Byte, 1, Stages,
        "The number in LAST 24 STAGE: 24 is the first stage and 1 the last. A new number decides what a POW gives at once, and the map when you next lose a plane. Finish the stage instead and you go on to the one after it.");

    private static readonly GameField Triple = new("triple", "Triple shot", TripleAddress, ValueCodec.Byte, 0, 1,
        "1 fires three bullets at a time and does double damage to the bigger planes. Freeze it at 1 to keep it for good.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "1942", "Elite Systems, 1986", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x0A50, "482900A2069DB6CDCA10FA6899B6CDAD"), // add points to the score on the top row
            new(0x12D6, "2900858FA5402903D005A901859760C9"), // choose what a POW gives from the stage number
            new(0x1532, "A541F03BC640D006A9188540E6AA2073"), // end of a stage: count down, and start again after the last
        },
        new[] { Score, Lives, Rolls, Stage, Triple },
        new GamePatch[]
        {
            new("lives", "Unlimited lives", "Losing a plane never takes one away.",
                new PatchSite(LifeCodeAddress, "C66F", "A56F")),
            new("invincible", "Invincibility", "Enemy planes and bullets pass through your plane.",
                new PatchSite(0x0DC0, "A9", "60")),
            new("rolls", "Unlimited rolls", "Rolling never uses a roll up, and the ROLLS row stays lit.",
                new PatchSite(0x16FC, "C670", "A570"),
                new PatchSite(0x0AC0, "8670", "A670")),
            new("wingmen", "Wingmen can't be shot down", "The two escort planes survive every collision and bullet.",
                new PatchSite(0x0D9A, "2908", "2900"),
                new PatchSite(0x0DB3, "2910", "2900"),
                new PatchSite(0x1384, "20B113", "A900EA"),
                new PatchSite(0x13A3, "20B113", "A900EA")),
            new("keep", "Keep power-ups after losing a plane", "The triple shot and the wingmen are still there when the next plane takes off.",
                new PatchSite(0x0D2C, "859785BC", "A597A5BC"),
                new PatchSite(0x0D30, "209C0B", "EAEAEA")),
        },
        new GameAction[]
        {
            new("Refill rolls", "Gives back all three rolls and lights the ROLLS row.", RefillRolls),
            new("Triple shot", "Fits the third gun, as the POW on stages 24, 20, 16, 12, 8 and 4 does.", GiveTripleShot),
            new("Call wingmen", "Brings in the two escort planes, as the POW on stages 22, 18, 14, 10, 6 and 2 does.", CallWingmen),
            new("Smart bomb", "Blows up every enemy plane on screen, as the POW on stages 23, 19, 15, 7 and 3 does.", SmartBomb),
            new("Skip to the next stage", "Ends this stage and starts the next one from the carrier, without costing a plane.", SkipStage),
        },
        new[]
        {
            "The joystick goes in port 2. Fire shoots once for each press. Space rolls the plane, and nothing can hit it while it rolls.",
            "On the BAM International disk, press fire on the title screen to play. Pushing the joystick any way opens that release's own trainer instead: left adds lives, right lowers the stage you start on, and fire goes back to the title screen.",
            "The stages count down. LAST 24 STAGE is the first and LAST 01 STAGE the last, in six areas of four: Midway, Marshall, Attu, Rabaul, Leyte and the final area. After the last one the game starts again at 24 with your score.",
            "Shoot enough small planes of an attack wave and a POW appears. What it gives depends on the stage: the triple shot, a smart bomb, wingmen or three rolls, in that order from stage 24 down.",
            "On this disk the ROLLS row goes dark after your first roll, and the rolls come back after every third. Unlimited rolls keeps the row lit.",
        });

    /// <summary>The name the game shows for the area a stage is in.</summary>
    public static string AreaName(int stagesLeft) => Areas[Math.Clamp((stagesLeft - 1) / 4, 0, Areas.Length - 1)];

    private static Task<string> RefillRolls(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Rolls, 3) && session.Write(RollsRowAddress, RollCharacter, RollCharacter, RollCharacter)
            ? "Three rolls ready." : Gone);

    private static Task<string> GiveTripleShot(TrainerSession session, CancellationToken ct)
    {
        if (Flying(session) is { } wait) return Task.FromResult(wait);
        var ram = session.Snapshot();
        // With wingmen the fourth bullet is theirs, so the game puts the triple shot aside until they leave. Do the same.
        if (ram[WingmanAddress] != 0 || ram[WingmanAddress + 1] != 0)
            return Task.FromResult(session.Write(SavedTripleAddress, 1) ? "Wingmen are flying with you, so the triple shot is put aside. It comes back when they leave at the end of the stage." : Gone);
        return Task.FromResult(session.Set(Triple, 1) ? "Triple shot fitted." : Gone);
    }

    private static Task<string> CallWingmen(TrainerSession session, CancellationToken ct)
    {
        if (Flying(session) is { } wait) return Task.FromResult(wait);
        var ram = session.Snapshot();
        if (ram[LandingAddress] != 0) return Task.FromResult("The plane is landing. Call them on the next stage.");
        bool left = ram[WingmanAddress] != 0, right = ram[WingmanAddress + 1] != 0;
        if (left && right) return Task.FromResult("Both wingmen are already with you.");

        // What the POW does at $12E9: put the triple shot aside, set each wingman flying in from the top, widen
        // the plane's limits so the formation stays on screen, and free the sprites the wingmen need.
        bool ok = true;
        if (ram[TripleAddress] != 0) ok = session.Write(SavedTripleAddress, ram[TripleAddress]) && session.Write(TripleAddress, 0);
        if (!left)
            ok = ok && session.Write(0x00B8, 5) && session.Write(0x00B6, 0) && session.Write(0x00B0, 0) && session.Write(0x00B4, 0x1E)
                && session.Write(0x00AE, 0x3B) && session.Write(EnemyActiveAddress + 3, 0) && session.Write(EnemyActiveAddress + 8, 0)
                && session.Write(WingmanAddress, 1);
        if (!right)
            ok = ok && session.Write(0x00B9, 5) && session.Write(0x00B7, 0) && session.Write(0x00B2, 0) && session.Write(0x00B5, 0x1E)
                && session.Write(0x00AC, 0x1A) && session.Write(EnemyActiveAddress + 4, 0) && session.Write(EnemyActiveAddress + 8, 0)
                && session.Write(WingmanAddress + 1, 1);
        return Task.FromResult(!ok ? Gone : left || right ? "The missing wingman is on his way." : "Two wingmen are on their way.");
    }

    private static Task<string> SmartBomb(TrainerSession session, CancellationToken ct)
    {
        if (Flying(session) is { } wait) return Task.FromResult(wait);
        var ram = session.Snapshot();
        int hit = 0;
        // The POW at $1328 does this for every enemy that is on screen: one still waiting to fly in is left alone.
        for (int slot = 0; slot < EnemySlots; slot++)
        {
            if (ram[EnemyActiveAddress + slot] == 0 || ram[EnemyExplodingAddress + slot] != 0 || ram[EnemyDelayAddress + slot * 16] != 0) continue;
            if (!session.Write(EnemyFrameAddress + slot, 0) || !session.Write(EnemyExplodingAddress + slot, 1)) return Task.FromResult(Gone);
            hit++;
        }
        return Task.FromResult(hit == 0 ? "There is nothing on screen to blow up." : hit == 1 ? "One plane destroyed." : $"{hit} planes destroyed.");
    }

    private static Task<string> SkipStage(TrainerSession session, CancellationToken ct)
    {
        if (Flying(session) is { } wait) return Task.FromResult(wait);
        var ram = session.Snapshot();
        if (ram[LandingAddress] != 0) return Task.FromResult("The plane is landing: this stage is over already.");
        int stage = ram[StageAddress];
        if (stage is < 1 or > Stages) return Task.FromResult(NotFlying);

        // The game has no way to end a stage early, but when a plane is lost before the third wave it starts the stage
        // in $40 again from the carrier. So change the stage and let the game run that restart, paying the life back.
        bool last = stage == 1;
        int next = last ? Stages : stage - 1;
        bool ok = session.Write(StageAddress, (byte)next) && session.Write(WaveAddress, 0);
        if (last) ok = ok && session.Write(LoopAddress, (byte)Math.Min(ram[LoopAddress] + 1, 255));
        // With "Unlimited lives" on, or on a copy with that code changed some other way, nothing is taken.
        if (ram[LifeCodeAddress] == 0xC6 && ram[LivesAddress] < 0xFE) ok = ok && session.Write(LivesAddress, (byte)(ram[LivesAddress] + 1));
        ok = ok && session.Write(DyingStepAddress, 0) && session.Write(DyingTimerAddress, 1) && session.Write(ControlAddress, 0)
            && session.Write(DyingAddress, 1);
        return Task.FromResult(!ok ? Gone
            : last ? "That was the last stage. The game starts again at stage 24, in Midway."
            : $"Skipped: {next} {(next == 1 ? "stage" : "stages")} left, in {AreaName(next)}.");
    }

    /// <summary>Null when a plane is in the air, otherwise the sentence to show.</summary>
    private static string? Flying(TrainerSession session)
    {
        if (session.ReadByte(RunningAddress) is not { } running) return Gone;
        return running != 1 || session.Snapshot()[DyingAddress] != 0 ? NotFlying : null;
    }

    /// <summary>A byte that holds one less than the number the player sees, so that $FF means none.</summary>
    private sealed class OneLessCodec : ValueCodec
    {
        public override int Length => 1;

        public override long Capacity => 255;

        public override long? Decode(ReadOnlySpan<byte> bytes) => (byte)(bytes[0] + 1);

        protected override void EncodeCore(long value, Span<byte> bytes) => bytes[0] = (byte)(value - 1);
    }
}
