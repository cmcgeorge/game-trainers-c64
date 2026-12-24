# Master of Magic trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/MasterOfMagic.md](../../docs/MasterOfMagic.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/MasterOfMagicGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `MasterOfMagic()` runs the buttons against made-up memory |

## Before you change anything

- The five sites for unlimited body and mind use the same bytes as Remember's trainer. Keep them, or the two stop agreeing.
- The stat tables are indexed by creature, and entry 0 is the player. A patch in a shared routine may change the monsters as well.
- `$4ADA` is not a carrying capacity, though an earlier version of this trainer said so. It is one object's place in the object table. `GameChecks` makes sure nothing writes it.
- An object with Y = 0 is carried by the creature numbered in its X, so 0, 0 puts the Amulet in the player's pack.
- Before a game the player's position reads 0, 0. Actions that move or finish anything ask `NotInPlay` first.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `mom_title.bin` and `mom_play.bin` in `.data` it also checks the definition against real game memory. The second one also confirms that the game's win test at `$1B86` uses the pedestal's coordinates.

- `python .\scripts\live_test.py mom` runs this trainer against VICE. It first closes **every** VICE that is running, and it needs a helper program in `.docs` that isn't in the repository.

## Not confirmed

- The game's own menu was never driven from a script: the position of its flashing cursor couldn't be read. So *Put Down* on the pedestal wasn't tried by hand. The win was checked by running the game's test at `$1B7F` and by writing `$03C7`, which plays the ending.
