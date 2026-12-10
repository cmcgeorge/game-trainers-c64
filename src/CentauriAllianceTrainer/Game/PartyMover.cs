using System.Diagnostics;
using C64Trainers.Core.Games;

namespace CentauriAllianceTrainer.Game;

/// <summary>Moves the party to any square of the current map.</summary>
/// <remarks>
/// The position is two bytes, but the game draws the view only after a key. So the trainer writes the new position,
/// then types J and L into the game's own key buffer: the party turns left and back, and the game draws where it now
/// stands. Anything on the new square happens as if the party had walked there.
/// </remarks>
public static class PartyMover
{
    /// <summary>Turn left, turn right, as the game stores the keys.</summary>
    public static readonly byte[] RedrawKeys = { 0xCA, 0xCC };

    /// <summary>Moves the party. Returns null when it has arrived, or the reason it couldn't.</summary>
    public static async Task<string?> GoTo(TrainerSession session, int north, int east, CancellationToken ct = default)
    {
        if (north is < 0 or >= World.Size || east is < 0 or >= World.Size) return "That square is off the map.";
        if (session.ReadByte(World.NorthAddress) is null) return CentauriAllianceGame.Gone;
        if (!World.IsExploring(session.Snapshot()))
            return "The party can be moved only while it is walking around. Leave the shop, message or battle first.";

        // The key count goes last, so the game never reads a key the trainer hasn't finished writing.
        if (!session.Write(World.NorthAddress, (byte)north, (byte)east)
            || !session.Write(World.KeyBuffer, RedrawKeys)
            || !session.Write(World.KeyCount, (byte)RedrawKeys.Length))
            return CentauriAllianceGame.Gone;

        var clock = Stopwatch.StartNew();
        while (clock.ElapsedMilliseconds < 3000)
        {
            await Task.Delay(50, ct);
            switch (session.ReadByte(World.KeyCount))
            {
                case 0: return null;
                case null: return CentauriAllianceGame.Gone;
            }
        }
        // Take the keys back, so they don't turn up later in a menu.
        session.Write(World.KeyCount, 0);
        return "The party was moved, but the game didn't redraw. It will when the party next turns or steps.";
    }
}
