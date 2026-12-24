# Ghostbusters (Activision, 1984)

Image examined: `Ghostbusters.d64`, SHA-256 `7e3bfc52…`. One 32 KB compressed file. Once loaded, the program stays in memory for the whole game.

Everything below was read from the code and then confirmed in the running game, unless marked *read only from code*.

## How the variables were found

The status message at `$3FB9` has gaps in it: `BACKPACK POWER AT XX% OF MAXIMUM... X EMPTY TRAPS... X MEN LEFT...`. The code that fills them in (`$71D2`) loads `$3E`, `$6B` and `$3D`, in that order. Writing 75, 7 and 3 there and pressing Space made the game print "75%", "7 EMPTY TRAPS" and "3 MEN LEFT".

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$3A` | Scene number, which picks the routine to run from the table at `$381A` | byte |
| `$3D` | Men left, 0-3. Two are needed to bust a ghost | byte |
| `$3E` | Backpack power, 0-99 | packed decimal |
| `$51`-`$53` | Starting balance | packed decimal, high pair first |
| `$57`-`$59` | Balance | packed decimal, high pair first |
| `$5A`, `$5B` | City's PK energy | packed decimal, **low** pair first |
| `$5C` | Car: 3 is the high-performance one. 0 to 2 are presumably the others, in the shop's order | byte |
| `$62` | Cargo used. Limits are 5, 9, 11 and 7, at `$AA9A` | byte |
| `$69` | Ghost bait. One purchase adds five | byte |
| `$6A`, `$6B` | Traps owned, traps empty | bytes |
| `$6C` | Ghosts in the laser confinement system, up to ten (*read only from code*) | byte |
| `$6D` | Equipment (below) | bits |
| `$C8`+n | State of building n. Bits 2 and 3 both set means haunted | byte |
| `$EA79` | Men still alive in the finale | byte |

| Bit of `$6D` | Item | Price |
|---|---|---|
| `$01` | PK energy detector | $400 |
| `$02` | Image intensifier | $800 |
| `$04` | Marshmallow sensor | $800 |
| `$08` | Ghost bait | $400 |
| `$20` | Ghost vacuum | $500 |
| `$40` | Laser confinement system | $8000 |

Each item was bought in the game's own shop and the change in `$6D` and the balance recorded. Traps ($600) have no bit, only the counters.

Scenes met: `$01`-`$11` introduction, shop and setup, `$12` city map, `$15` driving, `$18`-`$1A` placing the trap and the men, `$1B` streams on, `$1C`-`$1D` trap sprung and ghost escaping, `$1E`-`$21` ghost caught, `$29` finale at the temple, `$2A`-`$2C` the roof, `$31` final message.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Never miss a ghost | `$86F2` | `90 0A` → `EA EA` | Branch taken when the ghost is outside the trap's beam |
| Men can't be slimed | `$871C` | `C6 3D` → `EA EA` | `DEC $3D` when the ghost touches a man |
| Cross the streams | `$8615` | `C5 23 B0 45` → `38 EA B0 45` | Compare that decides whether the beams meet. `SEC` makes the "they don't" branch certain |
| Backpacks never drain | `$868E` | `E9 01` → `E9 00` | Subtracts one point |
| Traps never used up | `$87D9` | `C6 6B` → `EA EA` | `DEC $6B` after a catch |
| PK energy never rises | `$7403`, `$98A0` | `69 01` → `69 00`, `65 5B` → `A5 5B` | Steady rise, and the jumps when ghosts reach Zuul |
| Marshmallow Man | `$8A9F` | `29 2F` → `29 00` | Mask applied to the sprite collision register |

### Evidence

Each pair of runs started from the same saved state with the same input.

| Test | Without the patch | With it |
|---|---|---|
| Three seconds of streams | 96% → 87% | 96% → 96% |
| Spring the trap with the ghost elsewhere | One man lost, no money | Ghost caught, +$500 |
| The same, with the "men" patch only | 3 → 2 men | 3 → 3 men |
| Catch without the laser system | 5 → 4 empty traps | 5 → 5 |
| Walk the men into each other | "YOU CROSSED THE STREAMS", two men and all power lost | The beams cross, nothing happens |
| Walk into the Marshmallow Man | Both men squashed, game lost | Both reach the door, game won |

### What the strategy guide relies on

| Rule in the guide | Evidence |
|---|---|
| Men facing the same way don't cross the streams | Three tries each from the same saved state: facing the same way, 3 men and power left every time; facing each other, 3 → 1 men and no power every time |
| `POKE 38454,96` makes everything free | `$9636` subtracts from the balance, and `60` makes it return at once. Buying the hearse: $300,000 → $295,200 without it, $300,000 with it. It fits this image, where the byte is `F8` |
| The "frozen Slimer" | Not seen. Ten tries with the men 5 to 16 dots apart: the ghost kept moving, and was caught 1 time in 6, the same as with the men far apart |
| A blank name with account 614 gives $300,000 | Typed in. INGO with INGO is accepted too, but its balance is `FC 00 00`, which isn't a decimal number |

## The finale

As PK energy nears 9999 the Keymaster and Gatekeeper meet at Zuul. (The code study at gamesexplained saw them meet anywhere from 8,495 to 9,999.) The code at `$7C41` compares the balance with the starting balance. With less, the bank forecloses and the game ends. With as much or more, the Marshmallow Man scene begins. "Start the finale" sets PK energy to 9990, tops up the balance if needed, and lets the game do the rest. It took about nine seconds.
