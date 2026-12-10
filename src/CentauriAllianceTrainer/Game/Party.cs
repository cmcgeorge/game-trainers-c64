namespace CentauriAllianceTrainer.Game;

/// <summary>
/// The eight members of the party. Each has a 256-byte record; the layout is explained in docs/CentauriAlliance.md.
/// </summary>
public static class Party
{
    /// <summary>The record of the first member. The others follow at <see cref="RecordSize"/>-byte steps.</summary>
    public const int FirstRecord = 0xB200;

    /// <summary>Bytes in one record.</summary>
    public const int RecordSize = 0x100;

    /// <summary>Members a party can have.</summary>
    public const int Size = 8;

    /// <summary>Offsets within a record. Two-byte values are low byte first; money and experience are one digit per byte.</summary>
    public const int Strength = 0x10, Iq = 0x11, Vitality = 0x12, Agility = 0x13,
        LifeMaximum = 0x14, Life = 0x16, PsiMaximum = 0x18, Psi = 0x1A,
        Race = 0x1C, Protection = 0x1D, Condition = 0x1E, Shield = 0x1F,
        Credits = 0x20, MegaCredits = 0x26, Experience = 0x30, Kind = 0x41;

    /// <summary>Digits in <see cref="Credits"/>, <see cref="MegaCredits"/> and <see cref="Experience"/>.</summary>
    public const int Digits = 6;

    /// <summary>Values of <see cref="Condition"/>.</summary>
    public const byte Alive = 0, Stunned = 1, Dead = 2;

    /// <summary>The six races, in the order the game numbers them.</summary>
    public static readonly IReadOnlyList<string> Races = new[] { "Human", "Valkyryn", "Praktor", "Donsai", "Manstrak", "Arcturian" };

    /// <summary>Where a member's record starts.</summary>
    public static int Record(int member) => FirstRecord + member * RecordSize;

    /// <summary>Whether a place in the party is filled. An empty record starts with a zero.</summary>
    public static bool IsPresent(ReadOnlySpan<byte> ram, int member) => ram[Record(member)] != 0;

    /// <summary>A member's name. The game keeps it in high-bit ASCII, padded with $FF.</summary>
    public static string Name(ReadOnlySpan<byte> ram, int member)
    {
        var name = new System.Text.StringBuilder();
        foreach (byte b in ram.Slice(Record(member), 16))
        {
            if (b is < 0xA0 or 0xFF) break;
            name.Append((char)(b & 0x7F));
        }
        // Names are typed in lower case; show them the way the roster window does, with a capital.
        return name.Length == 0 ? "" : char.ToUpperInvariant(name[0]) + name.ToString(1, name.Length - 1);
    }

    /// <summary>A two-byte value of a member, low byte first.</summary>
    public static int Word(ReadOnlySpan<byte> ram, int member, int offset) => ram[Record(member) + offset] | ram[Record(member) + offset + 1] << 8;
}
