using System.Globalization;

namespace JetSetWillyTrainer.Game;

/// <summary>What one cell of a room's map holds.</summary>
public enum Cell
{
    /// <summary>Open space.</summary>
    Air,
    /// <summary>A floor Willy can stand on and jump up through.</summary>
    Floor,
    /// <summary>Solid wall.</summary>
    Wall,
    /// <summary>Deadly scenery.</summary>
    Hazard,
}

/// <summary>A cell of a room: column 0-31 from the left, row 0-15 from the top.</summary>
public readonly record struct RoomPoint(int X, int Y);

/// <summary>One of the items Willy collects.</summary>
public sealed record MansionItem(int Index, int Room, int X, int Y, bool Collected);

/// <summary>Where a teleport puts Willy, and whether nothing that moves can reach him there.</summary>
public readonly record struct Landing(RoomPoint Spot, bool Safe);

/// <summary>
/// A guardian: where it starts when Willy enters the room, and the columns (for one that moves across) or rows (for
/// one that moves up and down) between which it turns round.
/// </summary>
public sealed record Guardian(bool Across, RoomPoint Start, int From, int To)
{
    /// <summary>
    /// How many cells the guardian must travel from its start before it can touch Willy standing at
    /// <paramref name="willy"/>, or null if it never can. A guardian is taken to be three cells square, with a cell to
    /// spare all round, since sprites are up to 24 by 21 pixels and Willy may stand part way into a cell.
    /// </summary>
    public int? Reach(RoomPoint willy) => Across
        ? Overlaps(willy.Y, Start.Y - 1, Start.Y + 2) && Overlaps(willy.X, From - 1, To + 2) ? Gap(willy.X, Start.X - 1, Start.X + 2) : null
        : Overlaps(willy.X, Start.X - 1, Start.X + 2) && Overlaps(willy.Y, From - 1, To + 2) ? Gap(willy.Y, Start.Y - 1, Start.Y + 2) : null;

    /// <summary>Whether Willy's two cells from <paramref name="first"/> meet the cells <paramref name="low"/> to <paramref name="high"/>.</summary>
    internal static bool Overlaps(int first, int low, int high) => first + 1 >= low && first <= high;

    private static int Gap(int first, int low, int high) => Math.Max(0, Math.Max(low - (first + 1), first - high));
}

/// <summary>
/// The rooms and items, read from the game's own data. Each room is a 256-byte record that stays in RAM for the
/// whole game; the game copies the current one to $0840 when Willy enters it. Explained in docs/JetSetWilly.md.
/// </summary>
public static class Mansion
{
    /// <summary>Rooms, numbered 0-59.</summary>
    public const int RoomCount = 60;

    /// <summary>A room's size in cells.</summary>
    public const int Width = 32, Height = 16;

    /// <summary>Items in the item table.</summary>
    public const int ItemCount = 80;

    /// <summary>Willy's column, and his height in pixels from the top of the room (eight to a cell).</summary>
    public const int ColumnAddress = 0x4F, HeightAddress = 0x1C;

    /// <summary>Pointer to the item table: four bytes each, room, column, row, and non-zero once collected.</summary>
    public const int ItemTablePointer = 0xCFFC;

    /// <summary>
    /// The guardians: eight bytes each, of which the first holds bit 7 set for one that moves across, then its column
    /// and row, and the fifth and eighth the limits of its movement. A room's record says which entries are its own.
    /// </summary>
    public const int GuardianTable = 0x2443;

    /// <summary>The arrows: four bytes each, a room, a countdown, a starting column and the row it flies along.</summary>
    public const int ArrowTable = 0x2403, ArrowCount = 15;

    /// <summary>Halfway Up the East Wall, whose stairs the game redraws as a conveyor that carries Willy ($30E1).</summary>
    public const int MovingStairsRoom = 32;

    /// <summary>Where Maria stands in the Master Bedroom until she goes to bed. She isn't in the guardian table.</summary>
    public static readonly RoomPoint Maria = new(14, 11);

    private const int MapOffset = 0x20, ConveyorOffset = 0xD0, StairsOffset = 0xD3, GuardiansOffset = 0xE0;

