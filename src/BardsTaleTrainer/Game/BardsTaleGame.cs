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

    /// <summary>Members a party can have.</summary>
    public const int PartySize = 6;

    /// <summary>
    /// Offsets within a record. Hits and spell points are 16-bit, high byte first; experience and gold are twelve
    /// decimal digits, one per byte, most significant first.
    /// </summary>
    public const int Attributes = 0x10, Experience = 0x14, Gold = 0x24, HitsMaximum = 0x30, Hits = 0x32,
        SpellPointsMaximum = 0x34, SpellPoints = 0x36, Condition = 0x3E, SpellLevels = 0x40;

    /// <summary>Digits in <see cref="Experience"/> and <see cref="Gold"/>.</summary>
    public const int NumberDigits = 12;

    /// <summary>
    /// The highest an attribute can be. Five attributes are packed into four bytes, three into the first two and
    /// three into the next two (the sixth is the hit points the character was created with): the first value takes
    /// bits 7-3 of a byte, the second bits 2-0 of that byte and bits 7-6 of the next, the third bits 4-0.
    /// </summary>
    public const int AttributeMaximum = 18;

    /// <summary>What an action says when the game has gone.</summary>
    private const string Gone = "The game is no longer running.";

    private const string NoParty = "There is no one in the party yet. Add members in the Adventurers' Guild first.";

    /// <summary>Where member <paramref name="member"/> (0-5) starts.</summary>
    public static int Record(int member) => PartySlot1Base + member * SlotStride;

    private static GameField HitsField(int member) => new($"hits{member + 1}", $"Hits, member {member + 1}",
        Record(member) + Hits, ValueCodec.WordHighFirst, 0, 9_999,
        $"Member {member + 1}'s hit points now: the Cond column of the roster, where Hits is the most they can be. At 0 the member is dead.");

    private static GameField SpellPointsField(int member) => new($"sp{member + 1}", $"Spell points, member {member + 1}",
        Record(member) + SpellPoints, ValueCodec.WordHighFirst, 0, 9_999,
        $"Member {member + 1}'s spell points now, the SpPt column of the roster. Casting spends them.");

    private static GameField ExperienceField(int member) => new($"xp{member + 1}", $"Experience, member {member + 1}",
        Record(member) + Experience, ValueCodec.Digits(NumberDigits), 0, 99_999_999,
        $"Member {member + 1}'s experience points. The Review Board turns enough of them into a new level.");

    private static readonly GameField GoldField = new("gold", "Gold, member 1", Record(0) + Gold, ValueCodec.Digits(NumberDigits), 0, 99_999_999,
        "Gold carried by the first member. P on a member's sheet pools the whole party's gold onto that member.");

    private static readonly GameField PartyEast = new("east", "Squares east", 0x0028, ValueCodec.Byte, 0, 29,
        "How far east the party stands: 0 to 29 in Skara Brae, 0 to 21 in a dungeon level.");

    private static readonly GameField PartyNorth = new("north", "Squares north", 0x0029, ValueCodec.Byte, 0, 29,
        "How far north the party stands: 0 to 29 in Skara Brae, 0 to 21 in a dungeon level.");

    /// <summary>The definition the trainer runs from.</summary>
    public static GameDefinition Definition { get; } = new(
        "The Bard's Tale", "Interplay / Electronic Arts, 1985", JoystickPort: null,
        new MemorySignature[]
        {
            new(0x1040, "A9018DDF09204E10A9008DDF0960A55548A5"), // party status table renderer
            new(0x4992, "A906850BA9CB8510A980850FA000B10F"),     // party slot scanner ($CB80..$CE7F)
            new(0x6B58, "B96F96300620886B4C8864A90685D1A5"),     // spell damage dispatcher ($6B58)
        },
        Enumerable.Range(0, PartySize).Select(HitsField)
            .Concat(Enumerable.Range(0, PartySize).Select(SpellPointsField))
            .Concat(Enumerable.Range(0, PartySize).Select(ExperienceField))
            .Concat(new[] { GoldField, PartyEast, PartyNorth })
            .ToArray(),
        new GamePatch[]
        {
            new("hits", "Party invulnerability", "Monsters and traps never take hits away, and never poison, stone, paralyse or kill anyone.",
                new PatchSite(0x5616, "A032A5", "4C6356")),
            new("sppt", "Unlimited spell points", "Casting costs no spell points, in a fight or out of one, and never fails for want of them.",
                new PatchSite(0x6B2E, "9026", "EAEA"),
                new PatchSite(0x6B44, "A037", "1860"),
                new PatchSite(0x52D5, "DDB795", "C900EA"),
                new PatchSite(0x48D1, "DDB795", "C900EA")),
            new("gold", "Free shopping and services", "Garth's shop, Roscoe's, temples and taverns never check or take your gold.",
                new PatchSite(0x0E10, "38", "18"),
                new PatchSite(0x0E1E, "98", "60")),
            new("onehit", "One-hit kills", "Any physical hit or damaging spell kills the targeted monster immediately.",
                new PatchSite(0x5594, "A545", "B012")),
        },
        new GameAction[]
        {
            new("Heal and cure the party", "Cures poison, old age, stone, paralysis and death, and fills everyone's hits and spell points.", HealAndCureParty),
            new("Give everyone 9,999 hits and spell points", "Raises every member's maximum and current hits and spell points to 9,999.", MaxHitsAndSpellPoints),
            new("Give everyone 1,000,000 gold and experience", "Every member gets 1,000,000 gold and 1,000,000 experience points.", GrantRichAndExperienced),
            new("Raise every attribute to 18 and every spell level to 7", "St, IQ, Dx, Cn and Lk become 18, and all seven levels of all four kinds of magic are open, for every member.", MaximizeStatsAndSpells),
        },
        new[]
        {
            "The Bard's Tale is played from the keyboard.",
            "Boot the city disk (bt-2.d64) in drive 8. If the intro ends at READY., type LOAD\"BARD'S TALE/3532\",8 and RUN. When the game asks for the CHARACTER disk, press a key, then S on the utilities menu to start.",
            "In the Adventurers' Guild, A adds members (the disk's ready-made party is *SENSEIS, with the asterisk) and E leaves for the street.",
            "In the streets, C casts a spell (choose the caster, then type the four-letter code) and 1 to 6 show a member's sheet.",
            "The roster under the picture is redrawn only now and then, so it can show old numbers after a change made here. A member's sheet (1 to 6) always shows the current ones.",
        });

    private static Task<string> HealAndCureParty(TrainerSession session, CancellationToken ct) => Task.FromResult(ForEachMember(session, (ram, record) =>
        session.Write(record + Condition, 0)
        && session.Write(record + Hits, ram[record + HitsMaximum], ram[record + HitsMaximum + 1])
        && session.Write(record + SpellPoints, ram[record + SpellPointsMaximum], ram[record + SpellPointsMaximum + 1]),
        count => $"Healed and cured {count} member(s)."));

    private static Task<string> MaxHitsAndSpellPoints(TrainerSession session, CancellationToken ct) => Task.FromResult(ForEachMember(session, (_, record) =>
        // 9,999 is $270F, high byte first: maximum and current hits, then maximum and current spell points.
        session.Write(record + Condition, 0) && session.Write(record + HitsMaximum, 0x27, 0x0F, 0x27, 0x0F, 0x27, 0x0F, 0x27, 0x0F),
        count => $"{count} member(s) have 9,999 hits and spell points."));

    private static Task<string> GrantRichAndExperienced(TrainerSession session, CancellationToken ct)
    {
        var million = ValueCodec.Digits(NumberDigits).Encode(1_000_000);
        return Task.FromResult(ForEachMember(session, (_, record) =>
            session.Write(record + Experience, million) && session.Write(record + Gold, million),
            count => $"{count} member(s) have 1,000,000 gold and 1,000,000 experience points."));
    }

    private static Task<string> MaximizeStatsAndSpells(TrainerSession session, CancellationToken ct) => Task.FromResult(ForEachMember(session, (ram, record) =>
        session.Write(record + Attributes, PackedAttributes(ram.AsSpan(record + Attributes, 4)))
        && session.Write(record + SpellLevels, 7, 7, 7, 7),
        count => $"{count} member(s) have 18 in every attribute and every spell level open."));

    /// <summary>
    /// The four attribute bytes with St, IQ, Dx, Cn and Lk at <see cref="AttributeMaximum"/>, keeping the bits
    /// that aren't attributes: bit 5 of the second byte, and the starting hit points in the last.
    /// </summary>
    public static byte[] PackedAttributes(ReadOnlySpan<byte> now)
    {
        const int a = AttributeMaximum;
        return new[]
        {
            (byte)(a << 3 | a >> 2),
            (byte)((a & 3) << 6 | now[1] & 0x20 | a),
            (byte)(a << 3 | a >> 2),
            (byte)((a & 3) << 6 | now[3] & 0x3F),
        };
    }

    /// <summary>
    /// Runs <paramref name="change"/> on every member present, and reports how many it changed. The change returns
    /// false when the game has gone.
    /// </summary>
    private static string ForEachMember(TrainerSession session, Func<byte[], int, bool> change, Func<int, string> done)
    {
        if (session.ReadByte(PartySlot1Base) is null) return Gone;
        var ram = session.Snapshot();
        int count = 0;
        for (int member = 0; member < PartySize; member++)
        {
            int record = Record(member);
            // An empty place in the party has a zero where the name starts.
            if (ram[record] == 0) continue;
            if (!change(ram, record)) return Gone;
            count++;
        }
        return count == 0 ? NoParty : done(count);
    }
}
