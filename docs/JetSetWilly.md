# Jet Set Willy (Software Projects, 1985)

Image examined: `JETSETW1.T64`, SHA-256 `5e40ca0d…`, a tape image released by Commo Bam. It holds two files, `JET SET WILLY+` and a loading picture. The game is Shahid Ahmad's C64 version, cracked earlier by F.A.W. (their message scrolls across the title screen). Commo Bam added an intro and a "+3" cheat menu.

Everything below was read from the code and confirmed in the running game.

## Getting into the game

The intro waits for Space, which it reads straight from the keyboard matrix (`$DC01` = `$EF`) once a frame, so a key posted to VICE has to be held for half a second or so. The cheat menu then asks UNLIMITED LIVES, STOP TIME and SPRITE COLLISION, reading Y or N through the KERNAL, so the monitor's keyboard command works there. On the title screen, Return (or fire while a key is held) jumps to the game at `$2000`.

During play, A to L pause the game (`$311C` sets `$36`) and Space carries on. The ↑ key starts the game's own room-select cheat, which this copy has switched off (see below).

The game runs from `$0800`-`$3FFF`, with the screen at `$7C00` (VIC bank 1, `$D018` = `$FF`) in extended colour mode. Room records sit at `$B000` and `$E000`. There is only one program, so every address below holds wherever Willy is.

## How the variables were found

