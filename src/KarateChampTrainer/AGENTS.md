# Karate Champ trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/KarateChamp.md](../../docs/KarateChamp.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/KarateChampGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `KarateChamp()` runs the buttons against made-up memory |

## Before you change anything

- *Opponent can't score* takes a return address off the stack (`PLA`, `PLA`, `JMP $5C3F`). It is right only because `$5CAD` is called from one place, `$5C42`, with X = 1 for Red. Check both before you touch it.
- The three bytes of each score are two addresses apart, with White's and Red's interleaved. The trainer shows only the highest byte, which is why the values are in hundreds.
- Half-points stop at 4, and the game awards the round as soon as either fighter has 4.
- The clock patch uses the crack's byte, so infinite time chosen at the intro shows as on.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `kc_title.bin`, `kc_play.bin` and `kc_play_yyy.bin` in `.data` it also checks the definition against real game memory. They hold the title sequence, play, and play with the crack's infinite time on.

- From a script, press fire first and the direction a moment later. Otherwise the blow never comes, and the test shows nothing.

## Not confirmed

- The stage field accepts 1 to 12, but the manual describes nine settings. What happens above 9 wasn't tried.
