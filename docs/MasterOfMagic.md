# Master of Magic

Image examined: `Masmagic.d64` (Remember release `M.OF MAGIC+2/REM` of the 1985 Mastertronic game by Richard Darling), SHA-256 `a0c870c5…`. One compressed file with an optional two-question trainer at startup. Once the game unpacks to `$0400`–`$FFFE`, all code and tables stay in place.

Everything below was read from the code and confirmed in the running game.

## How the variables were found

The line at the top of the screen holds the mind (`M`) and body (`B`) bars and the clock. Following the bar-drawing routines (`$2BDE`, `$38AD`) and the combat resolver at `$24C6` and `$2B2C` revealed the entity stat tables starting at `$4D89`: index `0` is the player and indices `1..N` are the monsters in the caverns.

In the Remember release, press Space at the crack intro. The page that follows offers Space for the instructions and RUN/STOP to start. After the title picture, answer `N` twice to the built-in trainer prompts (or `Y`, and this trainer will report those two cheats as already `On`), then press fire to leave the demonstration.

The game's own instructions describe the controls: a menu across the middle of the screen shows what can be done at that moment, the joystick moves its flashing cursor, and fire carries out the choice. It starts on RUN, and more options appear as the game goes on.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$4EC5` | Current body strength (`0`-`30`, starts at `30`) | byte |
| `$4E85` | Maximum body strength (`1`-`30`, starts at `30`). A healing potion adds 8 to 15 up to this (`$2DBE`) | byte |
| `$4F46` | Current mind (`0`-`30`, starts at `30`) | byte |
| `$4F05` | Maximum mind (`1`-`30`, starts at `30`). A restoring potion adds 8 to 15 up to this (`$2DDB`) | byte |
| `$4D89` | Attack power (`0`-`255`, starts at `18`) | byte |
| `$4DC7` | Defense rating (`0`-`255`, starts at `40`) | byte |
| `$4E05` | Dexterity (`0`-`255`, starts at `25`) | byte |
| `$3F70`, `$3FB0` | Player X and Y coordinates in the cavern (`0`-`255`, entrance is `123, 148`) | bytes |
| `$3F85`, `$3FC5` | Amulet of Immortality X and Y coordinates (`31, 150` in the cavern; `0, 0` when carried by the player) | bytes |
| `$4AC1`,X | Where object X is: `1` inside the container whose number is in `$3F70`,X, `2` worn or held (`$1D5D`, `$1F00`) | bytes |
| `$4C01`, `$4C02` | The objects in the right and left hands, `$FF` for none | bytes |
| `$03C7` | `$7B` once the Amulet is on the pedestal; the main loop at `$084B` then shows the ending | byte |
| `$0420`-`$0427` | The clock at the top right, as screen characters | text |

Each stat table (`$4D89`, `$4DC7`, `$4E05`, `$4E85`, `$4EC5`, `$4F05`, `$4F46`) is indexed by entity number (`0` = player, `1+` = monsters). Likewise, `$3F70,X` and `$3FB0,X` hold the X and Y coordinates of entities and world items; item `$15` (`$3F85` / `$3FC5`) is the Amulet of Immortality. An item whose Y is `0` is carried by the entity numbered in its X, so `0, 0` puts it in the player's inventory.

An earlier version of the trainer showed `$4ADA` as a carrying capacity. It is `$4AC1` + 25: the place of object 25, which starts inside object 7. The game writes it once at start-up and reads it only through the table.

**Winning.** After an object is put down, `$1B7F` checks for the Amulet (object `$15`) with the player standing at `$77, $96` (119, 150), beside the black pool, and sets `$03C7` to `$7B`. The starting square (123, 148) is close by but isn't the pedestal.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited body strength | `$24D0` | `ED 8A 03` → `E9 00 EA` | `SBC $038A` when a monster's blow lands on the player |
| | `$2DF8` | `4E C5 4E` → `AD C5 4E` | `LSR $4EC5` in the potion handler: the potion that halves body strength |
| Unlimited mind (mana) | `$2E93` | `FD D5 57` → `E9 00 EA` | `SBC $57D5,X` when casting a spell from the menu |
| | `$3A66` | `CE 46 4F` → `AD 46 4F` | `DEC $4F46` every few ticks while a spell is kept going (the upkeep, counted against `$57D9`,X) |
| | `$2E02` | `4E 46 4F` → `AD 46 4F` | `LSR $4F46` in the potion handler: the potion that halves mind |
| One-hit kills | `$2B49` | `ED 8A 03` → `A9 FF 18` | `SBC $038A` subtracting weapon damage from `$4EC5,X` (`LDA #$FF; CLC` forces a borrow below zero) |
| | `$3AEF` | `ED A8 03` → `E9 FF EA` | `SBC $03A8` subtracting offensive spell damage from `$4EC5,X` |
| Freeze the game clock | `$2C50` | `CE BC 03` → `60 EA EA` | `DEC $03BC` at the start of the routine that advances the clock at the top right. It does nothing else (it ends at `$2CD3`), and the game has no time limit, so this only stops the display |

The five sites for **Unlimited body strength** and **Unlimited mind (mana)** use the exact replacement bytes applied by Remember's built-in trainer (`E9 00 EA` and `AD xx xx`), so the two trainers agree on whether each cheat is active.

### Evidence

| Test | Without the patches | With them |
|---|---|---|
| Stand next to an attacking monster for 10 seconds | Body drops from `30` toward `0` | Body stays at `30` |
| Cast spells repeatedly | Mind drops by the spell's cost in `$57D5,X` | Mind stays at `30` |
| Attack a monster in melee or with a spell | Monster loses a few body points per hit | Monster dies on the first hit |
| Claim the Amulet of Immortality (`$3F85 = 0, $3FC5 = 0`) | Must traverse the entire cavern to `(31, 150)` and back | The Amulet appears in inventory immediately |

## Actions

- **Teleport to the Amulet chamber** and **Teleport to the pedestal** write the player's X and Y. The view at the top left redraws at once: at `(31, 150)` the Amulet lies at the player's feet, and at `(119, 150)` the black pool is beside the player.
- **Finish the quest** writes `$7B` to `$03C7`. The message window then showed "WITH A SUDDEN FLASH OF CRIMSEN LIGHT THELRIC APPEARS…", the game's ending.
- Before a game the player's position reads `0, 0`, and the buttons that move the player or the Amulet, or finish the quest, refuse.
