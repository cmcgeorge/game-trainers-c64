# Commando trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/Commando.md](../../docs/Commando.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/CommandoGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `Commando()` runs the buttons against made-up memory |

## Before you change anything

- The area byte `$04F3` must stay read-only. Its low two bits pick the map, and a new man starts at the first checkpoint not below the current row. A row above `$A6` in the 2nd or 3rd area runs off the end of the checkpoint table and draws rubbish. *Finish this area* changes area the game's own way.
- *Finish this area* writes the row (`$0403` = 0) before the soldier count (`$04EF` = 0). The game redraws the gate screen from the row when the walk begins, so the other order shows the wrong screen.
- A fixed object appears only when its row in the area's list is exactly the row on screen, and the list index `$04E8` is set afresh only when a man starts. *Go to the gate* therefore moves the index as well as the row. The *Rows to the gate* value can't, which its README note admits.
- The men are a plain byte that the panel prints as two hex digits. Above 9 the panel shows a wrong character, so the field stops at 9. `1` is the last man: at `0` the next death counts down to 255.
- The grenades and both scores are packed decimal. The score has its low pair first; the high score has its high pair first.
- `DEC $0500` at `$0996` is followed by a test of the men left. `LDA $0500` sets the flags for it, and `NOP` would not.
- The buttons recognise play by the word SCORE on the panel at `$E348`, in the game's own character codes (`A` is `$5B`, `0` is `$21`). The title and message screens clear that row.
- The screen is at `$E000`-`$E3FF`, under the KERNAL ROM. The trainer reads and writes the RAM there, which is what the VIC chip displays.
- This copy has no cheat menu, so no replacement bytes had to match anyone else's. `AD` at `$0996` happens to be the published POKE.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `cmd_title.bin`, `cmd_play.bin`, `cmd_area2.bin` and `cmd_area3.bin` in `.data` it also checks the definition against real game memory. They hold the title screen and the start of each area.

- `.docs/re/cmd/verify.py` repeats every control run against a VICE started with `sess.py cmd start:Commando.t64`. It takes about five minutes.
- Standing still at the start of a new game costs a man within four seconds. That is the quickest test of the life and invincibility cheats.
- To lose a man on demand, write `1` to `$04E6` and then `1` to `$0503`.
- To reach the 2nd or 3rd area for a test, press *Finish this area*, or write the area to `$04F3` and `$A5` to `$0403` and lose a man.

## Not confirmed

- *Invincibility* was tried against rifle fire, grenades and soldiers. Lorries, motorcycles, mortar shells and rockets go through the same check at `$100F` (read from the code), but were not met in a test.
- That mortar crews and bazooka men keep firing with *Soldiers hold their fire* on was read from the code, not seen.
- *Safe trenches and water* was tried on the trench at the start of the 3rd area. The river and trenches of the 2nd area use the same bit of the same table.
- Only this image was examined. The points per enemy in the guide come from the table at `$256D`, not from play.
