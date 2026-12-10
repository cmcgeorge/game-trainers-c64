namespace CentauriAllianceTrainer.Game;

/// <summary>One of the game's 16 x 16 maps, as recognised by <see cref="World.Identify"/>.</summary>
/// <param name="Resource">The game's resource number for the map.</param>
/// <param name="Name">What the trainer calls it.</param>
/// <param name="Disk">The disk it is on.</param>
public sealed record MapName(int Resource, string Name, string Disk);

/// <summary>What a square of the map holds besides its walls.</summary>
[Flags]
public enum Square
{
    /// <summary>Nothing special.</summary>
    None = 0,
    /// <summary>Something happens here: a shop, a stairway, a message.</summary>
    Event = 1,
    /// <summary>Stepping here moves the party to another square.</summary>
    Teleport = 2,
    /// <summary>Stepping here hurts the party.</summary>
    Hazard = 4,
    /// <summary>A fight may start here. It happens once at most; the mark goes when it has.</summary>
    Encounter = 8,
    /// <summary>The party has seen it, so the game's own map (V) shows it.</summary>
    Seen = 16,
}

/// <summary>
/// The map in memory, where the party is on it, and the ports. Explained in docs/CentauriAlliance.md.
/// </summary>
public static class World
{
    /// <summary>The party's position: north (0-15), east (0-15), and facing (0 north, 1 east, 2 south, 3 west).</summary>
    public const int NorthAddress = 0xF0, EastAddress = 0xF1, FacingAddress = 0xF4;

    /// <summary>The port the party is at or under, 0-11, numbered as <see cref="Ports"/>.</summary>
    public const int PortAddress = 0x89;

    /// <summary>Four planes of 256 bytes, one per side: the wall to the north, south, east and west of each square.</summary>
    public const int NorthWalls = 0xC800, SouthWalls = 0xC900, EastWalls = 0xCA00, WestWalls = 0xCB00;

    /// <summary>Eight event squares (north, east), then their events.</summary>
    public const int EventSquares = 0xCC00, Events = 0xCC10;

    /// <summary>The map's monsters and items, which differ on every map, so the trainer can tell which map it is.</summary>
    public const int FingerprintStart = 0xCC60, FingerprintEnd = 0xD000;

    /// <summary>The game's typed-ahead keys and their count. The trainer adds keys here to make the game redraw.</summary>
    public const int KeyBuffer = 0x0248, KeyCount = 0xDE;

    /// <summary>Squares on a side.</summary>
    public const int Size = 16;

    /// <summary>A wall byte: bit 5 is a wall, and with bit 0 or 1 it is a door the party can kick through (K).</summary>
    public const byte Wall = 0x20, DoorBits = 0x03;

    /// <summary>Flag bits in the top two bits of each wall byte.</summary>
    private const byte EncounterBit = 0x80, SeenBit = 0x40;

    /// <summary>The start of the main loop that runs while the party walks around. A battle puts other code there.</summary>
    public const int ExplorerAddress = 0x8400;

    /// <summary>The code at <see cref="ExplorerAddress"/>.</summary>
    public static readonly byte[] ExplorerCode = Convert.FromHexString("20210820458CA90085D4");

    /// <summary>
    /// Zero-page flags: <see cref="BusyFlag"/> is set in Alliance HQ and in battle; <see cref="WaitingFlag"/> is set
    /// when the walking loop waits for a key, and cleared when an event starts; <see cref="ReturningFlag"/> is set
    /// while something like the character sheet is open.
    /// </summary>
    public const int BusyFlag = 0xC5, WaitingFlag = 0xD5, ReturningFlag = 0x5D;

    /// <summary>The ports a starship can reach, numbered as the game numbers them.</summary>
    public static readonly IReadOnlyList<string> Ports = new[]
    {
        "Lunabase", "Veladron II", "Port Minkar", "Kasdran", "Kevner's World", "Chronum",
        "Epsilon Indi", "Omicron VII", "Andrini Cluster", "Gamma Base", "Keppa Var", "Tau Eridani",
    };

    /// <summary>Names for the events found in several places. Others are particular to one map.</summary>
    public static readonly IReadOnlyDictionary<int, string> EventNames = new Dictionary<int, string>
    {
        [0x04] = "Alliance HQ", [0x05] = "Alliance Armory", [0x06] = "The Academy", [0x07] = "Bio-Maintenance",
        [0x0B] = "Starport", [0x16] = "Trader Drake's sign", [0x17] = "Shaft down", [0x1A] = "Stairs up",
        [0x27] = "Don't go in: the game asks for the ROSTER disk forever",
        [0x1B] = "Stairs down", [0x2A] = "Old stairway down", [0x35] = "Reactor entrance", [0x41] = "Zentek's Fortress",
        [0x42] = "Tonka's Tower", [0x52] = "Knave's Club", [0x5E] = "Alliance Shipyards", [0x74] = "Alien transporter",
        [0x93] = "Sealed hatch", [0xA3] = "Ancient shrine",
    };

