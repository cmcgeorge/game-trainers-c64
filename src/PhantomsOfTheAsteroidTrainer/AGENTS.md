# Phantoms of the Asteroid trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/PhantomsOfTheAsteroid.md](../../docs/PhantomsOfTheAsteroid.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/PhantomsGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Game/AsteroidMap.cs` | Reads the 640 × 1024 map, the 106 objects and the player's place from memory |
| `Game/Teleporter.cs` | Installs and uses the routine that moves the player |
| `MapView.cs` | The Map tab |
| `Program.cs` | Opens the shared window and adds the Map tab |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `Phantoms()` runs the buttons, the map reader and the teleporter against made-up memory |

## Before you change anything

- The Nostalgia menu's three cheats are on by default. The patches use the same bytes so that the two agree; keep them.
- The teleporter's routine is 46 bytes, exactly the size of the unused gap at `$7E9C`. It can't grow by a byte.
- Order matters. The routine goes in before the hook at `$7A3E`, and the destination before the request flag at `$03F6`, so the game never runs half of anything. If the game doesn't take the request in 2.5 seconds, the trainer withdraws it.
- Writing a new position directly isn't enough: the game draws only the edge that scrolls in, and its collision checks read the screen.
- Five pieces of uranium have a landing place of their own in `Teleporter.Landing` (numbered from 0). They were found by trying, so don't tidy them into a formula.
- Between games the position bytes hold other things. `AsteroidMap.ReadPlayer` returns null then, and the map must cope.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `ph_play.bin` in `.data` it also checks the definition against real game memory. The dump also confirms that every piece of uranium and the exit are where the map shows them, and that the teleporter's gap is really empty.

- After a change to the teleporter or the landing places, collect all 36 pieces by teleport and go to the exit. The game should say "WOW! YOU'VE DONE IT!".

## Not confirmed

- Nothing outstanding. Only the Nostalgia release was examined.
