# Kung-Fu Master trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/KungFuMaster.md](../../docs/KungFuMaster.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/KungFuMasterGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `KungFuMaster()` runs the buttons against made-up memory |

## Before you change anything

- After the two `DEC $0545,X` that the one-hit cheat replaces, the game branches on the zero flag without loading the energy again. The replacement has to leave that flag set, which is why it is `LDA #$00`.
- The stage timer's maximum of 7999 is the game's limit: at 8000 bit 7 is set, and the game takes that for a borrow and sets the clock to zero.
- A floor change needs both `$0542` and `$0543`. The game copies the second to the first when a life starts.
- `$0554` is the boss's slot, 1 to 5, or `$FF` when there is none. Check it before writing his energy.
- `$0544` is player 2's floor. The trainer leaves player 2 alone.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `kfm_title.bin` and `kfm_play.bin` in `.data` it also checks the definition against real game memory. They hold the options screen and a game in play.

- `python .\scripts\live_test.py kfm` runs this trainer against VICE. It first closes **every** VICE that is running, and it needs a helper program in `.docs` that isn't in the repository.
- `scripts/record_kfm_playthrough.py` records a playthrough.

## Not confirmed

- The cheats were compared with a control run on floor 1 only.
