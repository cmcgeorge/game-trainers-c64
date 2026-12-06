using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace BardsTaleTrainer.Game;

/// <summary>The Bard's Tale: Tales of the Unknown (Interplay / Electronic Arts, 1985). Addresses are explained in docs/BardsTale.md.</summary>
public static class BardsTaleGame
{
    /// <summary>Start of the first party member's 128-byte record ($CB00 is the summon slot).</summary>
    public const int PartySlot1Base = 0xCB80;

    /// <summary>Length of one character record in bytes.</summary>
    public const int SlotStride = 0x80;

    private static readonly GameField Slot1Hits = new("s1_hp", "Slot 1 hits (low byte)", PartySlot1Base + 0x33, ValueCodec.Byte, 0, 255,
        "Current hit points for the character in party slot 1 (low byte; high byte is at +$32).");

    private static readonly GameField Slot1SpPt = new("s1_sp", "Slot 1 spell points", PartySlot1Base + 0x37, ValueCodec.Byte, 0, 255,
        "Current spell points for the character in party slot 1 (low byte; high byte is at +$36).");

    private static readonly GameField Slot1Gold = new("s1_gold", "Slot 1 gold", PartySlot1Base + 0x28, ValueCodec.Digits(8), 0, 99999999,
        "Gold carried by party slot 1 (lower 8 decimal digits of the 12-digit field).");

    private static readonly GameField Slot1Xp = new("s1_xp", "Slot 1 experience", PartySlot1Base + 0x18, ValueCodec.Digits(8), 0, 99999999,
        "Experience points for party slot 1 (lower 8 decimal digits of the 12-digit field).");

    private static readonly GameField Slot2Hits = new("s2_hp", "Slot 2 hits (low byte)", PartySlot1Base + SlotStride + 0x33, ValueCodec.Byte, 0, 255,
        "Current hit points for party slot 2 (low byte).");

    private static readonly GameField Slot2SpPt = new("s2_sp", "Slot 2 spell points", PartySlot1Base + SlotStride + 0x37, ValueCodec.Byte, 0, 255,
        "Current spell points for party slot 2 (low byte).");

    private static readonly GameField Slot3Hits = new("s3_hp", "Slot 3 hits (low byte)", PartySlot1Base + 2 * SlotStride + 0x33, ValueCodec.Byte, 0, 255,
        "Current hit points for party slot 3 (low byte).");

    private static readonly GameField Slot3SpPt = new("s3_sp", "Slot 3 spell points", PartySlot1Base + 2 * SlotStride + 0x37, ValueCodec.Byte, 0, 255,
        "Current spell points for party slot 3 (low byte).");

    private static readonly GameField Slot4Hits = new("s4_hp", "Slot 4 hits (low byte)", PartySlot1Base + 3 * SlotStride + 0x33, ValueCodec.Byte, 0, 255,
        "Current hit points for party slot 4 (low byte).");

    private static readonly GameField Slot4SpPt = new("s4_sp", "Slot 4 spell points", PartySlot1Base + 3 * SlotStride + 0x37, ValueCodec.Byte, 0, 255,
        "Current spell points for party slot 4 (low byte).");

    private static readonly GameField Slot5Hits = new("s5_hp", "Slot 5 hits (low byte)", PartySlot1Base + 4 * SlotStride + 0x33, ValueCodec.Byte, 0, 255,
        "Current hit points for party slot 5 (low byte).");

    private static readonly GameField Slot5SpPt = new("s5_sp", "Slot 5 spell points", PartySlot1Base + 4 * SlotStride + 0x37, ValueCodec.Byte, 0, 255,
        "Current spell points for party slot 5 (low byte).");

    private static readonly GameField Slot6Hits = new("s6_hp", "Slot 6 hits (low byte)", PartySlot1Base + 5 * SlotStride + 0x33, ValueCodec.Byte, 0, 255,
        "Current hit points for party slot 6 (low byte).");

