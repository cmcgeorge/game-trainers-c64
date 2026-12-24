# The Movie Monster Game trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/MovieMonster.md](../../docs/MovieMonster.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/MovieMonsterGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `MovieMonster()` runs the buttons against made-up memory |

## Before you change anything

- All the signatures are in the film's program, which is why the trainer waits on the marquee. Don't add one from the marquee: it would never match at the same time as the others.
- *Unlimited endurance* needs both sites. Nostalgia's own cheat changes `$3F1A` only, and with that alone a weak monster still dies, so "partly on" is the truth.
- The special actions branch on the sign of the power they have just stored. `LDA` in place of `STA` leaves the old, positive power for that test.
- Endurance is 16-bit with the low byte first, and the panel's bar shows the high byte. The score is one digit per byte.
- *Objective met* also clears hunger in a Lunch film.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `mm_play.bin`, `mm_play2.bin`, `mm_lunch.bin` and `mm_play_yy.bin` in `.data` it also checks the definition against real game memory. They hold three films, and one with Nostalgia's cheats on.

- Snapshots have to be taken during a film.

## Not confirmed

- Only two monsters (Mr. Meringue and Godzilla), two objectives (Escape and Lunch) and one city (San Francisco) were tried. The film's code was the same for all of those. The rest is assumed.
