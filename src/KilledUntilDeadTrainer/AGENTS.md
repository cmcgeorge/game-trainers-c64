# Killed Until Dead trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/KilledUntilDead.md](../../docs/KilledUntilDead.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/KilledUntilDeadGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `KilledUntilDead()` runs the buttons against made-up memory |

## Before you change anything

- All the signatures are in the resident engine (`$0800` to `$353F`). Everything above it is swapped, so a signature there would disconnect the trainer in the middle of a case.
- The patches are in `K00`, the main overlay. Until a case is opened it isn't in memory, and Unknown is the right state.
- `$A780` and up is the case file. Its header has the same layout in all 21 cases, and suspects, weapons and rooms are numbered the same way in all of them.
- Actions check that a case is loaded before they write.
- `JSR $39CD` at `$39A7` does more than move the clock. The routine runs once per game minute and also counts down the phone and alarm waits, so the frozen clock stops those too.
- The clock on screen is text (`$3975`) and the half-hour slot is a separate number (`$0EDC`). *Rewind* sets both; the Time slot field sets only the number.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `killeduntildead_play.bin` in `.data` it also checks the definition against real game memory. It holds the start of *Weight Watchers*.

- Work on a copy of the disk image. The game saves the suspects' dossiers to `K37` on the disk, so a test changes the image.

## Not confirmed

- Only two cases were played: *Weight Watchers* for the patches, and *Hold the Mustard* to the confession. The other solutions were read from the case files.
