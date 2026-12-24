# River Raid (Activision, 1984)

Designed by Carol Shaw for the Atari 2600 in 1982. The Commodore 64 version follows her Atari 5200 and 800 versions, with tanks, balloons and helicopters that shoot; C64-Wiki credits the conversion to Micro Projects Engineering. Image examined: `RIVERRAI.D64`, SHA-256 `1c8a5754…`, Remember's release number 84, `River Raid +5 & Highscore-Saver` by Dodger, made from the Firebird re-release.

The game is a cartridge-style program at `$8000`-`$AFFF` (the `CBM80` mark is at `$8004`), which this release runs from RAM, so it can be patched. Remember's own code stays at `$1000`-`$17FF` and `$C200`.

The release opens with an intro (Space), the Firebird and Activision title picture (Space), three pages of instructions (Space for the next, RUN/STOP to go on) and then a menu of five cheats. The cursor keys move, Return changes an answer between yes and no, and Return on `START THE GAME` starts. The game's code is already in memory while that menu is up; the trainer waits for the game itself (see Signatures).

Everything below was read from the code and confirmed in the running game unless it says otherwise.

## How the variables were found

The status panel is kept as three rows of characters at `$0500`-`$0577` and copied to the screen every frame (`$921B`). The routine that prints into it (`$92F7`) names the score at `$73`-`$75` and the bridge number at `$71`-`$72`. Starting the game once with each of Remember's cheats and comparing the code gave the reserve of jets (`$7A`), the fuel (`$6B`) and the collision code (`$9AEB`).

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$86` | State of play: `$FF` no game (title, options, demonstration, game over); `0` flying; `$31` a jet waits for the joystick; other values count down one a frame between jets | byte |
| `$7A` | Jets in reserve, `0`-`9` | byte |
| `$6B`, `$6C` | Fuel and its fraction. `$6B` is what the gauge shows, `255` full | bytes |
| `$73`-`$75` | Score in tens: the last `0` on the panel is fixed | packed decimal, high pair first |
| `$71`-`$72` | Bridge number as shown | packed decimal, high pair first |
| `$70` | River section, `1`-`80`: what the river generator and the enemy go by | byte |
| `$76`-`$79` | The generator's state at the start of the section | bytes |
| `$7B`-`$85` | The waiting player's copy of `$70`-`$7A`, in the same order (so `$7E`-`$80` score, `$85` jets) | |
| `$87` | Player flying, `0` or `1` | byte |
| `$09` | Game number less one, `0`-`7`. Odd values are the two-player games | byte |
| `$67` | The jet's position across the screen, in double pixels | byte |
| `$69` | Speed: `$40` slow, `$80` normal, `$FE` fast | byte |
| `$05A5` | Crash flag, set by the collision code and acted on in the next frame | byte |
| `$90`-`$9B` | What each of twelve objects is: `0`/`1` nothing, `2`-`5` explosion, `7` jet, `8`/`9` helicopter, `10`/`11` helicopter that shoots, `12` balloon, `13` ship, `14` bridge, `15` fuel depot | bytes |
| `$0A`-`$15`, `$A8`-`$B3` | Their positions down and across the screen | bytes |
| `$0596`-`$05A1` | Steps left in each explosion | bytes |
| `$054D` | The digit beside `PLANES` in the panel text (`$C0` is `0`) | character |
| `$0600`-`$060F` | High scores for the four starting bridges, three bytes each like the score, with a checksum at `$0610` | |
| `$33` | Pause: `0` running | byte |
| `$0701` | `0` on a PAL machine, `1` on NTSC | byte |

In a two-player game `$9181` swaps `$70`-`$7A` with `$7B`-`$85` at every change of turn, so the first block always belongs to whoever is flying.

**Starting and losing jets.** F1 loads `$86` with `$80` and a crash with `$FE`. It then falls by one a frame. At `$7F` the players change over in a two-player game, if the other one has jets left. At `$32` a jet is taken from the reserve (`$8590`: `LDY $7A; DEY; STY $7A`) and the panel digit is redrawn. At `$31` the game waits for the joystick. A game starts with `4` in `$7A`, so the panel shows `3` once the first jet is out. If `$7A` is `0` when a new jet is wanted, the game is over.

**Fuel.** Every frame `$8652` takes `$20` from `$6C` (`$27` when `$0701` is odd) and, on a borrow, one from `$6B`: about 41 seconds from full on a PAL machine, whatever the speed. A borrow with `$6B` at `0` brings the jet down. Flying over a depot adds `3` to `$6B` each frame (`$9B26`), so a slow pass takes more: from `100`, one depot gave `152` at full speed, `175` at normal speed and `243` at the slowest. The warning sounds below `64`. The gauge's pointer is sprite 0, moved to `$80 + ($6B / 8) * 2` for the panel's part of the screen (`$883E`).

**Score.** `$92A4` runs every frame. It adds the entry of the table at `$A125` chosen by `$057D`, which the collision code sets to the type of the object a missile hit, and prints the score. The table holds 100 for a jet, 60 for a helicopter, 150 for one that shoots, 60 for a balloon, 30 for a ship, 500 for a bridge, 80 for a fuel depot and 750 for a bridge with the tank on it. Every time the ten-thousands digit changes, a jet is added, up to `9`. When the score would pass 9,999,990 the code sets it to that, empties the reserve and sets the crash flag, which ends the game (confirmed).

**The river.** `$90C8` loads the generator's seed for the chosen game from the table at `$A0C5`, with nothing random added, so a given starting bridge always produces the same river: two games started at different moments had the same objects at the first three bridges. A section is 1,024 lines of scrolling and ends at a bridge. `$909C` steps `$70` when the generator starts a new section; past `80` it alternates between `79` and `80`. The section number sets how often a fuel depot is placed (`$94F0`, thinning out until section 46), when balloons (section 3) and jets (section 5) may be placed (`$9512`), when tanks start coming to the bank to fire (section 7, `$96F2`), when a helicopter may be one that shoots (section 13, one at a time, `$9619`), and whether the enemy moves at all (`$8E8F`: not in section 1). In a run straight up the river the first balloon came before bridge 2, the first jet before bridge 5, the first shell before bridge 7 and the first shooting helicopter before bridge 13.

**Collisions** (`$9AEB`, once a frame, only while the jet has one of its three flying shapes). An object the jet touches is looked up in `$90`: a fuel depot refuels, a bridge (`$9B47`) sets the crash flag and is destroyed and counted as if shot, an enemy craft (`$9B4D`) is blown up and sets the flag. Then land (`$9B68`, sprite 2 against the background), a tank's shell (`$9B79`, sprite 4) and a helicopter's shot (`$9C5C`, sprite 3) set it. `$862D` in the main loop sees the flag and calls the routine that ends the flight (`$9250`).

**Function keys** are read only while no jet is flying (`$868D`). F1 restarts; any other function key steps the game number.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited jets | `$8592` | `88` → `EA` | `DEY` between `LDY $7A` and `STY $7A` becomes `NOP` |
| Unlimited fuel | `$866E` | `C6 6B` → `24 6B` | `DEC $6B` becomes `BIT $6B` |
| Fly through enemy craft | `$9B4F` | `90 17 A5` → `4C 68 9B` | `BCC $9B68` after `CMP #$07` becomes `JMP $9B68`, past the code that blows the craft up and sets the flag |
| Fly through bridges | `$9B47` | `8D A5 05 4C 75 9A` → `A9 00 8D A5 05 EA` | `STA $05A5; JMP $9A75` becomes `LDA #$00; STA $05A5; NOP`, and the zero then fails the test for an enemy |
| Fly over the river banks | `$9B70` | `8D A5 05` → `2C A5 05` | `STA $05A5` becomes `BIT $05A5` |
| Nothing destroys the jet | `$8642` | `F0 04 A9` → `4C 52 86` | After the flag has been cleared, `BEQ $8648` becomes `JMP $8652`, back to the code that runs when there was no crash |

