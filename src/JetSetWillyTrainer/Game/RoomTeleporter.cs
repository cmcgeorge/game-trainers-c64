using System.Diagnostics;
using C64Trainers.Core.Games;

namespace JetSetWillyTrainer.Game;

/// <summary>
/// Moves Willy to any room, standing on solid ground.
/// </summary>
/// <remarks>
/// The game has a room-select cheat of its own at $1BBC, which the main loop calls on every pass. In this copy its
/// first byte is RTS, so the rest is never run. <see cref="Routine"/> takes its place: when the trainer leaves a
/// request, it sets the room and Willy's position and jumps into the game's own room entry at $2E07, which draws the
/// room and makes that position the place Willy comes back to after losing a life. Unlike the game's cheat it doesn't
/// go through $1027, which would move Willy to an edge if the room happened to be next door.
/// </remarks>
public static class RoomTeleporter
{
    /// <summary>The disabled room-select cheat.</summary>
    public const int RoutineAddress = 0x1BBC;

    /// <summary>Just after the routine: the request (room + 1, or 0 for none), then Willy's column and height.</summary>
    public const int RequestAddress = RoutineAddress + 0x2D, ColumnAddress = RequestAddress + 1, HeightAddress = RequestAddress + 2;

    /// <summary>What this copy holds there: RTS, then the start of the game's room-select code, which is never reached.</summary>
    public static readonly byte[] OriginalCode = Convert.FromHexString(
        "6043C901D0F8A544C95ED0F278A9008D18D4A2008A48201B10A543D0F9201B10A543C901D0F768AAA544DDB51BD0CFE8");

    /// <summary>The routine, then its three bytes of data, as long as <see cref="OriginalCode"/>.</summary>
    public static readonly byte[] Routine =
    {
        0xAE, 0xE9, 0x1B,       // LDX $1BE9     ; request
        0xF0, 0x27,             // BEQ done
        0xCA,                   // DEX
        0x86, 0x0E,             // STX $0E       ; room
        0xAD, 0xEA, 0x1B,       // LDA $1BEA
        0x85, 0x4F,             // STA $4F       ; column
        0xAD, 0xEB, 0x1B,       // LDA $1BEB
        0x85, 0x1C,             // STA $1C       ; height
        0xA5, 0x50,             // LDA $50
        0x29, 0x04,             // AND #$04      ; keep the way he faces, first frame of the walk
        0x85, 0x50,             // STA $50
        0xA9, 0x00,             // LDA #$00
        0x8D, 0xE9, 0x1B,       // STA $1BE9     ; request taken
        0x85, 0x32,             // STA $32       ; first step within the column
        0x85, 0x51,             // STA $51       ; nothing fallen yet
        0x85, 0x53,             // STA $53       ; not a fatal fall
        0x85, 0x52,             // STA $52
        0xA9, 0x02,             // LDA #$02
        0x85, 0x33,             // STA $33       ; falling, so he lands on the spot at once
        0x4C, 0x07, 0x2E,       // JMP $2E07     ; enter the room
        0x60,                   // done: RTS
        0x00, 0x00, 0x00,       // request, column, height
    };

    private const int CodeLength = RequestAddress - RoutineAddress;

    /// <summary>Takes Willy to a room. Returns what happened, in words for the player.</summary>
    public static async Task<string> GoTo(TrainerSession session, int room, CancellationToken ct = default)
    {
        if (room is < 0 or >= Mansion.RoomCount) return "There is no such room.";
        if (session.ReadByte(Mansion.ColumnAddress) is null) return JetSetWillyGame.Gone;
        if (!JetSetWillyGame.InPlay(session.Snapshot())) return "Start a game first.";
        if (Install(session) is { } problem) return problem;

        var ram = session.Snapshot();
        string name = Mansion.RoomName(ram, room);
        if (Mansion.LandingSpot(ram, room, Mansion.Willy(ram)) is not { } landing) return $"There is nowhere to stand in {name}.";

        // The request goes last, so the game never sees half a destination.
        if (!session.Write(ColumnAddress, (byte)landing.Spot.X, (byte)(landing.Spot.Y * 8)) || !session.Write(RequestAddress, (byte)(room + 1)))
            return JetSetWillyGame.Gone;

        var clock = Stopwatch.StartNew();
        while (clock.ElapsedMilliseconds < 2500)
        {
            await Task.Delay(40, ct);
            switch (session.ReadByte(RequestAddress))
            {
                case 0:
                    return landing.Safe || session.GetPatch("guardians") == PatchState.On ? $"Willy is in {name}."
                        : $"Willy is in {name}. Every place to stand here is in reach of a guardian or an arrow, so get moving, or turn on Guardians can't hurt you.";
                case null: return JetSetWillyGame.Gone;
            }
        }
        session.Write(RequestAddress, 0);
        return "The game didn't respond. If it is paused, press Space, then try again.";
    }

    /// <summary>Puts the routine in place, if it isn't already. Returns the reason if it can't.</summary>
    public static string? Install(TrainerSession session)
    {
        if (session.ReadByte(RoutineAddress) is null) return JetSetWillyGame.Gone;
        var ram = session.Snapshot();
        if (ram.AsSpan(RoutineAddress, CodeLength).SequenceEqual(Routine.AsSpan(0, CodeLength))) return null;
        if (!ram.AsSpan(RoutineAddress, OriginalCode.Length).SequenceEqual(OriginalCode))
            return "This copy of the game has different code where the teleporter goes, so it was left alone.";
        // Everything after the RTS first, then the byte that replaces it: until then the game returns at once.
        return session.Write(RoutineAddress + 1, Routine[1..]) && session.Write(RoutineAddress, Routine[0]) ? null : JetSetWillyGame.Gone;
    }
}
