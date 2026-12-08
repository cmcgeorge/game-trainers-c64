using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace KaratekaTrainer.Game;

/// <summary>Karateka (Brøderbund, 1984). Addresses are explained in docs/Karateka.md.</summary>
public static class KaratekaGame
{
    /// <summary>Non-zero while the opponent (guard, hawk or Akuma) is alive.</summary>
    public const int OpponentAliveAddress = 0x5E;

    /// <summary>Arrows a new game starts with.</summary>
    public const int StartingEnergy = 14;

    private static readonly GameField Energy = new("energy", "Your energy", 0xB6, ValueCodec.Byte, 1, 28,
        "The red arrows. While you avoid being hit they grow back, one at a time, up to your maximum.");

    private static readonly GameField Maximum = new("max", "Your maximum energy", 0xB0, ValueCodec.Byte, 1, 28,
        "14 at the start. Each new guard takes one from you and adds one to his own. Freeze it to stop that.");

    private static readonly GameField Opponent = new("foe", "Opponent's energy", 0xB7, ValueCodec.Byte, 1, 28,
        "The blue arrows. At least 1: the game only lets a blow finish an opponent who still has an arrow.");

    private static readonly GameField OpponentMaximum = new("foemax", "Opponent's maximum energy", 0xB1, ValueCodec.Byte, 1, 28,
        "What the opponent's arrows grow back to.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "Karateka", "Brøderbund, 1984", JoystickPort: 2,
        new MemorySignature[]
        {
            new(0x0BFE, "E65BA55BC5B89007201D0CA900855BE6"), // count down to the next arrow growing back
            new(0x0B65, "A901850F8510A9B98506A9128503A90B"), // draw the red arrows
            new(0x7207, "A4403013C088F00FA570C913D009A54D"), // decide what a blow on you does
        },
        new[] { Energy, Maximum, Opponent, OpponentMaximum },
        new GamePatch[]
        {
            new("energy", "Unlimited energy", "Blows and the hawk no longer cost arrows, and the hawk can't kill you.",
                new PatchSite(0x0BE4, "C6", "A5"), new PatchSite(0x7131, "A9", "60")),
            new("recover", "Opponents can't recover", "The blue arrows no longer grow back between blows.",
                new PatchSite(0x0C39, "E6", "A5")),
            new("onehit", "One-hit kills", "The first blow that lands finishes the opponent.",
                new PatchSite(0x0BF5, "C6B7", "85B7")),
            new("gate", "The palace gate can't fall on you", "Only matters inside the palace, where the gate drops on anyone who walks under it.",
                new PatchSite(0xB9B4, "C922B034A900855D", "C922B0344CECB95D")),
        },
        new GameAction[]
        {
            new("Refill your energy", "Your arrows back up to your maximum.", Refill),
            new("Full strength", "Your maximum back to at least 14, as at the start, and your arrows refilled.", FullStrength),
            new("Weaken the opponent", "Leaves the opponent one arrow, so the next blow that lands finishes him.", Weaken),
        },
        new[]
        {
            "The joystick goes in port 2.",
            "On the Remember disk, press Space to read the instructions or RUN/STOP (Esc in VICE) to start. Press fire at the Brøderbund logo and E for the fast loader, then answer the three cheat questions with N to leave them to the trainer, or Y and the trainer shows them as on.",
            "The game loads each part of the palace from the disk as you reach it, so leave the disk in the drive.",
            "Push up to stand and let go for a fighting stance. Tap fire to punch and hold it to kick; push up or down as you do for a high or low blow.",
            "From standing, push up and right to run. Keep to a fighting stance when anyone is near: if the hawk catches you standing, it kills you outright.",
            "If a doorway won't let you through, kick in it.",
            "There are no extra lives: when you die, the game starts again from the cliff.",
        });

    private const string Gone = "The game is no longer running.";

    private static Task<string> Refill(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(Maximum.Address) is not { } max) return Task.FromResult(Gone);
        if (max == 0) return Task.FromResult("No fight is going on. Try again once the arrows are on the screen.");
        return Task.FromResult(session.Set(Energy, max) ? $"You have {max} arrows." : Gone);
    }

    private static Task<string> FullStrength(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(Maximum.Address) is not { } max) return Task.FromResult(Gone);
        if (max == 0) return Task.FromResult("No fight is going on. Try again once the arrows are on the screen.");
        max = Math.Max(max, (byte)StartingEnergy);
        bool ok = session.Set(Maximum, max) && session.Set(Energy, max);
        return Task.FromResult(ok ? $"You have {max} arrows, and the game will grow them back to {max}." : Gone);
    }

    private static Task<string> Weaken(TrainerSession session, CancellationToken ct)
    {
        if (session.ReadByte(OpponentAliveAddress) is not { } alive || session.ReadByte(Opponent.Address) is not { } arrows)
            return Task.FromResult(Gone);
        if (alive == 0 || arrows == 0) return Task.FromResult("There's no one to fight right now.");
        return Task.FromResult(session.Set(Opponent, 1) ? "Your opponent has one arrow left. Land a blow to finish him." : Gone);
    }
}