All but *Fly over the river banks* use Remember's bytes, so the trainer and the release's menu agree on what is on. The sixth is the trainer's own.

With *Nothing destroys the jet* the collision code still runs: a craft or a bridge the jet touches is destroyed, and the bridge counts, but nothing is scored. With *Fly through bridges* a bridge isn't destroyed or counted, and after a crash further on the next jet started back before that bridge.

When any of its cheats is on, Remember also turns the `JSR $FFD8` at `$1631` into a `BIT`, which stops its high-score saver from writing to the disk. The trainer leaves that alone, so scores made with the trainer's switches can still be saved.

### Evidence

`.docs/re/river/verify.py` runs these. Each pair started from the same snapshot with the same input and was run twice with the same result. Which collision fired was counted with checkpoints that don't stop the emulation.

| Test | Without the patch | With it |
|---|---|---|
| Fly straight on from take-off, 9 s | hits an enemy craft; jets `3` → `2` | same crash; jets stay `3` (`planes`) |
| Fuel set to `1`, 2.5 s | out of fuel, jet lost | fuel stays `1`, still flying (`fuel`) |
| Fly straight on from take-off, 4.5 s | hits an enemy craft at 3.0 s | no collision, still flying (`enemies`); the craft blows up and the jet flies on (`everything`) |
| Fly into bridge 1 without firing, 4 s | crash; bridge number `1` → `2` | passes in 27 frames, bridge number stays `1` (`bridges`); the bridge blows up, number `2`, still flying (`everything`) |
| Hold left for 3 s | hits the bank at 1.1 s | flies on over land (`banks`, `everything`) |

