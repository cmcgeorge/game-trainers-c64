using System.Globalization;
using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace SpyHunterTrainer.Game;

public static class SpyHunterGame
{
    /// <summary>0 while the demonstration plays, 1 in a Novice game and 2 in an Expert game.</summary>
    public const int GameModeAddress = 0x4D13;

    /// <summary>0 while the opening timer runs and crashes are free, $FF once it has run out.</summary>
    public const int TimerExpiredAddress = 0x4D12;

    /// <summary>The most cars the game itself puts in the reserve, and the most its panel can show.</summary>
    public const int FullReserve = 6;

    /// <summary>What the weapons van loads when it hands over oil or smoke.</summary>
    public const byte FullLoad = 0xFF;

    private const string Gone = "The game is no longer running.";
    private const string Demo = "Start a game first. This is the demonstration.";

    private static readonly GameField Score = new("score", "Score", 0x00E0, ValueCodec.BcdLowFirst(3), 0, 999_999,
        "Six digits. The panel shows the new figure when points are next added.");

    private static readonly GameField HighScore = new("high", "High score", 0x0002, ValueCodec.BcdLowFirst(3), 0, 999_999,
        "Shown on the options screen. It follows the score as soon as the score passes it.");

    private static readonly GameField Timer = new("timer", "Free-car timer", 0x4D01, ValueCodec.BcdLowFirst(2), 0, 999,
        "Counts down from 999. Until it reaches 0 a crash costs nothing. Once it has run out, use the button to start it again.")
    {
        // The game goes on counting below 0, from 9999 down, and shows the reserve cars in the timer's place.
        Format = value => value > 999 ? "run out" : value.ToString("N0", CultureInfo.CurrentCulture),
    };

    private static readonly GameField Cars = new("cars", "Cars in reserve", 0x4D15, ValueCodec.Byte, 0, FullReserve,
        "Spare cars, shown on the panel once the timer has run out. With 0 the next crash ends the game.");

    private static readonly GameField Missiles = new("missiles", "Missiles", 0x00F6, ValueCodec.Byte, 0, 255,
        "For the helicopter. The van loads three at a time.");

    private static readonly GameField Smoke = new("smoke", "Smoke screen", 0x00F7, ValueCodec.Byte, 0, 255,
        "One is used for every moment the button is held. The van loads 255.");

    private static readonly GameField Oil = new("oil", "Oil slick", 0x00F9, ValueCodec.Byte, 0, 255,
        "One is used for every moment the button is held. The van loads 255.");

    public static GameDefinition Definition { get; } = new(
        "Spy Hunter", "Bally Midway / Sega, 1984", JoystickPort: 1,
        new MemorySignature[]
        {
            new(0x8A78, "A207A980850549FF851086068A0AA884"),
            new(0x9DD1, "AD174DD016AC164D9888D002A0038C16"),
            new(0xA148, "AD01DC49FFAAA0002903F0064A9002C8"),
            new(0xA8A1, "F818B993A865E085E0AAB994A865E185"),
        },
        new[] { Score, HighScore, Timer, Cars, Missiles, Smoke, Oil },
        new GamePatch[]
        {
            new("cars", "Unlimited cars", "A crash after the timer has run out no longer takes a car from the reserve.",
                new PatchSite(0x9A3F, "CE154D", "AD154D")),
            new("nocrash", "No crashes", "Nothing wrecks your car or boat: trees, water, collisions, gunfire, bombs or tyre slashers. Drive off one side of the screen and you come back on the other.",
                new PatchSite(0x9A32, "A20086", "4CF799"),
                new PatchSite(0x9C9D, "85A0", "24A0")),
            new("timer", "Freeze the free-car timer", "The counter that starts at 999 stops, so crashes stay free for as long as it is on the panel.",
                new PatchSite(0xA336, "E901", "E900")),
            new("weapons", "Unlimited special weapons", "Oil, smoke and missiles are never used up. A crash still takes them away.",
                new PatchSite(0xA4AE, "C6F9", "A5F9"),
                new PatchSite(0xA4C3, "C6F7", "A5F7"),
                new PatchSite(0x8CFB, "C6F6", "A5F6")),
            new("civilians", "No penalty for hitting civilians", "Wrecking a civilian or the weapons van no longer stops the score for a couple of seconds.",
                new PatchSite(0x9BAD, "A93C", "A901"),
                new PatchSite(0x9C7E, "A93C", "A901")),
            new("onebutton", "Special weapons on the fire button", "The port 1 button works the oil and smoke as well as the guns, for playing without a second joystick.",
                new PatchSite(0xA174, "AD00DC", "AD01DC")),
        },
        new GameAction[]
        {
            new("Load all special weapons", "Gives you missiles, oil and smoke, 255 of each, as if all three weapons vans had called.", LoadWeapons),
            new("Restart the free-car timer", "Puts 999 back on the timer and makes crashes free again.", RestartTimer),
            new("Fill the reserve", "Puts six cars in reserve, the most the game allows.", FillReserve),
        },
        new[]
        {
            "The joystick goes in port 1. Its button fires the machine guns, and the missiles when the helicopter is in range.",
            "Oil and smoke are on the button of a second joystick in port 2. Each press changes from one to the other. With one joystick, switch on Special weapons on the fire button.",
            "This copy stops at THE UMBRIA CRACKING SERVICE PRESENTS. Press Return twice to go on.",
            "During the demonstration press the joystick button and wait for the tune to end. Then press J for joystick or K for keyboard, and N for Novice or E for Expert.",
            "Keyboard play: I and K speed up and slow down, J and L steer, A fires and Z works the special weapons, one key at a time.",
            "F7 pauses, F1 starts the game again and F3 goes back to the options. Hold the key for half a second.",
        });

    private static Task<string> LoadWeapons(TrainerSession session, CancellationToken ct) => InGame(session, () =>
        session.Set(Missiles, FullLoad) && session.Set(Smoke, FullLoad) && session.Set(Oil, FullLoad)
            ? "Missiles, oil and smoke loaded." : Gone);

    private static Task<string> RestartTimer(TrainerSession session, CancellationToken ct) => InGame(session, () =>
        session.Set(Timer, 999) && session.Write(TimerExpiredAddress, 0)
            ? "The timer is back at 999 and crashes are free again." : Gone);

    private static Task<string> FillReserve(TrainerSession session, CancellationToken ct) => InGame(session, () =>
        session.Set(Cars, FullReserve) ? $"{FullReserve} cars in reserve." : Gone);

    /// <summary>Runs a button's work only while a game is being played. The demonstration uses the same variables.</summary>
    private static Task<string> InGame(TrainerSession session, Func<string> work) =>
        Task.FromResult(session.ReadByte(GameModeAddress) switch
        {
            null => Gone,
            0 => Demo,
            _ => work(),
        });
}
