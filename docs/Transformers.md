# Transformers (Denton Designs / Ocean, 1985)

Image examined: `Transformers.d64`, SHA-256 `d856f088…`, one file `transformer/mr.z`. After Mr Z's message the game stays in memory for good: the code from `$8000` up is the same on the title screen, in play and after a game over, so the trainer connects as soon as the game is loaded. The release has no cheats of its own.

Everything below was read from the code and confirmed in the running game.

## How the variables were found

The status panel shows three bars (shields, firepower, strength), the name of the Autobot in play, the high score and the score. A byte that counts up once a second turned up at `$C8A7` while the robot was idle; the routine that prints it (`$90E9`) sits next to the one that moves each bar a step toward its real value (`$909B`, `$90AD`, `$90BF`). Writing a different value into each real value and looking at the screen tied each one to its bar.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$C8A2`-`$C8A5` | Score, seven digits (the top digit is masked off) | packed decimal, high pair first |
| `$C8A6`, `$C8A7`, `$C8A8` | Clock: minutes, seconds, 50ths of a second | packed decimal |
| `$8EF7` | Shields | byte |
| `$8EF1` | Firepower | byte |
| `$8EF4`, `$8EF5` | Strength, whole part then fraction | 16-bit, high byte first |
| `$8EF6`, `$8EF0`, `$8EF3` | What the three bars show, a step behind the real values | bytes |
| `$C868` | The Autobot in play, 0-4 | byte |
| `$C934`, `$C939`, `$C93E` | Each Autobot's full shields, firepower and strength, five bytes each | bytes |
| `$83C7` | Set when the game is over | byte |

Choosing an Autobot (`$BA26`) copies its three maxima from the tables into the bars, so every Autobot starts full. The tables hold 89, 89, 89, 64, 127 for shields, 64, 38, 13, 76, 102 for firepower and 64, 64, 26, 76, 127 for strength.

Shields only go down. `$8F7D` and `$8FB0` subtract a hit from a table chosen by `$C978`, and `$8FD6` keeps taking one at a time while strength is zero (37 to none in six seconds). When shields would go below zero they are set to 0 and the Autobot is destroyed (`$C903` = `$FF`).

Each shot passes `$A4E0`, which refuses it when firepower is zero, and `DEC $8EF1` at `$A539` uses one up. Strength rises while the Autobot stands still, up to its maximum, and falls while it moves (`$9057`; the movement data sets bit 7 of `$8F4A`).

The clock advances in `$902E`. Its limits are 30 minutes, 60 seconds and 50 frames (`$8F5C`). When the minutes reach 30, `$904B` sets `$83C7` to 1 and the game ends. `$93CB` runs once a minute and compares the minutes with a list at `$9450`; the trainer doesn't change that.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited shields | `$8F84` | `F9 63 8F` → `E9 00 EA` | `SBC $8F63,Y` (a hit of the first kind) |
| | `$8FB7` | `F9 6B 8F` → `E9 00 EA` | `SBC $8F6B,Y` (a hit of the second kind) |
| | `$8FDF` | `E9 01` → `E9 00` | `SBC #$01` while strength is zero |
| Unlimited firepower | `$A539` | `CE` → `AD` | `DEC $8EF1` becomes `LDA $8EF1` |
| Unlimited strength | `$9083` | `FD 4D 8F` → `E9 00 EA` | `SBC $8F4D,X` on the fraction while moving |
| No time limit | `$904B` | `A0 01 8C C7 83` → `A0 00 8C C7 83` | `LDY #$01; STY $83C7` stores 0 instead |

Every subtraction is preceded by `SEC`, so `SBC #$00` leaves the value alone and the carry set. The `BCS` that follows is then always taken, past the code that would destroy the Autobot or empty the strength bar. With no time limit the minutes still wrap to 0 at 30:00, as they always did, and the clock carries on from there.

### Evidence

Each pair of runs started from the same snapshot with the same input.

| Test | Without the patch | With it |
|---|---|---|
| Idle for 20 s while something hits the Autobot | shields 37 → 11 | 37 → 37 |
| Strength set to 0, 6 s | shields 37 → 0, destroyed | 37 → 37 |
| Eight shots | firepower 64 → 56 | 64 → 64 |
| Walking for 3 s | strength 64 → 61 | 64 → 64 |
| Clock set to 29:57, 8 s | game over, title screen | clock 0:05 and still playing |
| Trainer connected, all cheats on, 22 s of the above | | every bar full, clock wrapped to 0:19 |

## Signatures

| Address | Code |
|---|---|
| `$9014` | Add points to the score |
| `$90BF` | Move the shields bar toward the real value |
| `$BA26` | Fill the bars for a newly chosen Autobot |
| `$93CB` | Once a minute: check the clock against a list |