The panel is ordinary text. Its character set is in ASCII order, so "ITEMS" and "TIME" turned up as plain strings at `$7F20` and `$7F3A`. The code that writes next to them names the variables: `$1672` prints the item count from `$0401`, and `$3460` copies the clock from `$37`-`$3C` once a frame. The row of dancing Willies under the panel is drawn by `$3304` from the count in `$41`.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$41` | Spare lives: the Willies under the panel. 8 at the start (`$2CFF`) | byte |
| `$0401` | Items collected | packed decimal |
| `$37`-`$3C` | Clock, hh mm ss | one ASCII digit per byte |
| `$0400` | Non-zero once Maria has gone to bed | byte |
| `$0E` | Room, 0-59 | byte |
| `$4F` | Willy's column | byte |
| `$1C` | Willy's height, in pixels from the top of the room | byte |
| `$33` | Willy's state: 0 walking, 2 falling, 6 on a rope; the handlers are listed at `$1003` | byte |
| `$51`, `$53` | Fall counter, and `$FF` once a fall is long enough to kill | byte |
| `$57`-`$5E` | Where Willy entered the room, which is where he starts again after losing a life | bytes |

**Lives.** A life lost runs `$38EF`, which ends at `$3977` with `DEC $41`. If the result is negative, the game is over (`$383B`). With 0 spare lives you are on your last. The Willies are drawn up to the count on every frame, but the row is cleared only when a life is lost (`$3967`, 32 columns), so a smaller number shows then. Ten fit and are cleared properly, in ten different colours.

**Items.** `$15FB` picks up an item: it marks the item's entry in the table, adds 1 to `$0401` in decimal mode, and if the result is exactly `$50` sets `$0400` to 1. The table pointer is at `$CFFC` (`$22C3`). It has 80 entries of four bytes: room, column, row, and `$FF` once collected. The count is printed only after a pick-up.

**Clock.** `$3446` counts 50 passes of the main loop, then adds a second, carrying up through the digits with limits from `$2261` (`2:6:6:`). That is about one game second a second. Each frame `$33BB` ends the game when the hours read 12, so the five hours from 7:00:00 are about five hours of play.

## Rooms

Each room is a 256-byte record, at `$B000` + 256 × room for rooms 0-29 and at `$E000` + 256 × (room - 30) for the rest. Entering a room (`$2E07`) copies the record to `$0840`. The format follows the Spectrum original closely:

| Offset | Contents |
|---|---|
| `00`-`1F` | Name, centred with spaces |
| `20`-`9F` | Map: 16 rows of 8 bytes, 2 bits a cell, high bits first. 0 air, 1 floor, 2 wall, 3 hazard |
| `D0` | Conveyor: length in bits 0-5 (none if 0), direction in bit 7 |
| `D1`, `D2` | Conveyor row and left column |
| `D3`, `D4` | Top step of the stairs: row (bit 7 set means no stairs) and column |
| `D5` | Stairs length in bits 0-5. They run down to the right, or down to the left when bit 7 is set |
| `D6` | Border colour |
| `DC`-`DF` | Exits up, down, left and right |
| `E0`, `E1` | First guardian in the table at `$2443`, and how many |
| `E2` | `$FF` in rooms with a rope |

On screen, the low five bits of each character say what the cell is: the four kinds of map cell, then 4 stairs, 5 conveyor and 6 item. Collision checks read the screen through `$35E4`. In every game dump the room on screen matches this table cell by cell, and so did all 60 rooms when the trainer visited them. The one exception is deliberate: in Halfway Up the East Wall (room 32), `$30E1` redraws the stairs as conveyor, so they carry Willy along.

**Guardians** are eight bytes each in the table at `$2443`. Byte 0 has bit 7 set for one that moves across. Bytes 1 and 2 are its starting column and row, byte 3 its first sprite frame, and bytes 7 and 4 the lowest and highest column (across) or row (up and down) it reaches. `$3614` moves the vertical ones, `$369E` the horizontal ones. Losing a life re-enters the room, which puts every guardian back at its start.

**Arrows** are in a table of 15 four-byte entries at `$2403`: room (bit 7 set while flying), a countdown to launch, the starting column (bit 7 set when it flies left) and the row it flies along.

**Maria** isn't in the guardian table. In the Master Bedroom (room 35), `$3284` shows sprite 7 at column 14, row 11 as long as `$0400` is 0. Touching her kills Willy like any guardian. Her pose depends on how high Willy is in the room (`$32AB`).

There is no ending beyond that. Nothing else reads `$0400` or the item count, and with Maria gone Willy can walk to the bed and nothing happens.

## Deaths

Every death goes through `$38EF`, from one of two places.

- **Sprites.** `$3392` reads the sprite collision register. Bit 0 is Willy. In the Bathroom, touching sprite 7 (the toilet) is harmless; in rooms with a rope, so are sprites 5-7. Anything else jumps to `$38EF`.
- **Scenery and falls.** `$15F0` clears the fall counters and jumps through the vector at `$CFFA`, which holds `$38EF`. Six checks of the cells around Willy jump there when they find a hazard (`CMP #$03` at `$11A2`, `$11F3`, `$12DA`, `$1329`, `$14A9` and `$1B98`). So does `$1233` when Willy lands with `$53` set; `$1220` sets it once he has fallen `$11` steps.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited lives | `$3977` | `C6 41` → `A5 41` | `DEC $41` after a death. `LDA $41` leaves the count alone, and the `BPL` that follows still sees a positive number |
| Guardians can't hurt you | `$3397` | `29 01` → `29 00` | `AND #$01` on the sprite collisions picked out Willy. With `AND #$00` the game never sees him touch anything that moves |
| Hazards can't hurt you | `$11A6`, `$11F7`, `$12DE`, `$132D`, `$14AD` | `4C F0 15` → `2C F0 15` | `JMP $15F0` after finding a hazard. As `BIT $15F0` it does nothing, and the checks that follow for other kinds of cell don't match, so the hazard is treated like air |
| | `$1B9C` | `4C F0 15` → `4C B3 1B` | the same, in the check made when Willy's sprite overlaps the scenery. The next check treats any other non-empty cell as solid and makes Willy fall, so here the jump goes to the `RTS` that air takes |
| Survive any fall | `$1220` | `A9 FF` → `A9 00` | `LDA #$FF` / `STA $53` marked a fatal fall. Nothing else sets `$53` to `$FF` |
| Stop the clock | `$3450` | `F6 37` → `A9 37` | `INC $37,X` on the seconds. `LDA #$37` changes nothing, and the comparison that follows finds no carry |

Each site is matched with the next instruction or two as well, so the trainer recognises exactly the code it expects. The crack's own cheats patch the same three instructions with the same bytes: Y to UNLIMITED LIVES, STOP TIME and SPRITE COLLISION gives exactly those changes at `$3977`, `$3450` and `$3398`, and nothing else in the code. The trainer shows them as on.

### Evidence

Each pair of runs started from the same snapshot with the same input.

| Test | Without the patch | With it |
|---|---|---|
| Walk left from the start into the Top Landing's guardian, 14 s | lives 8 → 5 | Unlimited lives: 8 → 8. Guardians: 8 → 8, and Willy walked through and dropped to the First Landing |
| Clock, 10 s | 7:00:10 → 7:00:20 | 7:00:10 → 7:00:10 |
| Master Bedroom, walk left into the hazard by the bed, 5 s (twice) | lives 8 → 3 | 8 → 8, and Willy walked through it |
| Drop through the gaps in the Top Landing from the top (44 steps), guardians harmless in both runs | dies on landing | lands, lives 8 |
| Stand in the path of the arrow in A Bit of Tree, 8 s | killed after 1.6 s | not touched |
| Walk right into Maria | killed | walked through her |
| Pick up the Bathroom's item with the count set to 48 / 49 | 49, `$0400` stays 0 | 50, `$0400` = 1 |
| Trainer connected to the crack's "all Y" snapshot | | lives, guardians and clock show as on, hazards and falls as off |

