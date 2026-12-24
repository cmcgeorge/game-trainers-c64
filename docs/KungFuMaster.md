# Kung-Fu Master

Image examined: `KUFU!FAC.D64` (FAC Systems release of the Data East / US Gold 1985 port), SHA-256 `dacf2f9f…`. One compressed file (`KUNG FU! /FAC`). Once unpacked, the game stays in RAM from `$0400` to `$FFFE` with the KERNAL and BASIC ROMs banked out (`$01 = $35`).

Everything below was read from the code and confirmed in the running game.

## How the variables were found

Screen memory is at `$4400`. The top status panel prints `SCORE`, `PLAYER` and `ENEMY` energy bars, `TIME`, `1UP` lives and the stage floor. Searching code for references to the status rows led to the decimal printer at `$AC92` and the HUD updater at `$AC2A`–`$ADE0`, which reads the variables in the `$052B`–`$056B` block.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$052B`, `$052C` | Stage timer (starts at `2000`, counts down to `0000`) | packed decimal, low pair first |
| `$052D`-`$052F` | Player 1 score | packed decimal, low pair first |
| `$0532`-`$0534` | Player 2 score | packed decimal, low pair first |
| `$053B`-`$053D` | High score | packed decimal, low pair first |
| `$0542` | Active floor (`1`-`5`) | byte |
| `$0543`, `$0544` | Player 1's and player 2's floor, which `$83FB` copies to `$0542` when a life starts (`1`-`5`) | byte |
| `$0545` | Thomas's energy (`16` is a full bar; the bar painter at `$ADD2` accepts up to `36`) | byte |
| `$0546`-`$054A` | Entity energy slots (`$0545,X` for `X = 1..5`) | bytes |
| `$0551` | Player 1 remaining lives (starts at `2`) | byte |
| `$0554` | Active boss entity slot (`1`-`5`, or `$FF` when no boss is fighting) | byte |
| `$0562` | Game mode: `0` paused, `1` attract demo, `2` options menu, `3` playing | byte |
| `$056B` | Difficulty level (`1`-`5`), which is also the starting floor: a new game copies it to `$0543` and `$0544` (`$858F`) | byte |

One quirk of the stage timer: `$AC58` loads the high byte `$052C` and tests `BPL $AC65` so that a borrow below `0000` (which wraps `$052C` to `$99`) is caught and clamped to zero. Any value of `8000` or higher sets bit 7 of `$052C` and is immediately zeroed by that check, so the maximum valid timer value is `7999`.

## Starting a game

Any key during the demonstration opens the options screen (mode `2`). Return accepts one player (Space changes it), the difficulty is typed as a digit from 1 to 5 and Return, and Return on "Start Game" begins. Started at difficulty 3, the game began on floor 3. The screen also lists F1 (quit to the demonstration), F5 (sound) and F7 (pause), and Space switches between punches and kicks during play.

`$855D` gives player 1 two spare lives (`LDA #$02`). The published `POKE 34142,n` changes that `2` at `$855E`. Tried from the options screen: with 2 a death left 1, with 99 it left 98 and with 128 it left 127.

## Floor select

The trainer's floor buttons write the floor to both `$0542` and `$0543`. The floor being played doesn't change at once; the next life starts on the new one, because `$83FB` loads `$0542` from `$0543`. Set to floor 2 with the clock nearly out, Thomas came back facing right at the far end of floor 2, with 2F lit on the panel; without it he came back on floor 1. Climbing the stairs instead runs `$B28A`, which adds one to both.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited lives | `$B02C` | `DE 51 05` → `EA EA EA` | `DEC $0551,X` when Thomas dies |
| Unlimited energy | `$AFEF` | `E5 02` → `EA EA` | `SBC $02` inside `$AFE5` before storing the new energy in `$0545` |
| Freeze the stage clock | `$AC3B` | `E9 01` → `E9 00` | `SBC #$01` in the `SED` decimal countdown at `$AC33` |
| One-hit kills (enemies) | `$98C7` | `DE 45 05` → `A9 00 EA` | `DEC $0545,X` when a punch or kick lands on a regular enemy |
| One-hit kills (bosses) | `$B137` | `DE 45 05` → `A9 00 EA` | `DEC $0545,X` when a hit lands on the floor boss |

Notice that `$98CA` and `$B13A` both follow `DEC $0545,X` with `BEQ` to the enemy/boss death handler (`LDA $0545,X` is not reloaded). Replacing `DEC $0545,X` (`DE 45 05`) with `LDA #$00; NOP` (`A9 00 EA`) sets the `Z` flag immediately so the `BEQ` is always taken on the first blow.

### Evidence

Both runs started from the same Floor 1 state with a gripper walking into Thomas.

| Test | Without the patches | With them |
|---|---|---|
| 4 seconds in Floor 1 with an enemy grabbing Thomas | Timer `1982` → `1940`, energy `16` → `13` | Timer `2000` → `2000`, energy `36` → `36` |
| Kick a knife thrower or floor boss once | Takes multiple hits to defeat | Dies on the first hit |
