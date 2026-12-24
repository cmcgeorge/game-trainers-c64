# River Raid trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/RiverRaid.md](../../docs/RiverRaid.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/RiverRaidGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `RiverRaid()` runs the buttons against made-up memory |

## Before you change anything

- Five of the six patches use Remember's bytes. Keep them. *Fly over the river banks* is the trainer's own.
- The fourth signature, at `$0500`, is data, not code: the `GAME BRIDGE` label of the panel. The game's code is already in memory while Remember's menu is on screen, and this is what keeps the trainer from connecting there and writing into the menu's zero page. Don't drop it for being short or odd.
- The joystick is in port 1, unlike most of the trainers. Player 2 uses port 2.
- The score is kept in tens, high pair first, and the game ends when it would pass 9,999,990. The bridge number is two packed-decimal bytes. The river section at `$70` is a plain byte and is what the difficulty follows.
- `$7A` is jets in reserve, not lives: the jet in the air isn't counted. The panel digit at `$054D` is drawn only when the count changes, which is why *Nine jets in reserve* writes it too.
- In a two-player game the game swaps `$70`-`$7A` with `$7B`-`$85` at every turn. The fields named "other player" are the second block, whoever that is.
- *Clear the river* writes the timer before the type and reads the type again just before, because the game shifts its object table by one slot as things scroll. Keep that order.
- The buttons check `$86`: `$FF` means no game is on. F1 resets the reserve, so *Nine jets in reserve* would be undone there.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `river_title.bin`, `river_play.bin` and `river_play_yyy.bin` in `.data` it also checks the definition against real game memory. They hold the title screen, a jet just after take-off, and the same with all five of Remember's cheats on.

`python .docs\re\river\verify.py` repeats every control run in VICE (session `river`, about five minutes). It needs the snapshots `river_ready`, `river_play`, `river_bridge` and `river_2p_ready`.

- Remember's high-score saver (RUN/STOP with RESTORE) writes to the disk image. Test with a copy, as `.docs\re\river\RIVERRAI.D64` is.
- The saver doesn't write when VICE has been restored from a snapshot; start the game from the disk to test it.
- A stopping checkpoint on the crash flag at `$05A5` slows a patched game badly, because Remember's bridge patch stores to it every frame. Count hits with checkpoints that don't stop instead (`scen.py`).
- To photograph the river, `rmap.py` stops at `$9413`, which runs once for each line scrolled.

## Not confirmed

- Tank shells and helicopter shots were seen, but no jet was lost to one in a test. *Nothing destroys the jet* is taken to cover them from the code: both only set the crash flag.
- The patches were compared with control runs in game 1 at bridge 1 only. The same code runs for every game and section.
- Nothing was tested on an NTSC machine. The game burns fuel at a different rate there (`$0701`).
- C64-Wiki says section 28 has a bug that makes the next one almost unreachable after a crash. It wasn't looked for.
