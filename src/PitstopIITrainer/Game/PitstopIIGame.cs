using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace PitstopIITrainer.Game;

public static class PitstopIIGame
{
    private const string Gone = "The game is no longer running.";

    private static readonly GameField Fuel = new("fuel", "Fuel (Driver 1)", 0x039A, ValueCodec.Byte, 0, 72,
        "Driver 1's fuel gauge on the top screen (0 empty to 72 full).");

    private static readonly GameField FoeFuel = new("foefuel", "Fuel (Driver 2)", 0x039B, ValueCodec.Byte, 0, 72,
        "Driver 2's or the computer car's fuel gauge on the bottom screen.");

    private static readonly GameField TyreFrontLeft = new("tyrefl", "Front-left tyre wear", 0x0380, ValueCodec.Byte, 0, 6,
        "0 is a fresh black tyre, 6 is worn yellow, and 7 bursts it.");

    private static readonly GameField TyreRearLeft = new("tyrerl", "Rear-left tyre wear", 0x0382, ValueCodec.Byte, 0, 6,
        "0 is a fresh black tyre, 6 is worn yellow, and 7 bursts it.");

    private static readonly GameField TyreFrontRight = new("tyrefr", "Front-right tyre wear", 0x0384, ValueCodec.Byte, 0, 6,
        "0 is a fresh black tyre, 6 is worn yellow, and 7 bursts it.");

    private static readonly GameField TyreRearRight = new("tyrerr", "Rear-right tyre wear", 0x0386, ValueCodec.Byte, 0, 6,
        "0 is a fresh black tyre, 6 is worn yellow, and 7 bursts it.");

    private static readonly GameField Lap = new("lap", "Laps completed (Driver 1)", 0x61EE, ValueCodec.Byte, 0, 9,
        "Laps finished so far by Driver 1.");

    private static readonly GameField FoeLap = new("foelap", "Laps completed (Driver 2)", 0x61EF, ValueCodec.Byte, 0, 9,
        "Laps finished so far by Driver 2.");

    private static readonly GameField TotalLaps = new("laps", "Race length (laps)", 0x0078, ValueCodec.Byte, 3, 9,
        "Total laps required to finish the race (3, 6 or 9).");

    public static GameDefinition Definition { get; } = new(
        "Pitstop II", "Epyx, 1984", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x3344, "8578AD9F03297FA8B93C5A85750A8574"),
            new(0x46F7, "850E840FA000BD9A031002A900484A4A"),
            new(0x96FC, "A502C901D003206099A602E001D007AD"),
        },
        new[] { Fuel, FoeFuel, TyreFrontLeft, TyreRearLeft, TyreFrontRight, TyreRearRight, Lap, FoeLap, TotalLaps },
        new GamePatch[]
        {
            new("fuel", "Unlimited fuel", "Driver 1's fuel tank stays at 72 and never runs dry.",
                new PatchSite(0x4757, "200304", "200004")),
            new("tyres", "Tyres never wear or burst", "Driver 1's tyres stay fresh and never blow out on kerbs or in collisions.",
                new PatchSite(0x4B0A, "200F04", "200704"),
                new PatchSite(0x3A58, "201604", "201304"),
                new PatchSite(0x3ACF, "201D04", "201A04")),
            new("tank", "No fuel tank explosion in the pits", "Overfilling the fuel tank in the pit lane will not blow it up.",
                new PatchSite(0x7BA5, "202704", "202104")),
            new("collisions", "No car collisions", "Cars pass cleanly through each other without spinning out or damaging tyres.",
                new PatchSite(0x4A6F, "A8", "60"),
                new PatchSite(0x4D97, "C6", "60")),
            new("clock", "Freeze the race clock", "Stops the lap and race timer from advancing.",
                new PatchSite(0x38A6, "DEF661", "4CBB38")),
        },
        new GameAction[]
        {
            new("Full pit service (fuel and tyres)", "Refills Driver 1's fuel to 72 and puts four fresh tyres on the car.", FullPitService),
            new("Empty opponent's fuel", "Drains Driver 2's fuel tank to zero.", EmptyFoeFuel),
            new("Advance Driver 1 to final lap", "Sets Driver 1's completed laps to one short of the finish.", AdvanceToFinalLap),
        },
        new[]
        {
            "The joystick goes in port 2 for Driver 1 (top screen), and port 1 for Driver 2 (bottom screen).",
            "On the Remember (+4) release, press Space at the intro, RUN/STOP (Esc in VICE) at the instructions and Space at the title picture. Then press N for the normal game, or T and answer four cheat questions with Y or N. Any you answer Y show up here as cheats that are on.",
            "On the setup screen, move up and down between the lines and left and right to change them, all with the joystick. Press fire on START THE RACE.",
        });

    private static Task<string> FullPitService(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(Fuel, 72)
            && session.Set(TyreFrontLeft, 0) && session.Set(TyreRearLeft, 0)
            && session.Set(TyreFrontRight, 0) && session.Set(TyreRearRight, 0)
            ? "Driver 1 refuelled to 72 with four fresh tyres." : Gone);

    private static Task<string> EmptyFoeFuel(TrainerSession session, CancellationToken ct) =>
        Task.FromResult(session.Set(FoeFuel, 0) ? "Opponent's fuel tank drained." : Gone);

    private static Task<string> AdvanceToFinalLap(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(TotalLaps.Address) is not { } total) return Task.FromResult(Gone);
        if (total is < 3 or > 9) return Task.FromResult("Start a race first.");
        int target = total - 1;
        return Task.FromResult(session.Set(Lap, target)
            ? $"Driver 1 is now on the final lap ({target} of {total} completed)." : Gone);
    }
}
