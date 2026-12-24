# Kane (Mastertronic, 1986)

Image examined: `Kane.d64`, SHA-256 `2810f8ad…`. One compressed file, `kane (aci)`. Once unpacked, the game's code stays in RAM at `$0800`-`$3FFF` and `$8800` upwards for the whole game. Only the graphics at `$4000`-`$87FF` are replaced from stage to stage, so every address below holds in every stage.

Load it at normal speed. With VICE's autostart warp on, the unpacker's interrupt handler at `$1F4C` is installed before the CIA timer interrupt is switched off. The timer interrupt is never acknowledged, the machine loops in the interrupt handler, and the screen stays on `READY.` with a black border.

Everything below was read from the code and confirmed in the running game.

## How the game is laid out

A round is four stages: a bird hunt, a ride, a gunfight in town and a chase beside a train. There are three rounds and then an ending.

| `$907B` | Scene |
|---|---|
| `0` | Gunfight in town |
| `1` | Bird hunt, then the ride |
| `2` | Train chase |
| `3` | Ending ("So war with the Wagari Indians was finally ended…") |
| `4` | Game over and the score table |

`$0C5B` starts the scene that `$907B` names, from a table of six-byte entries at `$907C`. The round is `$8FA2` (0-2). When the train chase is finished, `$2271` either increases the round and goes back to scene 1, or in round 2 goes to scene 3.

## How the variables were found

The panel is ordinary text at `$0400`, rows 19 to 23, under a bitmap picture. Store watchpoints on the panel led to two routines: `$1E87` draws a row of markers from a packed-decimal count, and `$1E31` draws the arrow or bullet row. The callers name the variables. The score is printed by `$3B92`, which first counts pending points from `$8FA4` into the score.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$8FA8`-`$8FAB` | Score | packed decimal, low pair first |
| `$8FA4`-`$8FA7` | Points earned but not yet counted into the score | packed decimal, low pair first |
| `$8FAC` | Lives (the badges) | byte |
| `$8FB0` | Arrows in the bird hunt, bullets in the gunfight | packed decimal |
| `$8FB1` | Birds that got home | packed decimal |
| `$8FB2` | Birds shot | packed decimal |
| `$8FA3` | Birds needed per life: 3, 4 or 5 by round | byte |
| `$8FA2` | Round, 0-2 | byte |
| `$47`, `$48` | Ride clock, seconds then minutes | packed decimal |
| `$0EC0`, `$0EC1` | Distance ridden, hundredths then miles. The ride ends at 4.00 | packed decimal |
| `$9137` | Bad guys shot in the gunfight | packed decimal |
| `$41` | Bad guys left | packed decimal |

Lives work differently from most games. `$11DC` sets lives, birds shot and birds home to zero at the start of every bird hunt. After each bird is shot, `$1C6A` divides birds shot by `$8FA3` and stores the answer as the new number of lives, so lives set by hand last only until the next bird. Each bird also gives an arrow back, up to 10. The hunt ends when the arrows run out or when 39 birds have got home (`$1AEF`). With no lives at that point the game is over.

`$3B92` returns at once when there are no pending points, so a changed score is shown the next time points are earned. The badges are drawn by `$1DCE` only when a life is won or lost.

The ride clock ticks once every 50 frames (`$28B2`). When it reaches 0:00, `$2382` takes a life and restarts the ride. Reaching 4.00 miles adds a bonus for the time left and goes to the gunfight. The gunfight is won when `$9137` reaches 12 (`$37D8`).

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited lives | `$8BF8` | `CE AC 8F` → `AD AC 8F` | `DEC $8FAC` when Kane is shot in the gunfight |
| | `$2382` | the same | when the ride clock runs out |
| | `$23E6` | the same | when Kane falls from his horse on the ride |
| | `$22EE` | the same | when Kane falls during the train chase |
| Unlimited arrows and bullets | `$19EE` | `E9 01` → `E9 00` | `SBC #$01` on the arrows, in decimal mode |
| | `$36AB` | the same | the same on the bullets |
| Stop the ride clock | `$28C0` | `E9 01` → `E9 00` | `SBC #$01` on the seconds. The carry stays set, so the minutes don't change either |

Each `DEC $8FAC` is followed by a test of the result: `BNE`, `BEQ` after `PHP`/`PLP`, or a fresh `LDA $8FAC`. `LDA $8FAC` sets the same flags from the unchanged number, so the game carries on as if a life had been lost and found to be the last but one.

### Evidence

Each pair of runs started from the same snapshot with the same input.

