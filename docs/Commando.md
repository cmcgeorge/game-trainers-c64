# Commando (Elite Systems, 1985)

Programmed by Chris Butler, with graphics by Rory Green and Chris Harvey and music by Rob Hubbard, from Capcom's arcade game. Image examined: `Commando.t64`, SHA-256 `61c5187a…`. It holds one file, `COMMANDO` (`$0801`-`$7E24`), packed with a cruncher dated 1989. There is no intro and no cheat menu: it unpacks and goes straight to the title screen. Once unpacked, the whole game is in RAM and stays there, all three areas included.

Everything below was read from the code and confirmed in the running game, except where it says otherwise.

## How the game is laid out

| Address | Contents |
|---|---|
| `$0800`-`$4FFF` | Program and tables |
| `$5000` | Music and sound (`$5000` starts a tune, `$500F` a sound effect, `$5012` is called every frame) |
| `$6000`, `$8000`, `$A000` | The maps of the 1st, 2nd and 3rd areas: plain rows of 40 characters, top row first |
| `$C000`, `$C800`, `$D800` | The character sets of the three areas. `$D000` is the set for the title and message screens |
| `$E000` | The screen. Rows 0 to 20 are the playfield and row 21 (`$E348`) is the panel |
| `$E400`-`$FFFF` | Sprites, from pointer `$90` up |

The area is `$04F3`. Its low two bits pick the map, the character set and the tables: `0`, `1` and `3` are the three areas, and `2` is the character set of the title, "BROKE THE 1ST AREA" and score table screens, which the game selects through the same byte. That is why finishing an area adds one and then skips a value that ends in 2: the counter runs `0`, `1`, `3`, `4`, `5`, `7` and so on, and after the third area the game starts again from the first with the score and men kept.

`$0403` is the map row at the top of the screen. It starts at `$A5`, counts down as the screen scrolls and is `0` at the gate. Every time it changes, `$3F93` redraws the whole playfield from the map, which is why writing a new value moves the view at the next step forward. A new man starts at the first of the checkpoints `$13`, `$3D`, `$61`, `$83` and `$AF` (`$A6` in the 2nd and 3rd areas) that is not less than the current row (`$3E2C`), so losing a man costs at most 44 rows.

Up to eleven objects are alive at once, in parallel arrays indexed 0 to 10: type `$0492`, x `$0422`, y `$0432`, the ninth bit of x `$0412`, sprite `$0462`. The type picks a handler from the table at `$24F2`. Fixed objects (grenade boxes, prisoners, bunkers, the motorcycle) come from four lists per area, one entry per object: the map row at which it appears, x, a side or parameter byte and a kind, which picks a set-up routine from `$1C06`. `$04E8` is the index of the next entry, and `$109B` sets it afresh whenever a man starts. Empty slots are filled with ordinary soldiers at random.

Super Joe is `$041D` (x) and `$042D` (y). The joystick is read from `$DC00` (port 2). The only key the game reads is at `$38DC`: `LDA $DC01 / CMP #$EF`, which is the space bar and also the fire button of a joystick in port 1. There is no pause key.

## How the variables were found

