# Pitstop II trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/PitstopII.md](../../docs/PitstopII.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/PitstopIIGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `PitstopII()` runs the buttons against made-up memory |

## Before you change anything

- The fuel, tyre and tank cheats call short routines at `$0400` to `$042D` that **Remember's release** added. Another release won't have them. The sites won't match there, and the cheats show as unavailable, which is right. Never point a call at `$0400` unless those routines are there. Both the normal and the trainer game install them.
- Those routines test X for 0, which is Driver 1. Everything stored per driver is indexed the same way: X = 0 for the top car, 1 for the bottom one.
- `$0078` holds 123 on the setup screen and the number of laps once the race starts. The final-lap button uses that to refuse.
- Four patches (fuel, tyres, tank, collisions) are what Remember's four questions change. Keep their bytes.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `pit_title.bin`, `pit_play.bin` and `pit_play_yyy.bin` in `.data` it also checks the definition against real game memory. They hold the setup screen, a race, and a race with Remember's cheats on.

- Set a tyre to 6 and hit a kerb to test the tyre cheat at once.
- A burst tyre beside the pits rolls the car into them instead of ending its race, so run that test elsewhere on the lap.

## Not confirmed

- No release other than Remember's was examined.
