using System.Diagnostics;
using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace RaidOverMoscowTrainer.Game;

/// <summary>Raid Over Moscow (Access Software, 1984). Addresses are explained in docs/RaidOverMoscow.md.</summary>
public static class RaidOverMoscowGame
{
    /// <summary>The game's leftover developer keys: the map screen reads the keyboard here.</summary>
    public const int ShortcutAddress = 0x9EBF;

    /// <summary>An unused byte the trainer uses to learn that a shortcut was taken.</summary>
    public const int MarkerAddress = 0x02C0;

    /// <summary>LDA $DC01 / EOR #$FF, the start of the shortcut check.</summary>
    public static readonly byte[] ShortcutCode = { 0xAD, 0x01, 0xDC, 0x49, 0xFF };

    private static readonly GameField Score = new("score", "Score", 0xAA96, ValueCodec.BcdLowFirst(2), 0, 999_900,
        "Kept in hundreds, so it is rounded down to a multiple of 100.") { Scale = 100 };

    private static readonly GameField Aircraft = new("aircraft", "Aircraft / men", 0xA9E2, ValueCodec.Byte, 0, 9,
        "Everything you have left. The same number is your men in the two Moscow stages.");

    private static readonly GameField Squadron = new("squadron", "Aircraft launched", 0xA9E1, ValueCodec.Byte, 0, 9,
        "Planes out of the hangar and in the attack, shown in white. Keep it no higher than your aircraft.");

    private static readonly GameField Discs = new("discs", "Discs", 0xAA7A, ValueCodec.Byte, 0, 10,
        "Ammunition in the reactor room.");

    private static readonly GameField TimeLimit = new("time", "Time limit (mmss)", 0xA9DD, ValueCodec.BcdHighFirst(2), 0, 959,
        "Minutes and seconds allowed for this launch, for example 957 for 9:57. The countdown is this minus the time already used.")
    { Adjust = value => value / 100 * 100 + Math.Min(value % 100, 59) };

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Raid Over Moscow", "Access Software, 1984", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x17F3, "F8ACD5A9486848186D96AA8D96AAA900"), // add to the score
            new(0x2111, "A0070A48A9009002A9019940AB688810"), // unpack a byte of sprite flags
            new(0x1846, "48290F1869F4A8684A4A4A4A1869F4AA"), // print a packed-decimal byte
            new(0x1FB9, "ADD5A90A0A0A8DD7A90A186DD7A98DD7"), // choose the time limit
        },
        new[] { Score, Aircraft, Squadron, Discs, TimeLimit },
        new GamePatch[]
        {
            new("aircraft", "Unlimited aircraft and men", "Losing a plane or a soldier no longer uses one up.",
                new PatchSite(0x14CA, "CEE2A9", "ADE2A9"), new PatchSite(0x2C3C, "CEE2A9", "ADE2A9"),
                new PatchSite(0x704D, "CEE2A9", "ADE2A9"), new PatchSite(0x9425, "CEE2A9", "ADE2A9")),
            new("squadron", "Squadron never shrinks", "Being shot down doesn't send you back to the hangar for more planes.",
                new PatchSite(0x9C53, "CEE1A9", "ADE1A9")),
            new("discs", "Unlimited discs", "Throw as many as you like at the robot.",
                new PatchSite(0x7663, "CE7AAA", "AD7AAA"), new PatchSite(0x79D5, "CE7AAA", "AD7AAA")),
            new("time", "Stop the countdown", "The missiles never land. The clock jumps back to the full time limit and stays there.",
                new PatchSite(0x2248, "ED09DC", "EAE900"), new PatchSite(0x2250, "ED0ADC", "EAE900"), new PatchSite(0x7CA8, "ED08DC", "EAE900")),
            new("hangar", "No crashes in the hangar", "Planes pass through the walls. If you fly off one side you come back on the other.",
                new PatchSite(0x2AC2, "4C269B", "60EAEA")),
        },
        new GameAction[]
        {
            Jump("Missile silo", 0xC0, "Attack the launch site."),
            Jump("Defence centre", 0x82, "The battle outside the Kremlin."),
            Jump("Reactor room", 0x81, "The disc duel with the robot."),
            Jump("Victory scene", 0x88, "The final explosion."),
        },
        new[]
        {
            "The joystick goes in port 2. With a joystick in port 1, its fire button acts as the Space bar.",
            "On the Remember (REM) disk, press Space to leave the intro. When it offers \"/\", press that and wait a few seconds, then answer its four cheat questions with N or Y.",
            "On the title screen, F1, F3 and F5 choose the difficulty.",
            "Space switches between the map and the hangar.",
            "In the hangar: fire lifts, up is thrust, left and right turn. Press F7 to open the door once you are off the ground, then fly out through it low and level.",
            "On the map, steer your squadron to the flashing launch site.",
            "The jump buttons only work on the map screen. They use shortcuts the programmers left in: RUN/STOP with Q, 1, 2 or the left-arrow key does the same (in VICE, RUN/STOP is Esc and the left-arrow key is End).",
            "The game returns to its title screen if you don't touch the controls for a minute. That isn't a crash.",
        });

    private static GameAction Jump(string name, byte code, string help) => new("Jump to: " + name, help, async (session, ct) =>
    {
        if (session.ReadByte(MarkerAddress) is null) return "The game is no longer running.";
        for (int i = 0; i < ShortcutCode.Length; i++)
            if (session.ReadByte(ShortcutAddress + i) != ShortcutCode[i])
                return "This copy's stage shortcuts have been changed, so the trainer left them alone.";

        // LDA #code / STA marker: the game's own comparisons follow and see the key combination held down.
        var patched = new byte[] { 0xA9, code, 0x8D, MarkerAddress & 0xFF, MarkerAddress >> 8 };
        bool taken = false;
        try
        {
            if (!session.Write(MarkerAddress, 0) || !session.Write(ShortcutAddress, patched)) return "The game is no longer running.";
            var clock = Stopwatch.StartNew();
            while (!taken && clock.ElapsedMilliseconds < 1000)
            {
                await Task.Delay(20, ct);
                taken = session.ReadByte(MarkerAddress) == code;
            }
        }
        finally
        {
            session.Write(ShortcutAddress, ShortcutCode);
            session.Write(MarkerAddress, 0);
        }
        return taken ? $"Going to the {name.ToLowerInvariant()}."
            : "Nothing happened. Jumps only work on the map screen, so press Space to leave the hangar, or start a game first.";
    });
}
