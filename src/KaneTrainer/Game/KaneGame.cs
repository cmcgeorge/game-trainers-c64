using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace KaneTrainer.Game;

/// <summary>Kane (Mastertronic, 1986). Addresses are explained in docs/Kane.md.</summary>
public static class KaneGame
{
    /// <summary>Which part of the game is running: 0 gunfight, 1 bird hunt and ride, 2 train chase, 3 ending, 4 game over.</summary>
    public const int SceneAddress = 0x907B;

    /// <summary>Values of <see cref="SceneAddress"/>.</summary>
    public const int GunfightScene = 0, PlainsScene = 1;

    /// <summary>Bad guys shot in the gunfight (packed decimal). Twelve wins it.</summary>
    public const int KilledAddress = 0x9137;

    /// <summary>Bad guys still to shoot (packed decimal), as the panel shows them.</summary>
    public const int LeftAddress = 0x41;

    /// <summary>Distance ridden: hundredths, then miles (packed decimal). The ride ends at 4.00.</summary>
    public const int RiddenAddress = 0x0EC0;

    /// <summary>Where the bird hunt's panel says "Bir" and the gunfight's says "Bad".</summary>
    public const int PanelLabelAddress = 0x0748;

    /// <summary>"Time" at the start of the ride's panel.</summary>
    public const int RideLabelAddress = 0x06B3;

    /// <summary>Screen codes of those labels.</summary>
    public static readonly byte[] BirdLabel = { 0x42, 0x09, 0x12 }, GunfightLabel = { 0x42, 0x01, 0x04 }, RideLabel = { 0x54, 0x09, 0x0D, 0x05 };

    private static readonly GameField Score = new("score", "Score", 0x8FA8, ValueCodec.BcdLowFirst(4), 0, 99_999_999,
        "The panel catches up the next time you earn points.");

    private static readonly GameField Lives = new("lives", "Lives", 0x8FAC, ValueCodec.Byte, 0, 9,
        "The badges. Each round starts with none: the bird hunt gives one for every three birds you shoot (four in the second round, five in the third).");

    private static readonly GameField Ammo = new("ammo", "Arrows / bullets", 0x8FB0, ValueCodec.BcdHighFirst(1), 0, 10,
        "Arrows in the bird hunt, bullets in the gunfight. The hunt ends when the arrows run out.");

    private static readonly GameField Birds = new("birds", "Birds shot", 0x8FB2, ValueCodec.BcdHighFirst(1), 0, 30,
        "In the bird hunt. Each bird you shoot sets your lives to this number divided by three (four, five).");

    private static readonly GameField Clock = new("clock", "Ride clock (mss)", 0x47, ValueCodec.BcdLowFirst(2), 0, 959,
        "Minutes and seconds left to finish the ride, for example 140 for 1.40. Run out and you lose a life.")
    { Adjust = value => value / 100 * 100 + Math.Min(value % 100, 59) };

    private static readonly GameField Round = new("round", "Round (0-2)", 0x8FA2, ValueCodec.Byte, 0, 2,
        "0 is the first. Later rounds ask for more birds per life. Finish the train chase in round 2 to see the ending.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Kane", "Mastertronic, 1986", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x1E65, "18F86DA48F8DA48FADA58F69008DA58F"), // add points to the score
            new(0x1E87, "48290F8510684A4A4A4AAAF00AA51018"), // draw a row of markers on the panel
            new(0x0C5B, "AD7B909A0AAABD7C901869018526"),     // start the current scene
            new(0x8C2F, "ADAC8FD00B20041FA9048D7B904C"),     // game over when the last life is lost
        },
        new[] { Score, Lives, Ammo, Birds, Clock, Round },
        new GamePatch[]
        {
            new("lives", "Unlimited lives", "Gunshots, falls from the horse and running out of time no longer cost a badge.",
                new PatchSite(0x8BF8, "CEAC8F", "ADAC8F"), new PatchSite(0x2382, "CEAC8F", "ADAC8F"),
                new PatchSite(0x23E6, "CEAC8F", "ADAC8F"), new PatchSite(0x22EE, "CEAC8F", "ADAC8F")),
            new("ammo", "Unlimited arrows and bullets", "The bird hunt then goes on until 39 birds get home.",
                new PatchSite(0x19EE, "E901", "E900"), new PatchSite(0x36AB, "E901", "E900")),
            new("clock", "Stop the ride clock", "Take as long as you like to reach the end of the ride.",
                new PatchSite(0x28C0, "E901", "E900")),
        },
        new GameAction[]
        {
            new("Nine lives", "Sets your badges to nine.", NineLives),
            new("Refill arrows / bullets", "Ten arrows in the bird hunt, or ten bullets in the gunfight.", (s, _) => Task.FromResult(
                s.Set(Ammo, 10) ? "You have ten. The panel shows them after your next shot." : Gone)),
            new("One bad guy left", "In the gunfight: the next bad guy you shoot is the last.", LastBadGuy),
            new("Finish the ride", "In the ride: the end is a few strides away.", FinishRide),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "Load this copy without warp mode. With warp on it can stop at the READY screen with a black border; reset VICE and load it again at normal speed.",
            "On the title screen press fire to start, F1 to practise or F7 for the scores.",
            "A round is a bird hunt, a ride, a gunfight in town and a chase beside a train. There are three rounds, then the ending.",
            "Bird hunt: shoot birds to earn badges, which are your lives. You get an arrow back for every bird you hit, and you need at least one badge when the arrows run out.",
            "The ride: push right to gallop and reach the end before the clock runs out.",
            "Gunfight: move the sight and fire at the bad guys before they shoot you. Twelve of them wins it.",
            "The badges are redrawn only when one is won or lost, so a number set here shows up then.",
        });

    private const string Gone = "The game is no longer running.";

    private static Task<string> NineLives(TrainerSession session, CancellationToken ct)
    {
        if (!session.Set(Lives, 9)) return Task.FromResult(Gone);
        return Task.FromResult(session.ReadByte(SceneAddress) == PlainsScene && Shows(session, PanelLabelAddress, BirdLabel)
            ? "You have nine lives, but in the bird hunt the next bird you shoot resets them. Freeze Lives to keep nine."
            : "You have nine lives. The badges show them the next time one is won or lost.");
    }

    private static Task<string> LastBadGuy(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(SceneAddress) is not { } scene) return Task.FromResult(Gone);
        if (scene != GunfightScene || !Shows(session, PanelLabelAddress, GunfightLabel))
            return Task.FromResult("This only works during the gunfight in town.");
        bool ok = session.Write(KilledAddress, 0x11) && session.Write(LeftAddress, 0x01);
        return Task.FromResult(ok ? "Only one bad guy is left. Shoot him to win the gunfight." : Gone);
    }

    private static Task<string> FinishRide(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(SceneAddress) is not { } scene) return Task.FromResult(Gone);
        if (scene != PlainsScene || !Shows(session, RideLabelAddress, RideLabel))
            return Task.FromResult("This only works during the ride, after the bird hunt.");
        return Task.FromResult(session.Write(RiddenAddress, 0x99, 0x03)
            ? "You have ridden 3.99 miles. Keep pushing right to reach the end." : Gone);
    }

    private static bool Shows(TrainerSession session, int address, byte[] text)
    {
        for (int i = 0; i < text.Length; i++)
            if (session.ReadByte(address + i) != text[i]) return false;
        return true;
    }
}