    /// <summary>Where a room's record starts: one page each, from $B000 for rooms 0-29 and from $E000 for the rest.</summary>
    public static int RecordAddress(int room) => (room + (room < 30 ? 0xB0 : 0xC2)) << 8;

    /// <summary>A room's name, in title case rather than the capitals the game prints under the room.</summary>
    public static string RoomName(ReadOnlySpan<byte> ram, int room)
    {
        var text = new char[32];
        var name = ram.Slice(RecordAddress(room), text.Length);
        for (int i = 0; i < text.Length; i++)
        {
            int c = name[i] & 0x7F;
            text[i] = c is >= 0x20 and < 0x7F ? (char)c : ' ';
        }
        // Names are centred with spaces, and a few have wide gaps where the Spectrum's version broke the line.
        var words = new string(text).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return $"Room {room}";
        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i].ToLowerInvariant();
            words[i] = i > 0 && SmallWords.Contains(word) ? word : CultureInfo.InvariantCulture.TextInfo.ToTitleCase(word);
        }
        return string.Join(' ', words);
    }

    // Left in lower case inside a name, as in "At the Foot of the Megatree".
    private static readonly HashSet<string> SmallWords = new() { "a", "an", "and", "at", "by", "for", "in", "of", "on", "or", "over", "the", "to" };

    /// <summary>One cell of a room's map, which has two bits a cell, four cells a byte, eight bytes a row.</summary>
    public static Cell CellAt(ReadOnlySpan<byte> ram, int room, int x, int y)
    {
        byte packed = ram[RecordAddress(room) + MapOffset + y * 8 + x / 4];
        return (Cell)(packed >> (6 - 2 * (x % 4)) & 3);
    }

    /// <summary>
    /// The cells of a room's conveyor, which the game draws over the map. Its record gives the length in the low six
    /// bits (none if 0), then the row and column of its left end.
    /// </summary>
    public static List<RoomPoint> ConveyorCells(ReadOnlySpan<byte> ram, int room)
    {
        int record = RecordAddress(room), length = ram[record + ConveyorOffset] & 0x3F;
        var cells = new List<RoomPoint>(length);
        for (int i = 0; i < length; i++)
            cells.Add(new RoomPoint(ram[record + ConveyorOffset + 2] + i, ram[record + ConveyorOffset + 1]));
        return cells;
    }

    /// <summary>
    /// The cells of a room's stairs, which the game draws over the map. Its record gives the row of the top step (bit 7
    /// set means there are none), its column, then the length in the low six bits. They run down and to the right, or
    /// down and to the left when bit 7 of the length is set. In <see cref="MovingStairsRoom"/> the game then redraws
    /// them as a conveyor.
    /// </summary>
    public static List<RoomPoint> StairCells(ReadOnlySpan<byte> ram, int room)
    {
        int record = RecordAddress(room);
        byte row = ram[record + StairsOffset], column = ram[record + StairsOffset + 1], shape = ram[record + StairsOffset + 2];
        var cells = new List<RoomPoint>();
        if ((row & 0x80) == 0)
            for (int i = 0; i < (shape & 0x3F); i++)
                cells.Add(new RoomPoint(column + ((shape & 0x80) != 0 ? -i : i), row + i));
        return cells;
    }

    /// <summary>The cells covered by a room's conveyor and stairs.</summary>
    public static HashSet<RoomPoint> Fittings(ReadOnlySpan<byte> ram, int room) =>
        ConveyorCells(ram, room).Concat(StairCells(ram, room)).ToHashSet();

    /// <summary>The cell at Willy's top left. He is two cells wide and two high.</summary>
    public static RoomPoint Willy(ReadOnlySpan<byte> ram) => new(ram[ColumnAddress], ram[HeightAddress] / 8);

    /// <summary>A room's guardians, with Maria while she is in the Master Bedroom.</summary>
    public static List<Guardian> Guardians(ReadOnlySpan<byte> ram, int room)
    {
        int record = RecordAddress(room), first = ram[record + GuardiansOffset], count = ram[record + GuardiansOffset + 1];
        var guardians = new List<Guardian>(count + 1);
        for (int i = 0; i < count; i++)
        {
            int at = GuardianTable + (first + i) * 8;
            guardians.Add(new Guardian((ram[at] & 0x80) != 0, new RoomPoint(ram[at + 1], ram[at + 2]), ram[at + 7], ram[at + 4]));
        }
        if (room == JetSetWillyGame.BedroomRoom && ram[JetSetWillyGame.MariaGoneAddress] == 0)
            guardians.Add(new Guardian(false, Maria, Maria.Y, Maria.Y));
        return guardians;
    }

    /// <summary>The rows that arrows fly along in a room, from one side to the other.</summary>
    public static List<int> ArrowRows(ReadOnlySpan<byte> ram, int room)
    {
        var rows = new List<int>();
        for (int i = 0; i < ArrowCount; i++)
            if ((ram[ArrowTable + i * 4] & 0x7F) == room) rows.Add(ram[ArrowTable + i * 4 + 3]);
        return rows;
    }

    /// <summary>
    /// Where to put Willy in a room: open air two cells wide and two high, with floor or wall under both columns, and
    /// no stairs or conveyor in any of those cells. Out of reach of every guardian and arrow if possible, as near to
    /// <paramref name="near"/> as possible. Where every place is in reach, the one a guardian takes longest to get to,
    /// since after losing a life Willy starts again where he landed, with the guardians back where they started.
    /// Null if there is nowhere to stand at all.
    /// </summary>
    public static Landing? LandingSpot(ReadOnlySpan<byte> ram, int room, RoomPoint near)
    {
        var fittings = Fittings(ram, room);
        var open = new bool[Width, Height];
        var solid = new bool[Width, Height];
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                var cell = CellAt(ram, room, x, y);
                bool fitted = fittings.Contains(new RoomPoint(x, y));
                open[x, y] = cell == Cell.Air && !fitted;
                solid[x, y] = (cell is Cell.Floor or Cell.Wall) && !fitted;
            }
        var guardians = Guardians(ram, room);
        var arrows = ArrowRows(ram, room);

        Landing? best = null;
        var bestScore = (Reach: 0, Arrow: false, Distance: 0);
        // Standing on row 15 would put Willy's feet below the room, so the lowest place to stand has its top on row 13.
        for (int y = 0; y + 2 < Height; y++)
            for (int x = 0; x + 1 < Width; x++)
            {
                if (!open[x, y] || !open[x + 1, y] || !open[x, y + 1] || !open[x + 1, y + 1] || !solid[x, y + 2] || !solid[x + 1, y + 2]) continue;
                var spot = new RoomPoint(x, y);
                var score = (
                    Reach: guardians.Select(g => g.Reach(spot) ?? int.MaxValue).DefaultIfEmpty(int.MaxValue).Min(),
                    Arrow: arrows.Any(row => Guardian.Overlaps(y, row - 1, row + 1)),
                    Distance: (x - near.X) * (x - near.X) + (y - near.Y) * (y - near.Y));
                if (best is null || Better(score, bestScore))
                    (best, bestScore) = (new Landing(spot, score.Reach == int.MaxValue && !score.Arrow), score);
            }
        return best;
    }

    // Out of the guardians' reach comes first, then out of the arrows' way, then nearness.
    private static bool Better((int Reach, bool Arrow, int Distance) a, (int Reach, bool Arrow, int Distance) b) =>
        a.Reach != b.Reach ? a.Reach > b.Reach : a.Arrow != b.Arrow ? !a.Arrow : a.Distance < b.Distance;

    /// <summary>The items, or none if the game hasn't set up its table yet.</summary>
    public static IReadOnlyList<MansionItem> ReadItems(ReadOnlySpan<byte> ram)
    {
        int table = ram[ItemTablePointer] | ram[ItemTablePointer + 1] << 8;
        if (table < 0x0800 || table + ItemCount * 4 > 0xD000) return Array.Empty<MansionItem>();
        var items = new MansionItem[ItemCount];
        for (int i = 0; i < ItemCount; i++)
        {
            int at = table + i * 4;
            items[i] = new MansionItem(i, ram[at], ram[at + 1], ram[at + 2], ram[at + 3] != 0);
        }
        return items;
    }
}
