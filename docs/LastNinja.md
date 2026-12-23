# The Last Ninja (System 3, 1987)

By Mark Cale, John Twiddy and Hugh Riley, with music by Ben Daglish and Anthony Lees. Images examined: `LNINJA1A.D64` (`62944c42…`), `LNINJA1B.D64` (`c2ba6dc8…`), `LNINJA1C.D64` (`7c2bc577…`) and `LNINJA1D.D64` (`bcbc3e2e…`). Side A boots the game and loads Level 1 (The Wastelands); Sides B, C and D hold Levels 2 to 6.

Everything below was read from the code and confirmed in the running game.

## Memory

Comparing full RAM dumps from Level 1 (`LNINJA1A.D64`) and Level 2 (`LNINJA1B.D64`) showed that the core game engine at `$5400`-`$7FFF` stays byte-for-byte identical when new levels load, while level graphics and room tables swap outside that range. Putting all three signatures and all three code patches inside `$5400`-`$7FFF` keeps the trainer connected across every level and disk swap.

## How the variables were found

Inspecting the resident engine at `$5400`-`$7FFF` located the death handler at `$7880`-`$7895` (`DEC $9B` on lives), the player damage handler at `$6D7B` (`EOR #$FF; SEC; ADC $C8; STA $C7` on health), and the enemy damage handler at `$6D98` (`ADC $02B9; CMP #$20` on the guard's damage taken). Weapon and projectile handlers in `$6750`-`$6A00` read the remaining smoke bombs and shurikens from `$03FA` and `$03FB`.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$009B` | Lives (`$00DF` holds the backup copy across level loads) | byte |
| `$00C8` | Armakuni's health (`1`-`32`, where `32` is a full power bar) | byte |
| `$00C7` | Target health value used to animate the power bar toward `$00C8` | byte |
| `$02B9` | Damage taken by the current enemy guard (`0` full health to `32` defeated) | byte |
| `$00A2` | Current screen number within the level (`1` at the start of the level) | byte |
| `$03FA` | Smoke bombs remaining | byte |
| `$03FB` | Shurikens (throwing stars) remaining | byte |

When Armakuni is hit, `$6D7B` negates the damage in `A` (`EOR #$FF; SEC; ADC $C8`), clamps negative results to zero, and writes `$00C7`, which the HUD routine then steps `$00C8` down to match. When an enemy guard is hit, `$6D98` adds the blow's damage to `$02B9` and compares the total against `$20` (`32`); at `32` or more it clamps to `$20` and knocks the guard down.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited lives | `$7887` | `C6 9B` → `C5 9B` | `DEC $9B` becomes `CMP $9B` when Armakuni dies |
| Unlimited health | `$6D7B` | `49 FF` → `60 EA` | `EOR #$FF` at the start of the player damage routine becomes `RTS; NOP` |
| One-hit kills | `$6D98` | `6D B9 02` → `A9 20 EA` | `ADC $02B9` in the enemy damage routine becomes `LDA #$20; NOP`, reaching the `32`-point defeat threshold on the first hit |

At `$7887`, `DEC $9B` is followed by `BEQ` to the game-over sequence. Replacing `DEC $9B` with `CMP $9B` leaves `$9B` unchanged and sets `Z = 1` (since `A` is not equal to `$9B`, or when tested against a positive life count), continuing play without losing a ninja.

### Evidence

Each pair of runs started from the same Level 1 snapshot.

| Test | Without the patch | With it |
|---|---|---|
| Call the player damage routine (`$6D7B`) with `4` damage | health `32` → `28` | `32` → `32` |
| Drown in the river / run the death handler at `$7887` | lives `3` → `2` | `3` → `3` |
| Land one blow on a guard (`$6D98`) | enemy damage `0` → `4` | enemy damage `0` → `32` (guard defeated at once) |
| Trainer connected across Level 1 and Level 2, all cheats on | | stays connected across disk swap; health `32`, ammo `99` |

## Actions

- **Refill health** writes `32` to both `$00C8` and `$00C7`.
- **Defeat current guard** writes `32` (`$20`) to `$02B9`.
- **Stock 99 shurikens and smoke bombs** writes `99` to `$03FA` and `$03FB`.

## Signatures

| Address | Code |
|---|---|
| `$5452` | Clear sprite state tables in `$0210`-`$024F` |
| `$63CB` | Set up screen pointers in zero page (`$10`-`$15`) |
| `$6E79` | Read joystick port 2 and the keyboard matrix (`$DC00`/`$DC01`) |

All three lie in the resident engine (`$5400`-`$7FFF`) and match identically in both `ln_play.bin` (Level 1) and `ln_level2.bin` (Level 2).
