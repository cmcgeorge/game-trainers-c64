# Karate Champ (Data East, 1985)

Converted for the Commodore 64 by Berkeley Softworks. Image examined: `KARATECH.D64`, SHA-256 `4d86626d…`, the Cyberpunx release (`Karate Champ +1`). Once unpacked, the game stays in RAM at `$4000`-`$BFFF`.

The Cyberpunx intro asks one question before starting: infinite time. It is a switch, changed with a joystick in port 2 rather than with Y or N. Leave it OFF for the trainer to handle, or turn it ON and the trainer shows "Stop the round clock" as on.

Everything below was read from the code and confirmed in the running game.

## Controls

Any key during the demonstration opens the option menu: White Player, Red Player, Matches and Computer Skill. Space changes the highlighted line and Return accepts it. In a fight, `F1` quits to the demonstration, `F5` turns the sound on or off and `F7` pauses.

A move needs fire **before** the direction. With the direction first, the game starts the plain movement (a somersault or a squat) and the blow never comes. This matters when posting keys from a script.

## How the variables were found

Comparing the clean dump against a dump with the Cyberpunx infinite-time option enabled isolated `$6810`, where the interrupt timer stores the BCD round clock into `$40BC`. Following the score printer at `$6666` and the point-award routine at `$5C32`-`$5CBA` identified the strided BCD score bytes at `$40E6`-`$40EB`, the half-point counters at `$40C2`-`$40C3`, and the round-win check at `$6480`.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$40E6`, `$40E8`, `$40EA` | White (Player 1) score, strided by 2 bytes; `$40E6` holds the hundreds and thousands digits | packed decimal |
| `$40E7`, `$40E9`, `$40EB` | Red (Player 2 or computer) score, strided by 2 bytes | packed decimal |
| `$40BC` | Round clock (`30` down to `0`) | packed decimal |
| `$40C2` | White half-points in the current round (`0`-`4`, where `4` is two full points) | byte |
| `$40C3` | Red half-points in the current round (`0`-`4`) | byte |
| `$40D5` | Matches won by White | byte |
| `$4094` | Stage / Dan, from `1`. The trainer accepts `1`-`12`; the manual describes nine settings | byte |

`$5C92` adds points to a fighter's score in decimal mode using `X = 0` for White and `X = 1` for Red: `ADC $40E6,X; STA $40E6,X`, then `$40E8,X` and `$40EA,X`. Because the three bytes are two addresses apart rather than contiguous, the trainer exposes the primary scoring byte at `$40E6` (`100` to `9,900` points) for White and `$40E7` for Red.

When a blow lands in `$5C32`, `$5C59` reads the move's half-point value (`1` for a half point, `2` for a full point) from `($02),Y` and adds it to `$40C2,X`, clamping at `4`. `$6480` checks `LDA $40C2,X; CMP #$04` and awards the round as soon as either fighter reaches 4 half-points.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Stop the round clock | `$6810` | `8D BC 40` → `AD BC 40` | `STA $40BC` becomes `LDA $40BC` |
| Opponent can't score | `$5CAD` | `E0 01 D0 08 BD B0 40 49 01 9D B0 40 60` → `E0 01 D0 07 68 68 4C 3F 5C EA EA 60 EA` | When `X = 1` (Red lands a hit), pops the return address to `$5C32` and jumps to `$5C3F` (miss) |
| One-hit round win | `$5C59` | `B1 02` → `A9 04` | `LDA ($02),Y` becomes `LDA #$04`, so any landed strike awards 4 half-points (two full points) |

In `$5C32`, a connected hit calls `JSR $5CAD` at `$5C42` before reading the point table or stopping the round for the referee's call. `$5CAD` starts with `CPX #$01; BNE …`. When `X = 1` (Red scoring on White), the replacement bytes run `PLA; PLA; JMP $5C3F`, discarding the return address into `$5C45` and continuing at `$5C3F` as if the blow had missed. When `X = 0` (White scoring on Red), the `BNE` branches straight to `RTS`.

### Evidence

Each pair of runs started from the same match snapshot.

| Test | Without the patch | With it |
|---|---|---|
| Match running for 6 s | clock `26` → `21` | `26` → `26` |
| Red landing a strike (`X = 1` in `$5C32`) | Red half-points `0` → `2`, round stops | Red half-points stay `0`, fight continues |
| White landing a low kick (`X = 0` in `$5C32`) | White half-points `0` → `1` | White half-points `0` → `4`, round won at once |
| Trainer connected, **Win current round** clicked | | White half-points set to `4`, Red to `0`, referee awards the round |

## Actions

- **Win current round** sets `$40C2` to `4` and `$40C3` to `0`.
- **Reset round clock to 30** sets `$40BC` to `30`.

## Signatures

| Address | Code |
|---|---|
| `$6666` | Print a BCD number to the scoreboard |
| `$5C92` | Add points to the strided BCD score at `$40E6,X`, `$40E8,X` and `$40EA,X` |
| `$6480` | Check whether `$40C2,X` has reached 4 half-points |
