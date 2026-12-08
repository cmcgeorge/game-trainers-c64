# Karateka (Brøderbund, 1984)

By Jordan Mechner, adapted for the Commodore 64 by Robert Cook. Image examined: `Karateka.d64`, SHA-256 `ed7a8157…`, the Remember release `karateka+3 /rem`. The main file brings in the game, and the parts of the palace load from `k1` to `k5` as you reach them.

The release asks three questions before the game starts: unlimited energy and eagles can't kill you, the opponent's energy can't rebuild, and you can't die when the door hits you. Answer N and leave them to the trainer, or Y and the trainer shows them as on. Its loader applies the answers after each level loads (`$0E36`); the flags are `$C6C8`, `$C6C9` and `$C6CA`.

Everything below was read from the code and confirmed in the running game.

## Memory

The code at `$0800`-`$11FF` and `$7000`-`$7FFF` stays put. Each level brings its own code into `$A000`-`$BFFF`, so an address there means something else on the next level. `$C206` is the level: 1 outside, 2 the palace hall with the gate, 3 the rooms beyond it.

## How the variables were found

The arrows are drawn into the bitmap, so scanning memory for the number of arrows on screen found nothing at first; a byte that drops at the same moment as the arrows did: `$B6`. Its users are the arrow painter at `$0B61`, which draws `$B6` arrows, and the routines around it.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$B6` | Your energy (red arrows) | byte |
| `$B7` | The opponent's energy (blue arrows) | byte |
| `$B0` | Your maximum | byte |
| `$B1` | The opponent's maximum | byte |
| `$5D` | Non-zero while you're alive | byte |
| `$5E` | Non-zero while the opponent is alive | byte |
| `$40` | The kind of blow landing on you this frame. `$88` is the hawk, `$FF` is fatal | byte |
| `$C206` | Level | byte |

A blow on you goes through `$0BDC`: if you have arrows, it clears the recovery counter and takes one (`DEC $B6` at `$0BE4`), and at none it clears `$5D`. Blows on the opponent use `$0BED` the same way. The counters at `$0BFE` grow an arrow back every 30 frames for a fighter who hasn't been hit (`INC $B6` at `$0C27`, `INC $B7` at `$0C39`). They stop only when the energy equals the maximum, so energy set above the maximum keeps climbing. The painter clips at the screen edge, so that does no harm.

A fighter on no arrows who is still alive can't be finished: `$0BDC` and `$0BED` return at once when the energy is zero. The trainer keeps both energies at 1 or more for that reason.

Each new guard takes one from your maximum and adds one to his (`$B8DD` on level 1), so the two always add up to 28. Each level starts with its own pair: 14 and 14 outside, 12 and 16 in the palace hall, and 23 against 5 when the hawk attacks further in.

`$72BE` sends a blow of kind `$FF` to `$7131`, which clears `$B6` and `$5D`. That is how the hawk kills a player it catches standing.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited energy | `$0BE4` | `C6` → `A5` | `DEC $B6` becomes `LDA $B6` |
| | `$7131` | `A9` → `60` | The fatal-blow routine returns at once |
| Opponents can't recover | `$0C39` | `E6` → `A5` | `INC $B7` becomes `LDA $B7` |
| One-hit kills | `$0BF5` | `C6 B7` → `85 B7` | `DEC $B7` becomes `STA $B7` |
| The palace gate can't fall on you | `$B9B4` | `C9 22 B0 34 A9 00 85 5D` → `C9 22 B0 34 4C EC B9 5D` | Level 2 only |

The first, second and last are the bytes the Remember release writes for its three questions, so either can turn them off. Its first answer also writes `A5` to `$B9E2` and `$BAF9` in the palace; those only change how the arrows drain after the gate has already killed you, and the trainer leaves them alone.

One-hit kills: `$0BED` runs `LDA #$00; STA $5C; DEC $B7; BNE $0BFD; LDA #$00; STA $5E`. With `STA $B7` in place of `DEC $B7`, the opponent's energy becomes 0 and the zero flag is still set from `LDA #$00`, so the branch falls through to the line that kills him.

The gate: when you are under it, `$B9B4` checks your position, clears `$5D` and drops the gate. The patch jumps to `$B9EC`, where the game goes when you aren't under it. The gate site is checked byte for byte with the instructions on either side, so on the other levels, where different code sits at `$B9B4`, the trainer shows it as unknown and leaves it alone.

### Evidence

Each pair of runs started from the same snapshot with the same input.

| Test | Without the patch | With it |
|---|---|---|
| First guard, fighting stance, 8 s | energy 12 → 10 | 12 → 12 |
| Palace, hawk attacking, standing for 12 s | energy 11 → 0, dead | 11 → 10, alive |
| Opponent set to 5 arrows, 12 s | 5 → 6 | 5 → 5 |
| Ten punches at the first guard | guard 14 → 9 | guard dead at the first blow that landed |
| Palace, walking into the gate | dead under it | through to level 3 |
| Trainer connected, all cheats on, six punches | | guard dead, your energy not reduced |

## Signatures

| Address | Code |
|---|---|
| `$0BFE` | Count down to the next arrow growing back |
| `$0B65` | Draw the red arrows |
| `$7207` | Decide what a blow on you does |

All three are the same in every level and in the Remember release with its cheats on.

## Things that look like faults

- Further into the palace, a doorway can stop you until you kick in it (`$73E4` waits for a kick while you stand in the doorway).
