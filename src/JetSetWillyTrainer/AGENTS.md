# Jet Set Willy trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/JetSetWilly.md](../../docs/JetSetWilly.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/JetSetWillyGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Game/Mansion.cs` | Reads rooms, items, guardians and arrows from memory, and works out where Willy can land |
| `Game/RoomTeleporter.cs` | Installs and uses the routine that moves Willy |
| `RoomsView.cs` | The Rooms tab |
| `Program.cs` | Opens the shared window and adds the Rooms tab |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `JetSetWilly()` runs the buttons, the room reader and the teleporter against made-up memory |

## Before you change anything

- Three patches use the bytes the crack's own questions write (lives, clock, guardians). Keep them.
- Each patch site is matched together with an instruction or two around it, so `Address` in the code can be a few bytes before the instruction named in the doc.
- The teleporter replaces the game's disabled room cheat at `$1BBC`: 45 bytes of routine and 3 of data. Everything after the first byte is written first, then the first byte, because the main loop calls it on every pass.
- `Mansion.LandingSpot` avoids guardians and arrows for a reason. Willy starts again where he landed, so a bad spot costs every life. The first version lost ten in one room.
- On the title screen the room number is left over from before, and after a game the lives are `$FF`. Actions use both to tell whether a game is on.
- Maria's sprite is switched on through a VIC register, which isn't in RAM, so the trainer can't remove her from the room Willy is in.
- The block lookup at `$35E4` has a second copy at `$39B1`, so it isn't used as a signature.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `jsw_title.bin`, `jsw_play0.bin`, `jsw_play1.bin` and `jsw_play_yyy.bin` in `.data` it also checks the definition against real game memory. They hold the title screen, two moments of play, and play with all three of the crack's cheats on. The room on screen is compared with the room's record.

- Hold Space for about 0.6 s at the intro. A tap of 0.15 s was missed.
- The first key after restoring a snapshot is sometimes lost, so run every pair twice.
- After a change to the landing rules, visit all 60 rooms and stand still in each for a few seconds. In the last tour, Willy lost nothing in the 53 rooms that have a safe floor.

## Not confirmed

- Nothing outstanding. Only this image was examined.
