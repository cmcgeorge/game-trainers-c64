using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace PhantomsOfTheAsteroidTrainer.Game;

/// <summary>Phantoms of the Asteroid (Mastertronic, 1985). Addresses are explained in docs/PhantomsOfTheAsteroid.md.</summary>
public static class PhantomsGame
{
    private const int AmountAddress = 0x67D9, PanelOffsetAddress = 0x6917, PanelAddress = 0x06F0;
    private const int TileLowAddress = 0x6843, TileHighAddress = 0x68AD, UraniumLeftAddress = 0x8C;

    private static readonly GameField Fuel = new("fuel", "Fuel", 0x038F, ValueCodec.Byte, 0, 90, "Used by the jet pack.");
    private static readonly GameField Energy = new("energy", "Energy", 0x0390, ValueCodec.Byte, 0, 165, "Lost to creatures, debris and firing. The game ends at zero.");
    private static readonly GameField Oxygen = new("oxygen", "Oxygen", 0x0391, ValueCodec.Byte, 0, 82, "Runs down steadily. The game ends at zero.");
    private static readonly GameField Score = new("score", "Score", 0x0384, ValueCodec.Digits(7), 0, 9_999_999, "Your score.");
    private static readonly GameField Top = new("top", "Top score", 0x03B6, ValueCodec.Digits(7), 0, 9_999_999, "Redrawn after your next game.");
    private static readonly GameField Creatures = new("creatures", "Creatures shot", 0x038B, ValueCodec.Digits(4), 0, 9999, "The counter on the panel.");
    private static readonly GameField Uranium = new("uranium", "Uranium left to find", UraniumLeftAddress, ValueCodec.Byte, 0, 36,
        "Out of 36. Use the buttons on the right to change it, so that the pieces and the panel stay in step.") { ReadOnly = true };
    private static readonly GameField Escape = new("escape", "Escape timer", 0x8D, ValueCodec.Word, 1, 65535,
        "Counts down once you have all the uranium, 50 to the second. Reach the exit before it ends.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Phantoms of the Asteroid", "Mastertronic, 1985", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x59ED, "187D84039D8403C90A9011E90A9D8403"), // add to the score
            new(0x6165, "A91E8508204D61A203B5FA95AACA10F9"), // move to a stored position
            new(0x69C7, "AD9103C952F011EE9103DED967D009A9"), // refill oxygen
            new(0x7CBC, "AD490329FC8D4E03A203B5AA9D9203CA"), // save the game
        },
        new[] { Fuel, Energy, Oxygen, Score, Top, Creatures, Uranium, Escape },
        new GamePatch[]
        {
            new("fuel", "Unlimited fuel", "The jet pack never runs dry.", new PatchSite(0x798F, "CE8F03", "AD8F03")),
            new("oxygen", "Unlimited oxygen", "Take as long as you like.", new PatchSite(0x7A10, "CE9103", "AD9103")),
            new("energy", "Unlimited energy", "Creatures, falling debris and firing cost nothing.",
                new PatchSite(0x5BFA, "CE9003", "AD9003"), new PatchSite(0x613E, "F573", "EAEA"), new PatchSite(0x6BCF, "EDAC03", "AD9003")),
            new("beams", "Energy beams can't kill you", "Touching a beam normally ends the game at once, however much energy you have.",
                new PatchSite(0x771F, "4CB07B", "4C2277")),
        },
        new GameAction[]
        {
            new("Refill everything", "Full fuel, energy and oxygen.", (s, _) => Task.FromResult(
                s.Set(Fuel, 90) && s.Set(Energy, 165) && s.Set(Oxygen, 82) ? "Fuel, energy and oxygen are full." : Gone)),
            new("Go to the next uranium", "Teleports to the nearest piece you haven't collected. You pick it up by standing on it.", NextUranium),
            new("Collect all the uranium", "Takes every remaining piece at once, without points, and starts the escape timer.", CollectAll),
            new("Go to the exit", "Teleports onto the exit pad. With all the uranium collected, this wins the game.", GoToExit),
        },
        new[]
        {
            "The joystick goes in port 2. Up is thrust and fire shoots.",
            "This disk's title menu has its own cheats, all switched on at first. The trainer shows them as on, and can turn them off.",
            "Find all 36 pieces of uranium, then reach the exit before the timer runs out. The grid at the bottom right shows which you have.",
            "Stand still on a fuel, energy or oxygen supply to refill. Supplies run out.",
            "The vertical coloured beams kill you outright, so turn on their protection before teleporting around.",
            "Click an empty part of the cave on the Map tab to teleport there.",
        });

    private const string Gone = "The game is no longer running.";

    private static async Task<string> NextUranium(TrainerSession session, CancellationToken ct)
    {
        session.ReadByte(0); // refresh the snapshot
        if (!session.IsAttached) return Gone;
        var ram = session.Snapshot();
        if (AsteroidMap.ReadPlayer(ram) is not { } player) return "Start a game first.";
        var next = AsteroidMap.ReadItems(ram)
            .Where(i => i.Kind == AsteroidItemKind.Uranium && i.Remaining > 0)
            .OrderBy(i => Math.Abs(i.X - player.X) + Math.Abs(i.Y - player.Y)).FirstOrDefault();
        if (next is null) return "You have all the uranium. Go to the exit!";
        return await Teleporter.GoToItem(session, next.Index, ct) ?? $"Sent you to uranium piece {next.Index + 1} of 36.";
    }

    private static Task<string> CollectAll(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(UraniumLeftAddress) is not { } left) return Task.FromResult(Gone);
        if (left is 0 or > AsteroidMap.UraniumCount)
            return Task.FromResult(left == 0 ? "There is none left to collect, or no game has been started." : "Start a game first.");
        var ram = session.Snapshot();
        int taken = 0;
        for (int i = 0; i < AsteroidMap.UraniumCount; i++)
        {
            if (ram[AmountAddress + i] == 0) continue;
            // What the game does at $63D9 when you pick a piece up: empty its record, erase its tile, fill in the panel.
            int tile = ram[TileLowAddress + i] | ram[TileHighAddress + i] << 8;
            if (!session.Write(AmountAddress + i, 0) || !session.Write(tile, 0)
                || !session.Write(PanelAddress + ram[PanelOffsetAddress + i], 0x97)) return Task.FromResult(Gone);
            taken++;
        }
        return Task.FromResult(session.Write(UraniumLeftAddress, 0)
            ? $"Collected {taken} pieces. The escape timer is running, so go to the exit." : Gone);
    }

    private static async Task<string> GoToExit(TrainerSession session, CancellationToken ct)
    {
        byte? left = session.ReadByte(UraniumLeftAddress);
        return await Teleporter.GoToExit(session, ct)
            ?? (left == 0 ? "You're on the exit pad. Well done!" : $"You're on the exit pad, but it won't work until you find the other {left} pieces of uranium.");
    }
}
