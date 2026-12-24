# The Last Ninja trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/LastNinja.md](../../docs/LastNinja.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/LastNinjaGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `LastNinja()` runs the buttons against made-up memory |

## Before you change anything

- Keep every signature and patch inside `$5400` to `$7FFF`. That part stays the same when a level loads; the rest is replaced.
- The lives patch is `C5 9B` (`CMP $9B`). It works because A is always 0 there and the caller branches on the result. The well-known POKE puts `A5` there; a patch site knows only one patched form, so that shows as Unknown.
- Health is two bytes, `$00C8` and the target `$00C7` that the bar moves toward. *Refill health* writes both.
- `$03FA` is shurikens and `$03FB` smoke bombs. They were the wrong way round once. Throwing one of each settled it.
- Triad's menu makes the same change as the trainer: with limited lives off it runs `DEC $7887`, which gives `C5 9B`. The switch then shows as on. Keep the replacement bytes as they are, or the two will no longer agree.
- `$03F4` is the apple's place in the inventory. The code at `$BD6D` that gives back the last life is the apple at work, not part of Triad's cheat.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `ln_play.bin` and `ln_level2.bin` in `.data` it also checks the definition against real game memory. They hold levels 1 and 2.

- Test across a disk change as well as within a level: the trainer must stay connected.

## Not confirmed

- Levels 3 to 6. The resident code was compared between levels 1 and 2 only.
- Which objects you hold after starting on levels 3 to 6 from Triad's menu. On level 2 you hold none, and without the pouch you can't pick any up.