The panel is drawn in the game's own character codes (`$21` is `0`, `$5B` is `A`), so searching for the word SCORE in screen codes finds nothing. The panel's row holds `6D 5D 69 6C 5F` for SCORE; the code that writes the digits after it (`$138D`, `$13C1`, `$13F5`, `$140F`) names the variables.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$04F8`-`$04F9` | Score, kept in hundreds (the last two zeros on screen are fixed) | packed decimal, low pair first |
| `$0F36`-`$0F37` | High score: the top entry of the seven-line table at `$0F36`, also in hundreds | packed decimal, high pair first |
| `$0500` | Men. `1` is the last one | byte, printed as two hex digits |
| `$04FF` | Grenades | packed decimal |
| `$0403` | Map row at the top of the screen, `0` at the gate | byte |
| `$04EF` | Soldiers still to come out of the gate: `20` at the start of each life | byte |
| `$04F4` | Gate soldiers on screen, counted afresh every frame | byte |
| `$04F7` | `1` once the area is won and Super Joe runs to the gate by himself | byte |
| `$04F3` | Area counter (see above) | byte |
| `$0503` | `0` alive, `1` hit by something, `2` fallen into a trench or the river | byte |
| `$0504` | How often soldiers shoot: a mask of `$3F`, `$1F` or `$0F` on a per-soldier counter | byte |

The score routine at `$136D` adds the value in A to `$04F8` in decimal mode. On a carry it adds one to `$04F9` and then runs `INC $0500`: one more man for every 10,000 points (confirmed: 9,000 plus an area bonus gave 10,400 and six men). Points per kill come from a table at `$256D` indexed by object type, in hundreds: 3 for a soldier, 2 for a soldier in a trench, 5 for a mortar crew, a bazooka man or a tower guard, 10 for a prisoner's guard, a bunker gun or half a lorry. The officer who runs out of the gate and the bonus for an area are both `$14`. They were surely meant to be 20, since the officer leaves a sprite that reads 2000, but `$14` added in decimal mode is 14: the game pays 1,400 (confirmed for the area bonus).

A grenade box (`$2A78`) gives three grenades and 1,000 points. A new man's grenades are raised to five if he has fewer (`$3EC1`).

Losing a man: `$090C` sees `$0503` set, plays the death for 80 frames and then runs `DEC $0500` at `$0996`. If that leaves zero the game is over; otherwise `$08C2` starts the next man.

`$0503` is set in two places only. `$100F` compares Super Joe with all eleven objects, and a hit from one whose type is marked in the table at `$1074` sets it to `1`. `$3C28` looks up the character under his feet in the area's table (`$17A9`, `$18A9`, `$1AA9`): bit 0 blocks the way, bit 1 puts him behind the scenery, and bit 2 kills, setting `$0503` to `2`. The 1st area has no such characters, the 2nd has its trenches and river, and the 3rd has the trenches beside its walls.

The end of an area: when `$0403` is `0`, each empty object slot has a 1 in 128 chance per frame of becoming a soldier at the gate, and each one takes one off `$04EF` (`$2CE1`). When `$04EF` and `$04F4` are both zero (`$3AAF`), `$3A4C` sets `$04F7`, opens the gate in the map, redraws the screen and walks Super Joe to x `$AF` and up to y `$5A`. The main loop at `$091C` sees y `$5A`, adds the bonus, shows the message screen, steps `$04F3` on and starts the next area at `$08B8`. While `$04F7` is set the main loop skips `$100F`, so nothing can hit him on the way.

`$0504` is set when a man starts, from `$3ED2` indexed by the low three bits of `$04F3`: `$3F` in the 1st area, `$1F` in the 2nd and `$0F` in the 3rd. A soldier shoots when his counter and this mask give zero, so the fire is twice as heavy in the 2nd area and four times in the 3rd. On the second time round all three areas use `$0F`. Because only three bits are looked at, the third round has the gentle values again. At the gate the mask is always `$3F`.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited men | `$0996` | `CE 00 05` → `AD 00 05` | `DEC $0500` becomes `LDA $0500`, which still sets the flags for the game-over test that follows |
| Invincibility | `$0919` | `20 0F 10` → `2C 0F 10` | `JSR $100F`, the check of Super Joe against every object, becomes a `BIT` that does nothing |
| Safe trenches and water | `$3C2A` | `29 04` → `29 00` | `AND #$04` on the character under his feet becomes `AND #$00`, so the deadly bit is never seen |
| Unlimited grenades | `$3926` | `E9 01` → `E9 00` | `SBC #$01` on `$04FF` becomes `SBC #$00` |
| Soldiers hold their fire | `$33D0` | `BD` → `60` | The routine that fires a soldier's rifle returns at once |
| | `$32ED` | `BD 12 04` → `4C 01 33` | The routine that throws a soldier's grenade jumps to its own "no free slot" exit |