    private static readonly GameField Slot6SpPt = new("s6_sp", "Slot 6 spell points", PartySlot1Base + 5 * SlotStride + 0x37, ValueCodec.Byte, 0, 255,
        "Current spell points for party slot 6 (low byte).");

    private static readonly GameField Slot6Xp = new("s6_xp", "Slot 6 experience", PartySlot1Base + 5 * SlotStride + 0x18, ValueCodec.Digits(8), 0, 99999999,
        "Experience points for party slot 6 (lower 8 decimal digits).");

    private static readonly GameField PartyEast = new("east", "East coordinate", 0x0028, ValueCodec.Byte, 0, 29,
        "Party East position in Skara Brae or the current dungeon level (0 to 29).");

    private static readonly GameField PartyNorth = new("north", "North coordinate", 0x0029, ValueCodec.Byte, 0, 29,
        "Party North position in Skara Brae or the current dungeon level (0 to 29).");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "The Bard's Tale", "Interplay / Electronic Arts, 1985", JoystickPort: null,
        new MemorySignature[]
        {
            new(0x1040, "A9018DDF09204E10A9008DDF0960A55548A5"), // party status table renderer
            new(0x4992, "A906850BA9CB8510A980850FA000B10F"),     // party slot scanner ($CB80..$CE7F)
            new(0x6B58, "B96F96300620886B4C8864A90685D1A5"),     // spell damage dispatcher ($6B58)
        },
        new[]
        {
            Slot1Hits, Slot1SpPt, Slot1Gold, Slot1Xp,
            Slot2Hits, Slot2SpPt, Slot3Hits, Slot3SpPt,
            Slot4Hits, Slot4SpPt, Slot5Hits, Slot5SpPt,
            Slot6Hits, Slot6SpPt, Slot6Xp, PartyEast, PartyNorth,
        },
        new GamePatch[]
        {
            new("hits", "Party invulnerability", "Monsters and traps never subtract hits or inflict poison, stone, paralysis or death.",
                new PatchSite(0x5616, "A032A5", "4C6356")),
            new("sppt", "Unlimited spell points", "Casting spells in camp or combat costs no spell points and never fails for lack of mana.",
                new PatchSite(0x6B2E, "9026", "EAEA"),
                new PatchSite(0x6B44, "A037", "1860"),
                new PatchSite(0x52D5, "DDB795", "C900EA"),
                new PatchSite(0x48D1, "DDB795", "C900EA")),
            new("gold", "Free shopping and services", "Garth's shop, Roscoe's, temples and taverns never check or deduct your gold.",
                new PatchSite(0x0E10, "38", "18"),
                new PatchSite(0x0E1E, "98", "60")),
            new("onehit", "One-hit kills", "Any physical hit or damaging spell kills the targeted monster immediately.",
                new PatchSite(0x5594, "A545", "B012")),
        },
        new GameAction[]
        {
            new("Heal and cure all party members", "Cures poison, stone, paralysis and death, and sets every active member's hits and spell points to their maximum.", HealAndCureParty),
            new("Grant 9,999 hits and spell points to all", "Raises maximum and current hits and spell points to 9,999 for every active member.", MaxHitsAndSpPtParty),
            new("Grant 1,000,000 gold and XP to all", "Gives every active party member 1,000,000 gold and 1,000,000 experience points.", GrantRichAndExperiencedParty),
            new("Maximize attributes and all spell schools", "Sets St, IQ, Dx, Cn and Lk to 18 and unlocks all 7 spell levels in all 4 schools for every active member.", MaximizeStatsAndSpells),
        },
        new[]
        {
            "The Bard's Tale is played from the keyboard.",
            "Boot with the Character/City disk (bt-2.d64) in drive 8. At the title screen press Space to enter the Adventurer's Guild in Skara Brae.",
            "Press A to add members (or load the *SENSEIS party), then E to exit into the street.",
            "Keys in town and dungeons: I = Forward, K = Turn Around, J = Turn Left, L = Turn Right, C = Cast a spell, 1..6 = Inspect character.",
            "After using a party action button, press 1 and then Space (or step once) so the game redraws the party roster on screen.",
        });

    private const string Gone = "The game is no longer running.";

    private static Task<string> HealAndCureParty(TrainerSession session, CancellationToken ct)
    {
        int count = 0;
        for (int i = 0; i < 6; i++)
        {
            int b = PartySlot1Base + i * SlotStride;
            byte? name0 = session.ReadByte(b);
            if (name0 is null) return Task.FromResult(Gone);
            if (name0 == 0) continue;

            byte? maxHpHi = session.ReadByte(b + 0x30);
            byte? maxHpLo = session.ReadByte(b + 0x31);
            byte? maxSpHi = session.ReadByte(b + 0x34);
            byte? maxSpLo = session.ReadByte(b + 0x35);
            if (maxHpHi is null || maxHpLo is null || maxSpHi is null || maxSpLo is null) return Task.FromResult(Gone);

            if (!session.Write(b + 0x3E, 0) ||
                !session.Write(b + 0x32, maxHpHi.Value, maxHpLo.Value) ||
                !session.Write(b + 0x36, maxSpHi.Value, maxSpLo.Value))
                return Task.FromResult(Gone);
            count++;
        }
        return Task.FromResult(count > 0 ? $"Healed and cured {count} party member(s)." : "No party members are loaded yet.");
    }

    private static Task<string> MaxHitsAndSpPtParty(TrainerSession session, CancellationToken ct)
    {
        int count = 0;
        for (int i = 0; i < 6; i++)
        {
            int b = PartySlot1Base + i * SlotStride;
            byte? name0 = session.ReadByte(b);
            if (name0 is null) return Task.FromResult(Gone);
            if (name0 == 0) continue;

            // 9999 = $270F (big-endian word at +$30..+$37)
            if (!session.Write(b + 0x3E, 0) ||
                !session.Write(b + 0x30, 0x27, 0x0F, 0x27, 0x0F, 0x27, 0x0F, 0x27, 0x0F))
                return Task.FromResult(Gone);
            count++;
        }
        return Task.FromResult(count > 0 ? $"Set hits and spell points to 9,999 for {count} party member(s)." : "No party members are loaded yet.");
    }

    private static Task<string> GrantRichAndExperiencedParty(TrainerSession session, CancellationToken ct)
    {
        int count = 0;
        for (int i = 0; i < 6; i++)
        {
            int b = PartySlot1Base + i * SlotStride;
            byte? name0 = session.ReadByte(b);
            if (name0 is null) return Task.FromResult(Gone);
            if (name0 == 0) continue;

            // 1,000,000 in 12-byte big-endian one-digit-per-byte format
            if (!session.Write(b + 0x14, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0) ||
                !session.Write(b + 0x24, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0))
                return Task.FromResult(Gone);
            count++;
        }
        return Task.FromResult(count > 0 ? $"Granted 1,000,000 gold and XP to {count} party member(s)." : "No party members are loaded yet.");
    }

    private static Task<string> MaximizeStatsAndSpells(TrainerSession session, CancellationToken ct)
    {
        int count = 0;
        for (int i = 0; i < 6; i++)
        {
            int b = PartySlot1Base + i * SlotStride;
            byte? name0 = session.ReadByte(b);
            if (name0 is null) return Task.FromResult(Gone);
            if (name0 == 0) continue;

            // Five 5-bit attributes (18 = %10010) packed in +$10..+$13 -> 94 A5 29 40, plus 7 levels in all 4 spell schools at +$40..+$43
            if (!session.Write(b + 0x10, 0x94, 0xA5, 0x29, 0x40) ||
                !session.Write(b + 0x40, 7, 7, 7, 7))
                return Task.FromResult(Gone);
            count++;
        }
        return Task.FromResult(count > 0 ? $"Set attributes to 18 and unlocked all spell levels for {count} party member(s)." : "No party members are loaded yet.");
    }
}
