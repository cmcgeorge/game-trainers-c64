using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace GhostbustersTrainer.Game;

/// <summary>Ghostbusters (Activision, 1984). Addresses are explained in docs/Ghostbusters.md.</summary>
public static class GhostbustersGame
{
    /// <summary>Zero-page byte that numbers the screen or scene being run.</summary>
    public const int SceneAddress = 0x3A;

    /// <summary>Scenes from the city map up to, but not including, the finale.</summary>
    public const int FirstCityScene = 0x12, FinaleScene = 0x29;

    /// <summary>PK energy that brings the finale on within a few seconds.</summary>
    public const int FinaleEnergy = 9990;

    private static readonly GameField Money = new("money", "Money ($)", 0x57, ValueCodec.BcdHighFirst(3), 0, 999_999,
        "Your bank balance. The finale only starts if it is at least your starting balance.");

    private static readonly GameField StartingMoney = new("start", "Starting balance ($)", 0x51, ValueCodec.BcdHighFirst(3), 0, 999_999,
        "What you began with. You need at least this much when the city's PK energy peaks.") { ReadOnly = true };

    private static readonly GameField Energy = new("pk", "City's PK energy", 0x5A, ValueCodec.BcdLowFirst(2), 0, 9999,
        "At 9999 the Gatekeeper and Keymaster meet at Zuul and the finale begins. Freeze it low for an endless game.");

    private static readonly GameField Men = new("men", "Men left", 0x3D, ValueCodec.Byte, 0, 3,
        "You need two to bust a ghost.");

    private static readonly GameField Backpack = new("backpack", "Backpack power (%)", 0x3E, ValueCodec.BcdHighFirst(1), 0, 99,
        "Drains while the streams are on.");

    private static readonly GameField EmptyTraps = new("empty", "Empty traps", 0x6B, ValueCodec.Byte, 0, 9,
        "Traps ready to use.");

    private static readonly GameField OwnedTraps = new("owned", "Traps owned", 0x6A, ValueCodec.Byte, 0, 9,
        "How many are emptied for you at headquarters.");

    private static readonly GameField Bait = new("bait", "Ghost bait", 0x69, ValueCodec.Byte, 0, 99,
        "Press B during a marshmallow alert to use one.");

    private static readonly GameFlags Equipment = new("Equipment in the car", 0x6D, new GameFlag[]
    {
        new(0x01, "PK energy detector"), new(0x02, "Image intensifier"), new(0x04, "Marshmallow sensor"),
        new(0x08, "Ghost bait"), new(0x20, "Ghost vacuum"), new(0x40, "Laser confinement system"),
    }, "Items added here take up no cargo space.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Ghostbusters", "Activision, 1984", JoystickPort: 1,
        new MemorySignature[]
        {
            new(0x9636, "F838A559E5238559A558E5248558A557"), // subtract from the bank balance
            new(0x9D24, "A5578523A5588524A5598525A9308D14"), // format the balance for display
            new(0x88B6, "A900856CA56A856BA903853DA999853E"), // refill at headquarters
            new(0x99B7, "8523290F1869308524A5234A4A4A4A18"), // print a packed-decimal byte
        },
        new[] { Money, StartingMoney, Energy, Men, Backpack, EmptyTraps, OwnedTraps, Bait },
        new GamePatch[]
        {
            new("catch", "Never miss a ghost", "Firing the trap always catches the ghost, wherever it is.",
                new PatchSite(0x86F2, "900A", "EAEA")),
            new("men", "Men can't be slimed", "A missed ghost no longer puts a man out of action.",
                new PatchSite(0x871C, "C63D", "EAEA")),
            new("streams", "Safe to cross the streams", "Crossing them no longer costs two men and all your power.",
                new PatchSite(0x8615, "C523B045", "38EAB045")),
            new("power", "Backpacks never drain", "Keep the streams on as long as you like.",
                new PatchSite(0x868E, "E901", "E900")),
            new("traps", "Traps are never used up", "No need to go back to headquarters to empty them.",
                new PatchSite(0x87D9, "C66B", "EAEA")),
            new("energy", "PK energy never rises", "Stops both the steady rise and the jumps when ghosts reach Zuul. The finale won't come until you turn this off.",
                new PatchSite(0x7403, "6901", "6900"), new PatchSite(0x98A0, "655B", "A55B")),
            new("marshmallow", "Marshmallow Man can't squash you", "Walk straight past him into Zuul's temple in the finale.",
                new PatchSite(0x8A9F, "292F", "2900")),
        },
        new GameAction[]
        {
            new("Restock the team", "Three men, full backpacks, five empty traps and five bait.", Restock),
            new("Make me rich", "Sets your balance to $999,999.", (s, _) => Task.FromResult(
                s.Set(Money, 999_999) ? "Your balance is now $999,999." : Gone)),
            new("Start the finale", "Raises PK energy to 9990, and your money if you don't have enough to face Zuul.", StartFinale),
        },
        new[]
        {
            "The joystick goes in port 1.",
            "On the title screen press F1 to start. Type a name, press Return, then answer N to the account question.",
            "In the shop, press fire to lift an item, push right to the car, then press fire again to drop it. You must buy at least one trap before you can leave.",
            "On the map, drive next to a flashing red building and press fire.",
            "Press Space on the map for backpack power, empty traps and men left.",
            "At a building: fire drops the trap, fire again places each man, then fire springs the trap.",
            "To win, be at or above your starting balance when PK energy reaches 9999, then get two men past the Marshmallow Man and through the temple door.",
        })
    { Flags = new[] { Equipment } };

    private const string Gone = "The game is no longer running.";

    private static Task<string> Restock(TrainerSession session, CancellationToken ct)
    {
        bool ok = session.Set(Men, 3) && session.Set(Backpack, 99) && session.Set(OwnedTraps, 5)
            && session.Set(EmptyTraps, 5) && session.Set(Bait, 5) && session.SetFlag(Equipment, Equipment.Items[3], true);
        return Task.FromResult(ok ? "The team is back to full strength." : Gone);
    }

    private static Task<string> StartFinale(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(SceneAddress) is not { } scene) return Task.FromResult(Gone);
        if (scene < FirstCityScene) return Task.FromResult("Buy your car and equipment and drive out onto the city map first.");
        if (scene >= FinaleScene) return Task.FromResult("The finale has already started.");
        if (session.GetPatch("energy") is PatchState.On or PatchState.Partial)
            return Task.FromResult("Turn off \"PK energy never rises\" first, or the finale can't begin.");
        if (session.FrozenValue(Energy) is not null)
            return Task.FromResult("Unfreeze the city's PK energy first, or the finale can't begin.");

        bool raised = session.Read(Money) < session.Read(StartingMoney);
        if (raised && !session.Set(Money, session.Read(StartingMoney) ?? 0)) return Task.FromResult(Gone);
        if (!session.Set(Energy, FinaleEnergy)) return Task.FromResult(Gone);
        return Task.FromResult(raised
            ? "PK energy is at 9990 and your money was raised to your starting balance. Stay on the map; Zuul opens in a few seconds."
            : "PK energy is at 9990. Stay on the map; Zuul opens in a few seconds.");
    }
}