The first control run after loading a snapshot sometimes lost its key press and showed nothing, so every pair was repeated.

## Actions

- **Send Maria to bed** writes 1 to `$0400`, as the 50th pick-up does. If Willy is in the Master Bedroom at the time, her sprite stays where it is, and still kills, until the room is entered again: the trainer can't switch a sprite off, because that is a VIC register, not RAM. Checked both ways: from another room she was gone; in the room Willy died once, and after that she was gone.
- **Turn back the clock** writes `070000` to `$37`.

## Rooms tab and teleporting

The game has a room-select cheat of its own at `$1BBC`: the up-arrow key, F A C E S, then two digits. The main loop calls it on every pass (`$1075`), but in this copy its first byte is `RTS` (`60 43` where `LDA $43` was), so the rest is never run. `POKE 7100,165` puts the `A5` back: then ↑, F, A, C, E, S, 5, 7 took Willy from room 33 to room 57, and without the POKE he stayed where he was. Don't use it together with the trainer's room buttons, which put their own routine at the same address. In VICE the ↑ key needs the positional keymap, where it is the PC's backslash.

The trainer puts a 45-byte routine there, followed by three bytes of data: the request (room + 1, or 0), and Willy's column and height. Everything after the first byte is written first, then the first byte, so the game never runs half a routine. When it finds a request, the routine sets `$0E`, `$4F` and `$1C`, clears the fall counters, sets the falling state so that Willy lands on the spot, clears the request and jumps to `$2E07`. That draws the room and records the place as the one Willy returns to after losing a life. The game's own cheat goes through `$1027` instead, which moves Willy to an edge if the room happens to be next door. The trainer waits for the request to clear, which is how it knows the move happened. A request the game hasn't taken within 2.5 seconds, because the game is paused or on its title screen, is withdrawn.

**Where Willy lands** is worked out from the room's record: two cells by two of air, clear of the stairs and conveyor, with floor or wall under both columns. Among those, the trainer prefers places that no guardian or arrow can reach, taking a guardian as three cells square with a cell to spare round it. Then it picks the nearest to where Willy is standing. Where every place is in reach, it chooses the one a guardian has furthest to travel to, and says so.

This matters because Willy starts again where he landed, with the guardians back at their starts. The first version ignored guardians. Visiting all 60 rooms with 10 lives and 3 seconds in each, it put Willy in a guardian's path in The Wine Cellar and The Chapel, and he died over and over: 10 lives and 5 lives gone. With the guardians taken into account, the final tour (6.5 seconds a room, standing still) brought Willy to every room standing, with the room on screen matching its record cell by cell. In the 53 rooms that have a place out of reach he lost nothing. Seven rooms have none. Willy lost a life in The Drive, Cuckoo's Nest, Out on a Limb and Up on the Battlements, two in Halfway Up the East Wall and three in Conservatory Roof, and none in I'm Sure I've Seen This Before... In those rooms a guardian walks into him within a few seconds unless he moves, which is why the trainer says so.

The routine stays in place when the trainer closes. With no request it returns at once, as the `RTS` did.

## What the strategy guide relies on

[JetSetWilly_Guide.pdf](JetSetWilly_Guide.pdf) gives these rules without addresses. This is where each was read.

| Rule in the guide | Where |
|---|---|
| Hazards can't kill Willy on a rope (`$33` = 6). The check compares the whole character (`$20`-`$26`) with 3 without masking bit 5, so it never matches; he lets go and the fall counters are cleared | `$1B96`, `$1B98`, `$1BA3` |
| A fall of more than 17 steps kills | `$1220` |
| Room 32's six stair cells are overwritten with conveyor tiles on every frame | `$30E1`; screen `$7C5A`-`$7D27` |
| `+` and `-` change the volume (`$5F`, written to `$D418`), Return the music flag (`$35`), RUN/STOP ends the game | `$3516`, `$39F7`, `$3138` |

## Signatures

| Address | Code |
|---|---|
| `$3460` | Draw the clock on the panel |
| `$1647` | Count an item, and send Maria to bed at 50 |
| `$38EF` | Lose a life |
| `$2E7C` | Remember where Willy entered the room |

The block lookup at `$35E4` would also do, but a second copy of it sits at `$39B1`. None of these match during the crack's intro or menu, so the trainer connects on the title screen.
