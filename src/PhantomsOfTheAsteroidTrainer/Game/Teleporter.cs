using System.Diagnostics;
using C64Trainers.Core.Games;

namespace PhantomsOfTheAsteroidTrainer.Game;

/// <summary>
/// Moves the player anywhere, by running the game's own teleport sequence.
/// </summary>
/// <remarks>
/// Writing a new position is not enough: the game draws only the edge that scrolls into view, so the screen, and
/// the collision checks that read it, would still show the old place. The game has teleport booths, whose routine at
/// $6D2D beams the player out, clears the creatures, loads a six-byte destination, redraws everything and beams him
/// back in. <see cref="Routine"/> does the same with a destination supplied by the trainer. It goes in a 46-byte gap
/// the game never uses, and is reached from the jump that ends the main loop.
/// </remarks>
public static class Teleporter
{
    /// <summary>The unused gap that holds <see cref="Routine"/>.</summary>
    public const int RoutineAddress = 0x7E9C;

    /// <summary>The jump at the end of the main loop.</summary>
    public const int HookAddress = 0x7A3E;

    /// <summary>Six destination bytes, then a request flag, in a part of page 3 the game clears and never uses.</summary>
    public const int DestinationAddress = 0x03F0, RequestAddress = 0x03F6;

    /// <summary>JMP $76A7, the original end of the main loop.</summary>
    public static readonly byte[] OriginalHook = { 0x4C, 0xA7, 0x76 };

    /// <summary>JMP $7E9C.</summary>
    public static readonly byte[] PatchedHook = { 0x4C, 0x9C, 0x7E };

    /// <summary>The routine, exactly as long as the gap.</summary>
    public static readonly byte[] Routine =
    {
        0xAD, 0xF6, 0x03,       // LDA $03F6     ; anything requested?
        0xF0, 0x26,             // BEQ done
        0x20, 0xDE, 0x62,       // JSR $62DE     ; beam out
        0xA9, 0x00,             // LDA #$00
        0x8D, 0xF6, 0x03,       // STA $03F6     ; request taken
        0x85, 0x02,             // STA $02       ; stop moving
        0x85, 0x03,             // STA $03
        0xA2, 0x04,             // LDX #$04
        0x95, 0x0A,             // STA $0A,X     ; clear the creatures
        0x9D, 0x98, 0x03,       // STA $0398,X   ; and the falling debris
        0xCA,                   // DEX
        0x10, 0xF8,             // BPL *-6
        0xA2, 0x05,             // LDX #$05
        0xBD, 0xF0, 0x03,       // LDA $03F0,X   ; destination
        0x95, 0xFA,             // STA $FA,X
        0xCA,                   // DEX
        0x10, 0xF8,             // BPL *-6
        0x20, 0x65, 0x61,       // JSR $6165     ; move there and redraw
        0x20, 0xF9, 0x0F,       // JSR $0FF9     ; beam in
        0x4C, 0xA7, 0x76,       // done: JMP $76A7
    };

    /// <summary>
    /// Where to stand for a uranium piece, relative to its pick-up corner. Most are reached from (2, 0), but these
    /// five lie on slopes or ledges. Each was found by trying it in the game.
    /// </summary>
    private static readonly Dictionary<int, MapPoint> Landing = new()
    {
        [5] = new(2, 1), [11] = new(1, 0), [19] = new(1, 0), [28] = new(2, 1), [34] = new(2, 1),
    };

    /// <summary>Teleports next to an object, close enough to use it.</summary>
    public static Task<string?> GoToItem(TrainerSession session, int index, CancellationToken ct = default)
    {
        var corner = AsteroidMap.PickUpCorner(session.Snapshot(), index);
        var offset = Landing.GetValueOrDefault(index, new MapPoint(2, 0));
        return GoToCorner(session, new MapPoint(corner.X + offset.X, corner.Y + offset.Y), ct);
    }

    /// <summary>Teleports so that the player stands at a point on the map.</summary>
    public static Task<string?> GoTo(TrainerSession session, MapPoint player, CancellationToken ct = default) =>
        GoToCorner(session, new MapPoint(player.X - AsteroidMap.PlayerOffsetX, player.Y - AsteroidMap.PlayerOffsetY), ct);

    /// <summary>Teleports onto the exit pad.</summary>
    public static Task<string?> GoToExit(TrainerSession session, CancellationToken ct = default) =>
        GoToCorner(session, new MapPoint(AsteroidMap.Exit.X - 20, AsteroidMap.Exit.Y - 9), ct);

    /// <summary>Teleports so that the screen's corner is at a point. Returns null on success, or the reason it failed.</summary>
    private static async Task<string?> GoToCorner(TrainerSession session, MapPoint corner, CancellationToken ct)
    {
        if (corner.X < 0 || corner.Y < 0 || corner.X > AsteroidMap.Width - 40 || corner.Y > AsteroidMap.Height - 16)
            return "That is too close to the edge of the map.";
        if (Install(session) is { } problem) return problem;

        var destination = new byte[] { (byte)(corner.X % 10), (byte)(corner.X / 10), (byte)(corner.Y % 8), (byte)(corner.Y / 8), 0x17, 0x15 };
        // The request flag goes last, so the game can never see a half-written destination.
        if (!session.Write(DestinationAddress, destination) || !session.Write(RequestAddress, 1)) return "The game is no longer running.";

        var clock = Stopwatch.StartNew();
        while (clock.ElapsedMilliseconds < 2500)
        {
            await Task.Delay(40, ct);
            switch (session.ReadByte(RequestAddress))
            {
                case 0: return null;
                case null: return "The game is no longer running.";
            }
        }
        session.Write(RequestAddress, 0);
        return "The game didn't respond. Start a game, or unpause it, and try again.";
    }

    /// <summary>Puts the routine and its hook in place, if they aren't already. Returns the reason if it can't.</summary>
    public static string? Install(TrainerSession session)
    {
        if (!session.IsAttached) return "The game is no longer running.";
        for (int i = 0; i < Routine.Length; i++)
        {
            byte? now = session.ReadByte(RoutineAddress + i);
            if (now != 0 && now != Routine[i]) return "This copy of the game uses the memory the teleporter needs, so it was left alone.";
        }
        bool hooked = Holds(session, HookAddress, PatchedHook);
        if (!hooked && !Holds(session, HookAddress, OriginalHook)) return "This copy of the game has a different main loop, so the teleporter was not installed.";
        if (hooked && Holds(session, RoutineAddress, Routine)) return null;
        // The routine must be complete before anything can jump to it.
        return session.Write(RequestAddress, 0) && session.Write(RoutineAddress, Routine) && session.Write(HookAddress, PatchedHook)
            ? null : "The game is no longer running.";
    }

    private static bool Holds(TrainerSession session, int address, byte[] bytes)
    {
        for (int i = 0; i < bytes.Length; i++)
            if (session.ReadByte(address + i) != bytes[i]) return false;
        return true;
    }
}
