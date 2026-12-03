namespace PhantomsOfTheAsteroidTrainer.Game;

/// <summary>What an object on the asteroid is.</summary>
public enum AsteroidItemKind { Uranium, Fuel, Energy, Oxygen }

/// <summary>An object, with the position its tile occupies in whole characters.</summary>
public sealed record AsteroidItem(int Index, AsteroidItemKind Kind, int X, int Y, int Remaining);

/// <summary>A point on the map in whole characters.</summary>
public readonly record struct MapPoint(int X, int Y);

/// <summary>
/// Reads the asteroid out of the running game. The cave is 128 rows of 64 blocks at $E000, each block being
/// 10 x 8 characters, so the world is 640 x 1024 characters.
/// </summary>
/// <remarks>
/// The game keeps the position of the top-left corner of the screen, not of the player. The player always stands
/// <see cref="PlayerOffsetX"/> characters across and <see cref="PlayerOffsetY"/> down from it. That offset is exact:
/// all 36 uranium pieces sit at their pick-up position plus (20, 9), the 9 being the floor the player stands on.
/// </remarks>
public static class AsteroidMap
{
    /// <summary>World size in characters.</summary>
    public const int Width = 640, Height = 1024;

    /// <summary>Characters from the corner of the screen to the player's middle.</summary>
    public const int PlayerOffsetX = 20, PlayerOffsetY = 8;

    /// <summary>Objects in the game's table, and how many of them are uranium.</summary>
    public const int ItemCount = 106, UraniumCount = 36;

    /// <summary>The middle of the exit pad.</summary>
    public static readonly MapPoint Exit = new(555, 881);

    private const int BlocksAcross = 64, BlocksDown = 128, BlockWidth = 10, BlockHeight = 8;
    private const int RowLow = 0x42FC, RowHigh = 0x437C, BlockLow = 0x43FC, BlockHigh = 0x44FC;
    private const int LeftHigh = 0x6489, LeftLow = 0x64F3, TopHigh = 0x6631, TopLow = 0x669B, Amount = 0x67D9;

    /// <summary>The character code at every position, row by row.</summary>
    public static byte[] ReadCharacters(ReadOnlySpan<byte> ram)
    {
        var result = new byte[Width * Height];
        for (int row = 0; row < BlocksDown; row++)
        {
            int rowStart = ram[RowLow + row] | ram[RowHigh + row] << 8;
            for (int column = 0; column < BlocksAcross; column++)
            {
                int block = ram[(rowStart + column) & 0xFFFF];
                int tiles = ram[BlockLow + block] | ram[BlockHigh + block] << 8;
                for (int y = 0; y < BlockHeight; y++)
                    for (int x = 0; x < BlockWidth; x++)
                        result[(row * BlockHeight + y) * Width + column * BlockWidth + x] = ram[(tiles + y * BlockWidth + x) & 0xFFFF];
            }
        }
        return result;
    }

    /// <summary>The top-left corner of the screen.</summary>
    public static MapPoint ReadCorner(ReadOnlySpan<byte> ram) => new(ram[0xAB] * 10 + ram[0xAA], ram[0xAD] * 8 + ram[0xAC]);

    /// <summary>The player's position, or null between games, when those bytes are used for something else.</summary>
    public static MapPoint? ReadPlayer(ReadOnlySpan<byte> ram)
    {
        if (ram[0xAA] > 9 || ram[0xAC] > 7) return null;
        var corner = ReadCorner(ram);
        var player = new MapPoint(corner.X + PlayerOffsetX, corner.Y + PlayerOffsetY);
        return player.X < Width && player.Y < Height ? player : null;
    }

    /// <summary>All 106 objects, including those already used up.</summary>
    public static IReadOnlyList<AsteroidItem> ReadItems(ReadOnlySpan<byte> ram)
    {
        var items = new AsteroidItem[ItemCount];
        for (int i = 0; i < ItemCount; i++)
        {
            var kind = i < UraniumCount ? AsteroidItemKind.Uranium : i < 56 ? AsteroidItemKind.Fuel
                : i < 86 ? AsteroidItemKind.Energy : AsteroidItemKind.Oxygen;
            var pickUp = PickUpCorner(ram, i);
            items[i] = new AsteroidItem(i, kind, pickUp.X + 20, pickUp.Y + (kind == AsteroidItemKind.Uranium ? 9 : 8), ram[Amount + i]);
        }
        return items;
    }

    /// <summary>The nearest screen corner from which an object can be reached. The range is four characters each way.</summary>
    public static MapPoint PickUpCorner(ReadOnlySpan<byte> ram, int index) =>
        new(ram[LeftHigh + index] * 10 + ram[LeftLow + index], ram[TopHigh + index] * 8 + ram[TopLow + index]);

    /// <summary>
    /// Whether the player fits at a point: every character he would cover, with one to spare on each side, is empty.
    /// Anything else on the map is rock, machinery or an energy beam, and beams kill on contact.
    /// </summary>
    public static bool HasRoom(ReadOnlySpan<byte> characters, MapPoint at)
    {
        for (int y = at.Y - 2; y <= at.Y + 1; y++)
            for (int x = at.X - 2; x <= at.X + 2; x++)
                if (x < 0 || y < 0 || x >= Width || y >= Height || characters[y * Width + x] != 0) return false;
        return true;
    }
}