`$33D0` is called from six places and `$32ED` from five. Between them they cover the foot soldiers, the motorcyclist, the tower guard and the soldiers at the gate. The mortar crew behind sandbags (`$2C46`) and the bazooka man (`$2754`) launch their shots themselves and are not stopped (read from the code, not tried).

### Evidence

Each pair of runs started from the same snapshot with the same input, and each pair was run twice with the same result. `.docs/re/cmd/verify.py` repeats them.

| Test | Without the patch | With it |
|---|---|---|
| Start of the 1st area, stand still 8 s | hit after 3.6 s, men `5` → `4` | hit, men `5` → `5` (`lives`); never hit, men `5` (`invincible`) |
| Space bar three times in 3 s | two grenades thrown, `05` → `03` | two thrown, `05` → `05` (`grenades`) |
| Start of the 3rd area, push up 5 s, object hits switched off in both | `$0503` = `2` at the trench, screen stops at row 144 | walks across, row 140 (`terrain`) |
| Start of the 1st area, stand still 14 s, men unlimited in both | 4 bullets and 2 grenades appear | none (`holdfire`) |
| The real trainer connected, all five on, 9 s | | men `5`, no hit; every switch reads On, and Off again afterwards |

Fields, written at the start of a run and read from the panel when the next man begins: score `34 12` shows `123400`, high score `56 78` shows `567800`, men `8` shows `07` after the death, grenades `42` shows `42`. `$0403` = `1` and a push up: row `0` and gate soldiers coming out after 3 s, against row 160 untouched. `$04EF` = `0`: Super Joe walks off at once, the message screen follows, and 12 s later the 2nd area is running with 1,400 on the score.

### Published POKEs

- `POKE 2454,173` (unlimited lives, listed by CheatCC) is the trainer's own patch at `$0996`. After a reset, `POKE 2454,173:SYS 2128` restarts the game with it in place: `$0850` is the game's entry point, and it survives a reset (confirmed).
- `POKE 2180,250`, listed in the same place as "cheat mode", changes the operand of `LDA #$A5` at `$0883`. That value is replaced at `$08B8` before play begins, and on this copy the POKE did nothing we could see.
- `POKE 2225,n` isn't published but is useful: it is the operand of `LDA #$05` at `$08B0`, which sets both the men and the grenades of a new game (confirmed with 9).

## Actions

- **Finish this area** writes `0` to `$0403` and then `0` to `$04EF`. The game does the rest: it opens the gate, redraws the screen there, walks Super Joe through, adds the bonus and starts the next area. The row is written first because the redraw uses it. It refuses on the title screen, while Super Joe is down (`$0503`), and once `$04F7` is set.
- **Go to the gate** writes `3` to `$0403`. The next step forward redraws the screen just short of the gate, with all twenty soldiers still to come. It first moves `$04E8`, the index into the area's list of fixed objects, on to the first entry at row 3 or beyond. The game uses an entry only when its row is exactly the one on screen (`$1BA9`), so without that the list would wait for ever at the row that was skipped, and the opening of the gate (row 1) and the officer (row 0) would never happen.
- **Refill grenades** writes `$99` to `$04FF` and the two digits to the panel at `$E359`.
- **Nine men** writes `9` to `$0500` and the two digits to the panel at `$E361`.

The buttons know a game is under way by the word SCORE at `$E348`. The title screen, the message screens and the score table clear that row.

## Signatures

| Address | Code |
|---|---|
| `$136D` | Add points to `$04F8` in decimal mode |
| `$099C` | After a man is lost: carry on, or compare the score with the table at `$0F36` |
| `$38D7` | Throw a grenade when there is one and `$DC01` reads `$EF` |
| `$3E2C` | Pick the checkpoint table for the area in `$04F3` |

All four are the same in dumps of the title screen and of the start of each area.