| Test | Without the patch | With it |
|---|---|---|
| Gunfight, 30 s, no input | lives 3 → 0, game over | 3 → 3 |
| Train chase, 25 s, no input | lives 2 → 1 | 2 → 2 |
| Ride with 0:03 on the clock, 6 s | lives 3 → 2 | 3 → 3 |
| Ride, holding right for 25 s, so the horse runs into everything | lives 3 → 0, game over | 3 → 3 |
| Gunfight, fire 4 times | bullets 6 → 4 | 6 → 6 |
| Bird hunt, fire 4 times | arrows 10 → 8 | 10 → 10 |
| Ride, 10 s | clock 1:40 → 1:29 | 1:40 → 1:40 |
| Trainer connected, all cheats on, gunfight 30 s | | lives 9 → 9 |

## Actions

- **One bad guy left** writes 11 to `$9137` and 1 to `$41`, so the next bad guy shot wins the gunfight. Checked by running the game's own kill handler at `$37B4` once: with the action the game moved to the train chase, without it the count went to 1. It refuses unless `$907B` is 0 and the panel at `$0748` says "Bad".
- **Finish the ride** writes 3.99 miles to `$0EC0`. Holding right for five seconds then reached the gunfight; without it the horse covered 0.15 miles. It refuses unless `$907B` is 1 and the panel at `$06B3` says "Time".
- **Nine lives** and **Refill** write `$8FAC` and `$8FB0`.

## What the strategy guide relies on

[Kane_Guide.pdf](Kane_Guide.pdf) gives these rules without addresses. This is where each was read. None changes the trainer.

| Rule in the guide | Where |
|---|---|
| The arrow flies in equal steps to where the sight was when fire was pressed | `$1950`, `$1A00`; steps in `$8FB5`, `$8FB6` |
| The hunt ends at no arrows or 39 birds home, and the game with it if there are no lives | `$1B06`, `$1AF2`, `$1AF6` |
| Birds shot stop counting at 30. The panel draws at most 9 badges | `$1C3B`, `$1C86` |
| A bird that lands gives its arrow back, up to 10 | `$1C2B`, `$1C95` |
| Points: a bird, 300 for each life at the end, a gunman, catching the train | `$1BFD`, `$1B29`, `$37C2`, `$2220` |
| One arrow can hit two birds. The arrow is held still while a bird falls (`$11CE`-`$11D0` not zero), and a bird counts as hit when its sprite and the arrow's are both in the VIC's collision register | `$1B5C`, `$1BD6`; `$D01E` copied to `$1027` |
| Horse's speed `-3` to `3`, one gear every 15 ticks | `$101F`, `$1023`, `$2AC5`-`$2BCF` |
| No jump at speed 0; in the first gear only once `$1023` is below 9; at once in gears 2 and 3 | `$2B18`, `$2B25`, `$1024` |
| Time bonus at 4.00 miles: 15, 20 or 25 points, counted X times. With minutes left, X is the seconds (packed decimal read as binary) plus `$50`. With none, the code skips that sum and X is the 0 left in `$10`, which the loop counts as 256 | `$233E`, `$2345`-`$236B`. Measured in round 1: 1:19 paid 1,768, 1:03 paid 1,406, 0:58 and 0:19 both paid 4,001 |
| F1 on the ride starts it again | Measured: clock 0:14 → 2:00, distance 2.50 → 0.00, lives unchanged |
| A gunman's shot counts only while Kane stands still or fires | Measured: 90 s of walking left and right cost no lives, standing still cost 9 |
| The revolver is refilled at the right edge (X = `$0180`). The left edge (X = `$0010`) only stops Kane | `$38B0`-`$38E4`; `$386B`, `$3877`. Measured at the right edge: 2 bullets → 6 |
| Carriages to pass (3, 7, 17) in `$3D`. Only speed `-3` gains on the train | `$2001`-`$202E`, `$209A`, `$20F8` |
| The course starts again at 3.99 miles when the chase reaches 0.00 | `$2109`, `$81A0` |
| The course is 5 rows of 400 characters. Only the bottom row, `$8650`-`$87DF`, holds obstacles: characters 111-112 scrub, 113-114 boulder, 115-116 stump | `$8010`-`$87DF`, copied to the screen by `$3017`; collision at `$29C4` |

The guide's POKEs, published by gamesexplained, are the variables above in decimal: 36780 is `$8FAC`, 36784 is `$8FB0`, 71 and 72 are `$47` and `$48`, and 36770 is `$8FA2`. A test of its `POKE 61,1` (one carriage to pass) decided nothing, so the guide leaves it out.

## Signatures

| Address | Code |
|---|---|
| `$1E65` | Add points to the pending score |
| `$1E87` | Draw a row of markers |
| `$0C5B` | Start the scene in `$907B` |
| `$8C2F` | Game over when the last life has gone |

The pending-score routine at `$3B92` would also do, but a second copy of it sits at `$83B5`.
