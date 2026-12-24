using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace KilledUntilDeadTrainer.Game;

/// <summary>Killed Until Dead (Accolade, 1986). Addresses are explained in docs/KilledUntilDead.md.</summary>
public static class KilledUntilDeadGame
{
    /// <summary>Half-hour slot, from 0 (12:00 PM) to 24 (midnight).</summary>
    public const int HalfHourAddress = 0x0EDC;

    /// <summary>Five-byte ASCII clock string ("HH:MM") drawn in the top-right corner.</summary>
    public const int ClockTextAddress = 0x3975;

    /// <summary>Seconds sub-counter within the current minute (0 or 1).</summary>
    public const int SecondCounterAddress = 0x0EDD;

    /// <summary>Deadline flag ($00 during play, $3F at midnight).</summary>
    public const int DeadlineAddress = 0x0C00;

    /// <summary>Five-byte table of phone password and cooldown states for each suspect ($00 locked, 1-10 cooldown, $FF unlocked).</summary>
    public const int PasswordStateAddress = 0x0C07;

    /// <summary>Nine-byte table of room alarm cooldowns (0 when clear, 1-10 minutes after a failed break-in).</summary>
    public const int AlarmCooldownAddress = 0x10C8;

    /// <summary>Nine-byte table recording which rooms have been broken into ($FF = searched).</summary>
    public const int RoomSearchedAddress = 0x0EED;

    /// <summary>Cooperation level of the suspect currently on the phone (0-5; truthful answers require 4 or 5).</summary>
    public const int CooperationAddress = 0x0C0D;

    /// <summary>Primary plot structure in the active case overlay ($A784-$A787): killer, victim, weapon, room.</summary>
    public const int PrimaryPlotAddress = 0xA784;

    /// <summary>Secondary plot / accomplice structure in the active case overlay ($A789-$A78C): killer, victim, weapon, room.</summary>
    public const int SecondaryPlotAddress = 0xA789;

    /// <summary>Pointer in the active case overlay ($A780-$A781) to the opening phone narrative; non-zero once a case is loaded.</summary>
    public const int CaseLoadedPointer = 0xA780;

    /// <summary>Names of the five suspects in index order (0-4).</summary>
    public static IReadOnlyList<string> Suspects { get; } = new[]
    {
        "Agatha Maypole",
        "Claudia Von Bulow",
        "Lord Peter Flimsey",
        "Sydney Meanstreet",
        "Mike Stammer",
    };

    /// <summary>Names of the five murder weapons in index order (0-4).</summary>
    public static IReadOnlyList<string> Weapons { get; } = new[]
    {
        "Knife",
        "Chainsaw",
        "Gun",
        "Poison",
        "Bomb",
    };

    /// <summary>Names of the nine mansion rooms in index order (0-8).</summary>
    public static IReadOnlyList<string> Rooms { get; } = new[]
    {
        "Agatha's Room",
        "Claudia's Room",
        "Peter's Room",
        "Sydney's Room",
        "Mike's Room",
        "Hall",
        "Foyer",
        "Library",
        "Patio",
    };

    /// <summary>What an action says when the game has gone.</summary>
    internal const string Gone = "The game is no longer running.";

    private const string StartCaseFirst = "Start a mystery first so a case file is loaded.";

    private static readonly GameField HalfHour = new("halfhour", "Time slot", HalfHourAddress, ValueCodec.Byte, 0, 23,
        "Half-hour slot from 0 (12:00 PM) to 23 (11:30 PM). Suspects move and plant clues on the half-hour, and the murder happens at 24 (midnight). Use Rewind clock to 12:00 PM to reset both the clock display and this slot.")
    {
        Format = FormatHalfHour,
    };

    private static readonly GameField Cooperation = new("cooperation", "Suspect cooperation", CooperationAddress, ValueCodec.Byte, 0, 5,
        "How cooperative the suspect currently on the phone is, from 0 to 5. Suspects only tell the truth when this is 4 or 5.")
    {
        Format = value => $"{value} / 5",
    };

    private static readonly GameField PrimaryKiller = new("killer1", "Primary killer", PrimaryPlotAddress, ValueCodec.Byte, 0, 4,
        "The culprit you must accuse to solve the case.")
    {
        ReadOnly = true,
        Format = value => NameOrNumber(Suspects, value),
    };

