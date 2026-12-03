# Phantoms of the Asteroid (Mastertronic, 1985)

By Martin Ellis, music by Rob Hubbard. Image examined: `phantoms.d64`, the 1997 Nostalgia release, SHA-256 `53628d0d…`. One compressed file. The game stays in memory throughout.

This release has a menu offering unlimited fuel, energy and oxygen, **all on by default**. The trainer uses the same replacement instructions, so it shows them as on and can turn them off.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$0384`-`$038A` | Score | one digit per byte |
| `$038B`-`$038E` | Creatures shot | one digit per byte |
| `$038F` | Fuel, full at 90 | byte |
| `$0390` | Energy, full at 165. Zero ends the game | byte |
| `$0391` | Oxygen, full at 82. Zero ends the game | byte |
| `$03B6`-`$03BC` | Top score | one digit per byte |
| `$8C` | Uranium pieces still to find, from 36 | byte |
| `$8D`, `$8E` | Escape timer in frames, low byte first. Starts from 65535 when `$8C` reaches zero | word |
| `$AA`, `$AB` | Left edge of the screen: character 0-9 within a block, then block | |
| `$AC`, `$AD` | Top edge of the screen: character 0-7 within a block, then block | |
| `$06`, `$07` | Fine scroll. `$17` and `$15` after a teleport | |

Between games the position bytes hold other things, so a character beyond 9 or 7 means that nobody is playing.

## The map

The asteroid is 128 rows of 64 blocks at `$E000`, and each block is 10 × 8 characters, giving 640 × 1024 characters.

| Address | Contents |
|---|---|
| `$42FC`, `$437C` | Address of each map row, low and high bytes |
| `$43FC`, `$44FC` | Address of each block's characters, low and high bytes |
| `$4D27` | Properties of each character: bit 0 solid, bit 7 special |

Character 0 is empty space. Special characters call a routine from the table at `$6DA1`, whose entries are stored high byte first and are one less than the address, ready to be pushed for an `RTS`. Entry 6 (`$6D2D`) is a teleport booth, of which there are ten. Entry 11 (`$7F38`) is the exit, on a pad centred on character (555, 881).

There are 106 objects, described by parallel tables. The position given is the range of *screen corners* from which the object can be used:

| Address | Contents |
|---|---|
| `$6489`/`$64F3`, `$655D`/`$65C7` | Left and right limits, block/character |
| `$6631`/`$669B`, `$6705`/`$676F` | Top and bottom limits, block/character |
| `$67D9` | Amount left, zero when used up |
| `$68AD`/`$6843` | Address of the object's tile in the map, high/low |
| `$6917` | Uranium only: position in the panel grid at `$06F0` |

Objects 0-35 are uranium, 36-55 fuel, 56-85 energy and 86-105 oxygen.

The player stands at the corner plus (20, 8). This was settled by the uranium: for all 36 pieces, the tile is exactly (20, 9) from the corner of its range, 9 being the floor he stands on.

Using an object also needs his sprite to touch it (`$CB` is a copy of `$D01F`), so the trainer lands two characters into the range. Five pieces need a different spot: numbers 6 and 29 and 35 at (2, 1), and numbers 12 and 20 at (1, 0), counting from one. Those were found by trying.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Fuel | `$798F` | `CE 8F 03` → `AD 8F 03` | `DEC $038F` |
| Oxygen | `$7A10` | `CE 91 03` → `AD 91 03` | `DEC $0391` |
| Energy | `$5BFA` | `CE 90 03` → `AD 90 03` | Cost of a shot |
| | `$613E` | `F5 73` → `EA EA` | Damage from a creature |
| | `$6BCF` | `ED AC 03` → `AD 90 03` | Damage from falling debris |
| Beams | `$771F` | `4C B0 7B` → `4C 22 77` | Ends the game when the player touches scenery that isn't an object |

The beam rule was found the hard way. The first teleport to the exit landed against one of the two beams beside the pad, and the game ended with full energy. The code at `$7715` explains why. If the sprite is touching the scenery, and neither an object nor debris accounts for it, the game jumps to its game-over routine at once.

Fourteen seconds of thrusting and firing cost 4 fuel, 24 energy and 3 oxygen without the patches, and nothing with them.

## Teleporting

Writing a new position isn't enough. The game draws only the edge that scrolls into view, so the screen would still show the old place, and its collision checks read the screen.

The trainer adds a routine that does what a teleport booth does: beam out (`$62DE`), clear creatures and debris, load six bytes into `$FA`-`$FF`, call `$6165` to move and redraw, and beam in (`$0FF9`). It is 46 bytes long, which is exactly the size of an unused gap at `$7E9C`. The jump that ends the main loop, at `$7A3E`, is redirected through it.

The destination goes in `$03F0`-`$03F5`, then 1 in `$03F6` to ask for the move. The game clears that page when a new game starts and doesn't otherwise use it, so a forgotten request can't survive. The trainer waits for the game to clear the request, which is how it knows that the move happened.

## Evidence

Collecting all 36 pieces by teleport and then going to the exit gave +10,000 for each piece, +100,000 at the exit, and the message "WOW! YOU'VE DONE IT!". The "Collect all the uranium" button does what the pick-up code at `$63D9` does, apart from the points. It was followed by the same ending.
