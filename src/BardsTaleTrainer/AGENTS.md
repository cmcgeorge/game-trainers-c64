# The Bard's Tale trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/BardsTale.md](../../docs/BardsTale.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/BardsTaleGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `BardsTale()` runs the buttons against made-up memory |

## Before you change anything

- The five attributes are packed three values to two bytes, not five bits in a row. An earlier version got this wrong and gave Dx, Cn and Lk of 5. Use the existing helper, which also keeps the starting hit points that share the last byte.
- Hits and spell points are 16-bit with the **high** byte first. Gold and experience are twelve digits, one per byte.
- A record whose first byte is 0 is an empty place. `$CB00` is the summoned creature, not a member.
- Go through `ForEachMember`, which skips empty places and notices when the game has gone.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `bt_title.bin` and `bt_play.bin` in `.data` it also checks the definition against real game memory. The second one also confirms that every member's attributes unpack to 3 to 18.

- After a write, read a member's sheet, not the roster. The roster is redrawn from seven places only.
- Menus read the KERNAL, so the monitor's keyboard command works there. The name prompt and the street read the hardware and need posted keys.
- `python .\scripts\live_test.py bt` runs this trainer against VICE. It first closes **every** VICE that is running. It needs `.data/bt_play.bin`, for its party, and a helper program in `.docs` that isn't in the repository.

## Not confirmed

- Whether `$28` and `$29` are the party's live position. In the test session the keys tried in the street turned the party but never moved it, and neither byte changed. Settle this in VICE before adding anything that moves the party.
- Which key walks forward in the street, and how to leave the second page of a member's sheet.
