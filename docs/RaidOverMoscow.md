# Raid Over Moscow (Access Software, 1984)

By Bruce Carver. Two releases were examined, and one set of addresses serves both:

- `Raid Over Moscow [REM].d64`, by Remember. One compressed file, with a trainer of its own. SHA-256 `0902428e…`
- `Raid Over Moscow [The Radiating Rader].d64`. Many separate files, loaded one after another. SHA-256 `d9e0d05d…`

At the title screen their memory from `$6000` to `$FCFF` differs in 24 bytes, none of them used by the trainer.

In the REM release, press Space to leave the intro and wait for `PRESS (/) TO START MAIN PROGRAM` to scroll in. Press `/`, and a few seconds later it asks four cheat questions. Answer N to leave them to the trainer, or Y and the trainer will show them as on.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$AA96`, `$AA97` | Score in hundreds | packed decimal, low pair first |
| `$A9E2` | Aircraft left, which are also the men in the two Moscow stages | byte |
| `$A9E1` | Aircraft out of the hangar (white on the panel) | byte |
| `$AA7A` | Discs, from 10 | byte |
| `$A9DD`, `$A9DE` | Time limit, minutes then seconds | packed decimal |
| `$A9D5` | Difficulty: 0 beginner, 1 advanced, 2 suicidal | byte |
| `$A9D0` | 1 map, 2 low-level flight, 3 missile silo. Not kept up to date in the other stages | byte |
| `$AA14`, `$AA24` | Altitude and heading (0-23) in the hangar | bytes |

The time left isn't stored. It is the limit minus the CIA chip's hardware clock (`$DC08`-`$DC0A`), so scanning memory for the number on the screen finds nothing.

Most text is stored with 4 added to each letter and the top bit set, so a search for plain text finds very little. `EXPERXE`, for example, is ATLANTA.

## Patches

| Cheat | Address | From → to | Where |
|---|---|---|---|
| Aircraft and men | `$2C3C` | `CE E2 A9` → `AD E2 A9` | Hangar crash |
| | `$704D` | the same | Defence centre |
| | `$9425`, `$14CA` | the same | The other stages. Which site serves which wasn't traced |
| Squadron | `$9C53` | `CE E1 A9` → `AD E1 A9` | Shot down |
| Discs | `$7663`, `$79D5` | `CE 7A AA` → `AD 7A AA` | Reactor room |
| Countdown | `$2248`, `$2250`, `$7CA8` | `SBC $DC0x` → `NOP`, `SBC #0` | Seconds, minutes, tenths |
| Hangar | `$2AC2` | `4C 26 9B` → `60 EA EA` | Every collision test ends here |

All but the hangar patch are the same changes the REM trainer makes. It changes one more place, `$7CAE`, to call a routine that exists only in that release. The countdown stops without it.

### Evidence

The same test ran on both releases, at triple speed, using the trainer's own buttons.

| Stage | Without the patches | With them |
|---|---|---|
| Low-level flight, 32 s | 9 aircraft, 4 launched → 6 and 1 | 9 and 4 |
| Missile silo, 18 s | 9 and 4 → 8 and 3 | 9 and 4 |
| Defence centre, 42 s | 9 men → 6 | 9 |
| Reactor room, 36 s | 9 men, 10 discs → 8 and 6 | 9 and 10 |
| Fly into the hangar wall | 7 aircraft → 6 | No loss. The plane goes through and comes back on the other side |

## Stage shortcuts

The programmers left a way to jump between stages. On the map screen only, `$9EBF` reads the keyboard and compares it with four key pairs:

| Keys held | Value | Goes to |
|---|---|---|
| RUN/STOP and Q | `$C0` | `$6000`, missile silo |
| RUN/STOP and ← | `$82` | `$66BE`, defence centre |
| RUN/STOP and 1 | `$81` | `$722B`, reactor room |
| RUN/STOP and 2 | `$88` | `$A001`, victory scene |

The trainer's buttons use the same code. The five bytes that read the keyboard (`LDA $DC01`, `EOR #$FF`) are replaced for a moment by `LDA #value`, `STA $02C0`, which is also five bytes, and the game's own comparisons do the rest. Finding the value in `$02C0`, which is otherwise unused, proves that the jump was taken. The original bytes are put back whatever happens.

## Things that look like faults

- With no input for a minute, the game returns to its title screen (`$1936`). This happens with cheats on as well.
- Left at the title screen, the game starts a demonstration, and ignores the function keys until it ends.
- With a joystick in port 1, the fire button acts as the Space bar, because of how the C64 wires the two together.