| Value written | What the game did |
|---|---|
| Fuel `64` | The gauge's pointer moved from F to a quarter |
| Score bytes `12 34 56` | The panel showed `1234560` |
| Bridge bytes `01 23` | The panel showed `123` |
| Jets `7`, then one crash | The panel showed `6` |
| Section `60` | Jets, balloons and shooting helicopters appeared at once; none in the same 14 s without it |
| Waiting player's score and jets, then player 1 crashed | They became the flying player's, and player 1's became the waiting player's |
| Score 9,990, one depot and one ship shot | Score 10,100 and jets `3` → `4`; with `9` jets the count stayed `9` |
| Score bytes `99 99 99`, one ship shot | Game over at once, with the reserve emptied |

## Actions

- **Refuel** writes `$FF` to `$6C` and `$6B`.
- **Nine jets in reserve** writes `9` to `$7A` and the character `$C9` to `$054D`, because the game redraws that digit only when the count changes. It needs a game in progress (`$86` not `$FF`): F1 sets the reserve itself.
- **Clear the river** gives every object of type `7` to `13` the explosion the game gives one hit by a missile: `6` in its entry of `$0596`, then `2` in its entry of `$90`. `$8E56` animates it and removes the object. The score index isn't set, so nothing is scored. The game moves the whole table along by one slot as objects scroll down, so the type is read again immediately before each pair of writes.

## Signatures

| Address | Code |
|---|---|
| `$92A9` | Add the points for the object just hit to the score at `$73`-`$75` |
| `$8652` | Burn fuel: subtract `$20` or `$27` from `$6C` |
| `$9181` | Swap the two players' blocks in a two-player game |
| `$0500` | Not code: the twelve characters of `GAME BRIDGE` in the panel text, which the game copies there from `$AC7B` when it starts |

The fourth is there because the game's code is already in memory while Remember's menu is on screen, and at that point `$0500` is part of the menu's text. With it, the trainer connects when the title screen appears and lets go while the high-score saver has the screen.

## Not offered

- A patch against tank shells and helicopter shots alone would be `EA EA EA` at `$9B90` and at `$9C6D`. It wasn't tested.
- The high scores. A change would have to recalculate the checksum at `$0610`.
- A jump to a chosen bridge. The river is generated as you go, and the seeds exist only for bridges 1, 5, 20 and 50, which the game's own options already offer.
