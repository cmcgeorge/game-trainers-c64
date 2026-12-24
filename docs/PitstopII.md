# Pitstop II (Epyx, 1984)

By Stephen H. Landrum with Dennis Caswell. Image examined: `PITSTOP2.T64`, SHA-256 `ca03f659…`, the Remember release `pitstop ii +4`. Once unpacked, the game stays in RAM from `$0400` to `$9FFF`.

The Remember release opens with an intro (Space), a page of instructions (Space reads on, RUN/STOP starts) and the title picture (Space). It then asks `[N]ormal or [T]rainer game`. The trainer asks four questions before the menu appears: unlimited fuel, tyres never burst, fuel tank can't explode, and no car collisions. Answer N and leave them to the trainer, or Y and the trainer shows them as on.

Everything below was read from the code and confirmed in the running game.

## How the variables were found

Comparing the clean race dump against a dump with the Remember cheats enabled revealed a block of helper routines installed by the release at `$0400`-`$042D` and the call sites that jump to them. Those routines index fuel at `$039A,X` and the four tyre-wear bytes at `$0380`-`$0387`, where `X = 0` is Driver 1 (top screen) and `X = 1` is Driver 2 or the computer car (bottom screen). Following the race setup routine at `$3344` and the lap-completion check identified the total lap count at `$0078` and the completed-lap counters at `$61EE`-`$61EF`.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$039A` | Driver 1 fuel (`0` empty to `72` full) | byte |
| `$039B` | Driver 2 / computer fuel (`0` to `72`) | byte |
| `$0380`, `$0382`, `$0384`, `$0386` | Driver 1 tyre wear: front-left, rear-left, front-right, rear-right (`0` fresh black to `6` worn yellow; `7` bursts the tyre) | bytes |
| `$0381`, `$0383`, `$0385`, `$0387` | Driver 2 tyre wear in the same order | bytes |
| `$61EE` | Laps completed by Driver 1 | byte |
| `$61EF` | Laps completed by Driver 2 | byte |
| `$0078` | Race length in laps (`3`, `6` or `9` once a race starts; holds `123` on the setup menu) | byte |

A burst tyre stops that car, and once both cars are out the game goes to the final standings. A car that bursts a tyre within reach of the pits rolls into them instead.

The fuel bar painter at `$46F7` loads `$039A,X`, clamps negative values to zero, and draws the gauge from `0` to `72` (`$48`). In the pit lane, refuelling past `72` triggers the tank explosion check at `$7BA5`, which zeroes the tank.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited fuel | `$4757` | `20 03 04` → `20 00 04` | Calls `$0400`, which skips `DEC $039A,X` when `X = 0` (Driver 1) |
| Tyres never wear or burst | `$4B0A` | `20 0F 04` → `20 07 04` | Cornering tyre wear skips Driver 1 and clamps wear below `7` |
| | `$3A58` | `20 16 04` → `20 13 04` | Kerb tyre wear skips Driver 1 |
| | `$3ACF` | `20 1D 04` → `20 1A 04` | Car-contact tyre wear skips Driver 1 |
| No fuel tank explosion in the pits | `$7BA5` | `20 27 04` → `20 21 04` | Caps fuel at `$48` (`72`) for Driver 1 instead of exploding |
| No car collisions | `$4A6F` | `A8` → `60` | `TAY` at the start of the collision check becomes `RTS` |
| | `$4D97` | `C6` → `60` | `DEC` at the start of the secondary collision handler becomes `RTS` |
| Freeze the race clock | `$38A6` | `DE F6 61` → `4C BB 38` | Jumps past the timer increment on `$61F6,X` |

The first four cheats use the Remember release's own entry points at `$0400`-`$0427`, which are in memory whether you chose the normal game or the trainer, and whether you answered Y or N. (Checked: after N for the normal game, `$0400`-`$0429` and `$4757` hold the same bytes as in a race started through the trainer.) Because the `$0400` stubs check `CPX #$00`, unlimited fuel and tyre protection apply only to Driver 1 and do not help the computer opponent.

### Evidence

Each pair of runs started from the same active race snapshot with Driver 1 accelerating along the track.

| Test | Without the patch | With it |
|---|---|---|
| Drive for 20 s at full throttle | fuel `72` → `66`, front-left wear `0` → `2`, clock advances | fuel `72` → `72`, wear `0` → `0`, clock frozen |
| Set tyre wear to `6` and hit the kerb | wear `6` → `7` (burst tyre) | wear stays `6` |
| Run into the computer car | spin-out and tyre damage | cars pass cleanly through each other |
| Trainer connected, **Full pit service** and **Advance Driver 1 to final lap** clicked | | fuel `72`, all four tyres `0`, lap set to `2` of `3` |

## Actions

- **Full pit service (fuel and tyres)** sets `$039A` to `72` and zeroes `$0380`, `$0382`, `$0384` and `$0386`.
- **Empty opponent's fuel** sets `$039B` to `0`.
- **Advance Driver 1 to final lap** reads the race length from `$0078` (refusing if a race has not started yet and `$0078` is outside `3`-`9`) and writes `total - 1` to `$61EE`.

## Signatures

| Address | Code |
|---|---|
| `$3344` | Store the selected lap count in `$0078` during race setup |
| `$46F7` | Read `$039A,X` and draw the fuel bar |
| `$96FC` | Pit crew dispatcher |