    private static readonly GameField PrimaryVictim = new("victim1", "Primary victim", PrimaryPlotAddress + 1, ValueCodec.Byte, 0, 4,
        "The intended victim of the primary murder plot.")
    {
        ReadOnly = true,
        Format = value => NameOrNumber(Suspects, value),
    };

    private static readonly GameField PrimaryWeapon = new("weapon1", "Primary weapon", PrimaryPlotAddress + 2, ValueCodec.Byte, 0, 4,
        "The murder weapon in the primary plot.")
    {
        ReadOnly = true,
        Format = value => NameOrNumber(Weapons, value),
    };

    private static readonly GameField PrimaryRoom = new("room1", "Primary room", PrimaryPlotAddress + 3, ValueCodec.Byte, 0, 8,
        "The room where the primary murder will take place.")
    {
        ReadOnly = true,
        Format = value => NameOrNumber(Rooms, value),
    };

    private static readonly GameField SecondaryKiller = new("killer2", "Secondary plotter", SecondaryPlotAddress, ValueCodec.Byte, 0, 4,
        "In the seven mysteries with a second plot, the one behind it; in the others, the same as the primary killer.")
    {
        ReadOnly = true,
        Format = value => NameOrNumber(Suspects, value),
    };

    private static readonly GameField SecondaryVictim = new("victim2", "Secondary victim", SecondaryPlotAddress + 1, ValueCodec.Byte, 0, 4,
        "The intended victim of the secondary plot.")
    {
        ReadOnly = true,
        Format = value => NameOrNumber(Suspects, value),
    };

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Killed Until Dead", "Accolade, 1986", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x10F0, "78A50129F80906850120171720991420"), // main resident entry and initialization
            new(0x12FC, "A9008D200C8D230CA2039D240CCA10FA"), // joystick port 2 scanner
            new(0x0960, "F3E6F6690285F7A20220A70926F6CAD0"), // overlay bit-stream decompressor
        },
        new[]
        {
            HalfHour, Cooperation,
            PrimaryKiller, PrimaryVictim, PrimaryWeapon, PrimaryRoom,
            SecondaryKiller, SecondaryVictim,
        },
        new GamePatch[]
        {
            new("clock", "Freeze the game clock", "Stops the 12:00 PM to midnight clock from advancing, and removes the time penalties from viewing rooms, phone tips and camera mistakes.",
                new PatchSite(0x39A7, "20CD39", "EAEAEA")),
            new("passwords", "Bypass phone passwords", "Every suspect answers the telephone at once without asking for a password.",
                new PatchSite(0x5888, "BD070CD028", "A9FFEAD028")),
            new("breakin", "Safe room break-ins", "You can break into any room even when its alarm is ringing or a suspect is inside, and any trap choice succeeds.",
                new PatchSite(0x55DD, "BDC810F010", "A900EAF010"),
                new PatchSite(0x55F2, "A004B9100C", "4C0F56EAEA"),
                new PatchSite(0x5655, "CDD610F018", "CD0B0DF018")),
            new("honest", "Maximum suspect cooperation", "Sets cooperation to 5/5 whenever you question a suspect, so anyone who knows a fact tells the truth instead of lying.",
                new PatchSite(0x5BCA, "AD0D0CC9049005", "A9058D0D0CD000")),
        },
        new GameAction[]
        {
            new("Rewind clock to 12:00 PM", "Resets the clock display to 12:00 PM and the half-hour slot to 0.", RewindClock),
            new("Unlock all phones and clear alarms", "Unlocks all five suspects' phone passwords and clears every room alarm and phone hang-up timer.", UnlockAll),
            new("Reveal mystery solution", "Shows the killer, victim, weapon and room for the mystery currently in memory.", RevealSolution),
        },
        new[]
        {
            "The joystick goes in port 2: move the cursor or magnifying glass and press fire to choose. Space skips the intro and advances dialogue.",
            "On The Ignorance boot menu, press Return to start the game. On the title screen press Space, choose one of the four difficulty levels, and pick a mystery from the list.",
            "Every mystery starts at 12:00 PM and ends at midnight. You must prevent the murder by accusing the right killer with the right motive, victim, weapon and room before 12:00 AM.",
            "Suspects move around the mansion and plant physical clues on the half-hour (12:30, 1:00, 1:30 and so on). If you freeze the clock, unfreeze it or advance the Time slot when you want suspects to move to their next scheduled room.",
            "When you call a suspect on the telephone, they demand a password before talking, and they lie unless their cooperation reaches 4 or 5. Turn on Bypass phone passwords and Maximum suspect cooperation to question anyone freely.",
            "Breaking into a room when a suspect is inside or failing a booby-trap prompt sets off an alarm that locks the room for 10 minutes. Safe room break-ins lets you search any room at any time.",
        });

    /// <summary>Formats a half-hour slot (0-24) as a 12-hour clock time.</summary>
    public static string FormatHalfHour(long slot)
    {
        if (slot < 0 || slot > 24) return $"Slot {slot}";
        if (slot == 24) return "12:00 AM (Midnight)";
        int hour24 = 12 + (int)(slot / 2);
        int hour12 = hour24 > 12 ? hour24 - 12 : hour24;
        int minute = (slot & 1) == 0 ? 0 : 30;
        return $"{hour12}:{minute:00} PM ({slot})";
    }

    /// <summary>Whether a mystery case file is currently loaded in memory.</summary>
    public static bool InPlay(ReadOnlySpan<byte> ram) =>
        (ram[CaseLoadedPointer] | ram[CaseLoadedPointer + 1]) != 0
        && ram[PrimaryPlotAddress] < Suspects.Count
        && ram[PrimaryPlotAddress + 1] < Suspects.Count
        && ram[PrimaryPlotAddress + 2] < Weapons.Count
        && ram[PrimaryPlotAddress + 3] < Rooms.Count;

    private static string NameOrNumber(IReadOnlyList<string> names, long index) =>
        index >= 0 && index < names.Count ? names[(int)index] : $"#{index}";

    private static string? NotInPlay(TrainerSession session) =>
        session.ReadByte(CaseLoadedPointer) is null ? Gone : InPlay(session.Snapshot()) ? null : StartCaseFirst;

    private static Task<string> RewindClock(TrainerSession session, CancellationToken ct)
    {
        if (NotInPlay(session) is { } problem) return Task.FromResult(problem);
        bool ok = session.Write(ClockTextAddress, "12:00"u8.ToArray())
            && session.Write(HalfHourAddress, 0)
            && session.Write(SecondCounterAddress, 0)
            && session.Write(DeadlineAddress, 0);
        return Task.FromResult(ok ? "The clock is back at 12:00 PM." : Gone);
    }

    private static Task<string> UnlockAll(TrainerSession session, CancellationToken ct)
    {
        if (NotInPlay(session) is { } problem) return Task.FromResult(problem);
        bool ok = session.Write(PasswordStateAddress, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF)
            && session.Write(AlarmCooldownAddress, new byte[9])
            && session.Set(Cooperation, 5);
        return Task.FromResult(ok ? "All five phones are unlocked, room alarms are cleared, and cooperation is at 5/5." : Gone);
    }

    private static Task<string> RevealSolution(TrainerSession session, CancellationToken ct)
    {
        if (NotInPlay(session) is { } problem) return Task.FromResult(problem);
        var ram = session.Snapshot();
        string k1 = NameOrNumber(Suspects, ram[PrimaryPlotAddress]);
        string v1 = NameOrNumber(Suspects, ram[PrimaryPlotAddress + 1]);
        string w1 = NameOrNumber(Weapons, ram[PrimaryPlotAddress + 2]);
        string r1 = NameOrNumber(Rooms, ram[PrimaryPlotAddress + 3]);
        string k2 = NameOrNumber(Suspects, ram[SecondaryPlotAddress]);
        string v2 = NameOrNumber(Suspects, ram[SecondaryPlotAddress + 1]);
        string w2 = NameOrNumber(Weapons, ram[SecondaryPlotAddress + 2]);
        string r2 = NameOrNumber(Rooms, ram[SecondaryPlotAddress + 3]);
        if (ram[PrimaryPlotAddress] == ram[SecondaryPlotAddress]
            && ram[PrimaryPlotAddress + 1] == ram[SecondaryPlotAddress + 1]
            && ram[PrimaryPlotAddress + 2] == ram[SecondaryPlotAddress + 2]
            && ram[PrimaryPlotAddress + 3] == ram[SecondaryPlotAddress + 3])
        {
            return Task.FromResult($"Solution: {k1} plans to murder {v1} with the {w1} in {r1}.");
        }
        return Task.FromResult($"Primary plot: {k1} -> {v1} ({w1}, {r1}). Secondary plot: {k2} -> {v2} ({w2}, {r2}).");
    }
}