    /// <summary>Every map, by the fingerprint of its monsters and items (FNV-1a of <see cref="FingerprintStart"/> to <see cref="FingerprintEnd"/>).</summary>
    private static readonly Dictionary<uint, MapName> Maps = new()
    {
        [0x819C7ED8] = new(0x09, "Lunabase", "Roster"),
        [0x4B374BD6] = new(0x0A, "Epsilon Indi", "Roster"),
        [0xC260B070] = new(0x0C, "Omicron VII", "Roster"),
        [0xB452837A] = new(0x0D, "Veladron II", "Roster"),
        [0xAD441576] = new(0x0E, "Port Minkar", "Roster"),
        [0x87B5C0E7] = new(0x0F, "Kasdran", "Roster"),
        [0x9085F059] = new(0x10, "Kevner's World", "Roster"),
        [0xD9C12EC2] = new(0x11, "Chronum", "Roster"),
        [0xDB63034F] = new(0x12, "Andrini Cluster", "Roster"),
        [0xA806EB01] = new(0x13, "Gamma Base", "Roster"),
        [0x9350D6A3] = new(0x14, "Keppa Var", "Roster"),
        [0x25C315DE] = new(0x15, "Tau Eridani", "Roster"),
        [0xF38DCB19] = new(0x18, "Omicron VII: Drake's tunnels, level 1", "Scenario 2"),
        [0xB7B812AC] = new(0x19, "Omicron VII: Drake's tunnels, level 2", "Scenario 2"),
        [0x032393D5] = new(0x28, "Andrini Cluster: the Oracle's mine, level 1", "Scenario 1"),
        [0x8D3728FE] = new(0x29, "Andrini Cluster: the Oracle's mine, level 2", "Scenario 1"),
        [0xD23229CF] = new(0x34, "Chronum: the plenadium reactor", "Scenario 2"),
        [0xC3A45895] = new(0x3C, "Kevner's World: Zentek's Fortress, level 1", "Scenario 1"),
        [0xD08F7132] = new(0x3D, "Kevner's World: Zentek's Fortress, level 2", "Scenario 1"),
        [0x767B0ADA] = new(0x3E, "Kevner's World: Zentek's Fortress, level 3", "Scenario 1"),
        [0x87EA4A72] = new(0x3F, "Kevner's World: Tonka's Tower, level 1", "Scenario 1"),
        [0x9F971738] = new(0x40, "Kevner's World: Tonka's Tower, level 2", "Scenario 1"),
        [0x69AEDBFF] = new(0x53, "Tau Eridani: the Knave's Club, level 1", "Scenario 2"),
        [0xDE3D3DDC] = new(0x54, "Tau Eridani: the Knave's Club, level 2", "Scenario 2"),
        [0x57039768] = new(0x5B, "Derelict human freighter", "Scenario 3"),
        [0xDFDB415D] = new(0x5C, "Derelict Manstrak troop carrier", "Scenario 3"),
        [0xCF944B41] = new(0x5D, "Derelict Arcturian ship", "Scenario 3"),
        [0x1D401862] = new(0x62, "Asteroid airlock", "Scenario 1"),
        [0xF9726F09] = new(0x63, "Ancient installation, level 1", "Scenario 4"),
        [0x79B35FF8] = new(0x64, "Ancient installation, level 2", "Scenario 4"),
        [0x42A91E4F] = new(0x68, "Ancient installation, level 3", "Scenario 4"),
        [0x915032F2] = new(0x69, "Ancient installation, level 4", "Scenario 4"),
        [0x9DD7FE1B] = new(0x75, "Pirate Dreadnought, deck 1", "Scenario 3"),
        [0xCBDBB29D] = new(0x76, "Pirate Dreadnought, deck 2", "Scenario 3"),
        [0xE56C3DB7] = new(0x77, "Pirate Dreadnought, deck 3", "Scenario 3"),
        [0x8CDDA68B] = new(0x78, "Pirate Dreadnought, deck 4", "Scenario 3"),
        [0xC114CE77] = new(0x89, "Epsilon Indi: the starbase, maintenance level", "Scenario 3"),
        [0xE8DBF200] = new(0x8A, "Epsilon Indi: the starbase, lab level", "Scenario 3"),
        [0xB24AAD03] = new(0x8B, "Epsilon Indi: the starbase, command level", "Scenario 3"),
        [0x8AEC4E60] = new(0x94, "Keppa Var: the Daynab base, level 1", "Scenario 2"),
        [0x1935D468] = new(0x95, "Keppa Var: the Daynab base, level 2", "Scenario 2"),
        [0x0B40A6B3] = new(0x96, "Keppa Var: the Daynab base, level 3", "Scenario 2"),
        [0x8AE6F4E9] = new(0x97, "Keppa Var: the Daynab base, level 4", "Scenario 2"),
        [0xDA0ED38F] = new(0xA4, "Keppa Var: the Fractyr ruins, level 1", "Scenario 4"),
        [0xA1EDCAA9] = new(0xA5, "Keppa Var: the Fractyr ruins, level 2", "Scenario 4"),
        [0x52DA8E4C] = new(0xA6, "Keppa Var: the Fractyr ruins, level 3", "Scenario 4"),
        [0x3095326D] = new(0xA7, "Keppa Var: the Fractyr ruins, level 4", "Scenario 4"),
        [0x65F2E17D] = new(0xAE, "The Fractyr homeworld, level 1", "Scenario 4"),
        [0x7099C92A] = new(0xAF, "The Fractyr homeworld, level 2", "Scenario 4"),
        [0xD6EAD673] = new(0xBC, "Earth: the Alliance council", "Scenario 2"),
    };

