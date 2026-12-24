# Kane trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/Kane.md](../../docs/Kane.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/KaneGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `Kane()` runs the buttons against made-up memory |

## Before you change anything

- The four `DEC $8FAC` sites are each followed by a test of the lives left. `LDA $8FAC` sets the flags for that test, and `NOP` would not.
- Scene 1 is both the bird hunt and the ride. The actions tell them apart by the words on the panel as well as the scene number, so keep both tests.
- Lives are a plain byte. Arrows, bullets, birds, the clock and the distance are packed decimal.
- `$3B92` looks like a good signature but has a second copy at `$83B5`, so it isn't used.
- Only the graphics at `$4000` to `$87FF` change between stages. Every other address holds throughout.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `kane_title.bin`, `kane_birds.bin`, `kane_ride.bin`, `kane_town.bin` and `kane_train.bin` in `.data` it also checks the definition against real game memory. They hold the title screen and all four stages.

- Never load this game in warp mode, and don't start it with `-autostart-warp`. The unpacker hangs.
- Lives set during the bird hunt last only until the next bird is shot.

## Not confirmed

- Nothing outstanding. Only this image was examined.
