# Master of Magic

Image examined: `Masmagic.d64` (Remember release `M.OF MAGIC+2/REM` of the 1985 Mastertronic game by Richard Darling), SHA-256 `a0c870c5…`. One compressed file with an optional two-question trainer at startup. Once the game unpacks to `$0400`–`$FFFE`, all code and tables stay in place.

Everything below was read from the code and confirmed in the running game.

## How the variables were found

The status panel on the right side of the screen draws `BODY`, `MIND`, `ATTACK`, `DEFENSE` and `DEXTERITY` bars and numbers. Following the bar-drawing routine at `$38AD` and the combat resolver at `$24C6` and `$2B2C` revealed the entity stat tables starting at `$4D89`: index `0` is the player and indices `1..N` are the monsters in the caverns.

In the Remember release, press Space through the crack intro and answer `N` twice to the built-in trainer prompts (or `Y`, and this trainer will report those two cheats as already `On`).

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$4EC5` | Current body strength (`0`-`30`, starts at `30`) | byte |
| `$4E85` | Maximum body strength (`1`-`30`, starts at `30`) | byte |
| `$4F46` | Current mind / mana (`0`-`30`, starts at `30`) | byte |
| `$4F05` | Maximum mind / mana (`1`-`30`, starts at `30`) | byte |
| `$4D89` | Attack power (`0`-`255`, starts at `18`) | byte |
| `$4DC7` | Defense rating (`0`-`255`, starts at `40`) | byte |
| `$4E05` | Dexterity (`0`-`255`, starts at `25`) | byte |
| `$4ADA` | Carry capacity (`1`-`15`, starts at `1`) | byte |
| `$3F70`, `$3FB0` | Player X and Y coordinates in the cavern (`0`-`255`, entrance is `123, 148`) | bytes |
| `$3F85`, `$3FC5` | Amulet of Immortality X and Y coordinates (`31, 150` in the cavern; `0, 0` when carried by the player) | bytes |

Each stat table (`$4D89`, `$4DC7`, `$4E05`, `$4E85`, `$4EC5`, `$4F05`, `$4F46`) is indexed by entity number (`0` = player, `1+` = monsters). Likewise, `$3F70,X` and `$3FB0,X` hold the X and Y coordinates of entities and world items; item `$15` (`$3F85` / `$3FC5`) is the Amulet of Immortality. Setting an item's coordinates to `0, 0` marks it as carried in the player's inventory.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited body strength | `$24D0` | `ED 8A 03` → `E9 00 EA` | `SBC $038A` when a monster's blow lands on the player |
| | `$2DF8` | `4E C5 4E` → `AD C5 4E` | `LSR $4EC5` (halves body strength on a trap/special effect) |
| Unlimited mind (mana) | `$2E93` | `FD D5 57` → `E9 00 EA` | `SBC $57D5,X` when casting a spell from the menu |
| | `$3A66` | `CE 46 4F` → `AD 46 4F` | `DEC $4F46` passive mana drain |
| | `$2E02` | `4E 46 4F` → `AD 46 4F` | `LSR $4F46` mana-halving effect |
| One-hit kills | `$2B49` | `ED 8A 03` → `A9 FF 18` | `SBC $038A` subtracting weapon damage from `$4EC5,X` (`LDA #$FF; CLC` forces a borrow below zero) |
| | `$3AEF` | `ED A8 03` → `E9 FF EA` | `SBC $03A8` subtracting offensive spell damage from `$4EC5,X` |
| Freeze the game clock | `$2C50` | `CE BC 03` → `60 EA EA` | `DEC $03BC` at the start of the real-time clock tick |

The five sites for **Unlimited body strength** and **Unlimited mind (mana)** use the exact replacement bytes applied by Remember's built-in trainer (`E9 00 EA` and `AD xx xx`), so the two trainers agree on whether each cheat is active.

### Evidence

| Test | Without the patches | With them |
|---|---|---|
| Stand next to an attacking monster for 10 seconds | Body drops from `30` toward `0` | Body stays at `30` |
| Cast spells repeatedly | Mind drops by the spell's cost in `$57D5,X` | Mind stays at `30` |
| Attack a monster in melee or with a spell | Monster loses a few body points per hit | Monster dies on the first hit |
| Claim the Amulet of Immortality (`$3F85 = 0, $3FC5 = 0`) and return to `(123, 148)` | Must traverse the entire cavern to `(31, 150)` and back | The Amulet appears in inventory immediately |
