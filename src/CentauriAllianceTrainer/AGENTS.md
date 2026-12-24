# Centauri Alliance trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/CentauriAlliance.md](../../docs/CentauriAlliance.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/CentauriAllianceGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Game/Party.cs` | Offsets in a character's record, and reading names and numbers from it |
| `Game/World.cs` | The map in memory: walls, events, hazards, and the names of the 50 maps and their events |
| `Game/PartyMover.cs` | Moves the party and makes the game redraw |
| `AreaMapView.cs` | The Map tab |
| `Program.cs` | Opens the shared window and adds the Map tab |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `CentauriAlliance()` runs the buttons, the map reader and the party mover against made-up memory |

## Before you change anything

- The exploring and battle code (`$8400` to `$A7FF`), the events (`$9800`) and the regional code (`$E000`) are swapped in and out. A patch whose overlay isn't loaded is Unknown, and that is right. The signatures are all in the part that stays (`$0800` to `$83FF`).
- `PartyMover` writes the position, then J and L into the key buffer, then the count of keys. Keep that order. It acts only when `World.IsExploring` says that the walking loop is waiting for a key.
- `World` recognises a map by a hash of `$CC60` to `$CFFF`. Don't widen it to the walls: walking changes the flags kept in those bytes.
- The "seen" marks share bytes with the north walls and the encounter flags. *Reveal this map* sets one bit and keeps the rest.
- Mechanoids, aliens and illusions (`Kind` of 2 or more) use the credit and experience bytes for other things. Leave theirs alone.
- Money and experience are six digits, one per byte. LIFE and PSI are 16-bit with the low byte first.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `ca_hq.bin`, `ca_luna.bin` and `ca_combat.bin` in `.data` it also checks the definition against real game memory. They hold Alliance HQ, Lunabase and a battle, so both the exploring and the battle code are covered.

- Swap disks with `attach "file" 8` in VICE's remote text monitor, and only after a load has finished.
- A checkpoint on the print routine at `$11CC` logs everything the game says. Don't post keys while it is logging.
- The shops, stairs and story of Scenarios 2 and 4 can't be tested with these images. A failure there says nothing about the trainer.

## Not confirmed

- Anything that depends on the missing events of Scenarios 2 and 4.
