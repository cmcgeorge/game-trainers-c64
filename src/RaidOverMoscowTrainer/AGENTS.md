# Raid Over Moscow trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/RaidOverMoscow.md](../../docs/RaidOverMoscow.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/RaidOverMoscowGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `RaidOverMoscow()` runs the buttons against made-up memory |

## Before you change anything

- One set of addresses serves both releases. A new signature, patch or address has to match both.
- The time left isn't stored anywhere. It is the limit minus the CIA chip's clock (`$DC08` to `$DC0A`), and those are registers, not RAM, so the trainer can't show or set it. Only the limit can be changed.
- The jump buttons put `LDA #code` / `STA $02C0` over the five bytes at `$9EBF` for up to a second. The original bytes must go back whatever happens, so keep that in the `finally` block.
- The score is kept in hundreds with the low pair first; the time limit has the high pair first.
- Most text in the game has 4 added to each letter and the top bit set. A plain search for words finds very little.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `rr_map.bin` and `rt_title.bin` in `.data` it also checks the definition against real game memory. They hold a map screen and a title screen.

- Test on both releases.
- In a control run, keep some input going. After a minute without any, the game returns to the title screen and the comparison is worthless.

## Not confirmed

- Which stage uses the lost-aircraft code at `$9425` and which the one at `$14CA` wasn't traced. Both are patched.