    /// <summary>Every map the trainer knows.</summary>
    public static IEnumerable<MapName> AllMaps => Maps.Values;

    /// <summary>Which map is in memory, or null if it is none the trainer knows (nothing loaded yet, say).</summary>
    public static MapName? Identify(ReadOnlySpan<byte> ram) => Maps.GetValueOrDefault(Fingerprint(ram));

    /// <summary>FNV-1a of the map's monster and item tables.</summary>
    public static uint Fingerprint(ReadOnlySpan<byte> ram)
    {
        uint hash = 0x811C9DC5;
        foreach (byte b in ram[FingerprintStart..FingerprintEnd]) hash = (hash ^ b) * 0x01000193;
        return hash;
    }

    /// <summary>The index of a square in each wall plane. Row 0 is the northern edge.</summary>
    public static int Index(int north, int east) => (Size - 1 - north) * Size + east;

    /// <summary>The wall bytes to the north, east, south and west of a square, in that order, without the flag bits.</summary>
    public static byte[] Walls(ReadOnlySpan<byte> ram, int north, int east)
    {
        int i = Index(north, east);
        return new[] { (byte)(ram[NorthWalls + i] & 0x3F), (byte)(ram[EastWalls + i] & 0x3F), (byte)(ram[SouthWalls + i] & 0x3F), (byte)(ram[WestWalls + i] & 0x3F) };
    }

    /// <summary>Whether a wall byte is a door.</summary>
    public static bool IsDoor(byte wall) => (wall & Wall) != 0 && (wall & DoorBits) != 0;

    /// <summary>What a square holds. The flags are spread over the top bits of the four wall planes, as the game reads them at $88AD.</summary>
    public static Square Contents(ReadOnlySpan<byte> ram, int north, int east)
    {
        int i = Index(north, east);
        int flags = ram[NorthWalls + i] & 0xC0 | (ram[EastWalls + i] & 0xC0) >> 2 | (ram[SouthWalls + i] & 0xC0) >> 4 | ram[WestWalls + i] >> 6;
        var square = Square.None;
        if ((flags & EncounterBit) != 0) square |= Square.Encounter;
        if ((flags & SeenBit) != 0) square |= Square.Seen;
        if ((flags & 0x20) != 0) square |= Square.Event;
        if ((flags & 0x0C) != 0) square |= Square.Hazard;
        if ((flags & 0x01) != 0) square |= Square.Teleport;
        return square;
    }

    /// <summary>The event on a square, or null if there is none.</summary>
    public static int? EventAt(ReadOnlySpan<byte> ram, int north, int east)
    {
        for (int k = 0; k < 8; k++)
            if (ram[EventSquares + 2 * k] == north && ram[EventSquares + 2 * k + 1] == east) return ram[Events + k];
        return null;
    }

    /// <summary>A short description of an event.</summary>
    public static string DescribeEvent(int id) => EventNames.TryGetValue(id, out var name) ? name : $"Special event ${id:X2}";

    /// <summary>Whether the party is walking around, with no shop, message or fight in the way and no keys waiting.</summary>
    public static bool IsExploring(ReadOnlySpan<byte> ram) =>
        ram.Slice(ExplorerAddress, ExplorerCode.Length).SequenceEqual(ExplorerCode)
        && ram[BusyFlag] == 0 && ram[WaitingFlag] == 1 && ram[ReturningFlag] == 0 && ram[KeyCount] == 0;

    /// <summary>The name of a port number.</summary>
    public static string PortName(long index) => index >= 0 && index < Ports.Count ? Ports[(int)index] : "–";

    /// <summary>A facing as a word.</summary>
    public static string FacingName(long facing) => facing switch { 0 => "North", 1 => "East", 2 => "South", 3 => "West", _ => "–" };
}
