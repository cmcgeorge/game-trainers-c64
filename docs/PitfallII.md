# Pitfall II: Lost Caverns (Activision, 1984)

Designed by David Crane, written for the Commodore 64 by Tim Shotter. Image examined: `PITFALL2.T64`, SHA-256 `f3e6e3d5…`, the Remember release `PITFALL II+` (cracked by HOK, trained by Jack Alien). The game is the 16 KB cartridge copied into RAM at `$8000`-`$BFFF`, with `CBM80` at `$8004` and its start at `$8009`. It unpacks its character set to `$7000`, draws on two screens at `$7800` and `$7C00`, and keeps everything it remembers in zero page.

The release opens with an intro (Space) and its typed instructions (RUN/STOP to leave them, Space to read on), then shows the title picture. Fire there brings its one question, `DO YOU WANT TO BE INVINCIBLE [Y/N] ?`, and then the game's own title screen, where F1 starts a game. Answering Y changes one byte, `$9AB9`, and nothing else in `$8000`-`$BFFF`. The game's code is already in place while the picture is shown, so the trainer connects there.

Everything below was read from the code and confirmed in the running game unless it says otherwise.

## How the variables were found

Remember's one patch led to the routine at `$99BA`, which walks the five rows of objects on screen and decides what a touch means. From there: the treasure's points come from `$9D1E` and go through `$9C52` to the score at `$45`; the found mark is set in `$74`+row; a red cross copies Harry's place to `$4F` and `$1B`; anything else sets Harry's state at `$A1` to `$98`. The state handlers are reached through the table at `$A304`/`$A322`, and handler `$18` at `$909B` is the flight back to the cross.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$02` | Game state: `$80` playing, `$00` title or over | byte |
| `$19` | Harry's X on the screen, in steps of two pixels. Screens change at `$12` and `$9A` | byte |
| `$1A` | Harry's Y on the screen (the sprite's) | byte |
| `$1B` | Level of the cross Harry returns to, plus 2 | byte |
| `$1C` | Which of the five rows of objects Harry is in, counted from the top of the screen | byte |
| `$1D` | The map row at the top of the screen | byte |
| `$1E` | Fine scroll, `0`-`47`: pixels into that map row | byte |
| `$28` | Screen row of the animated river, or `$C0` for none | byte |
| `$33`-`$37` | The five rows' objects: treasure in the high four bits, creature in the low four | bytes |
| `$45`-`$47` | Score | packed decimal, low pair first |
| `$4B` | Bit 7: paused | byte |
| `$4C` | `$FF` once the game is won | byte |
| `$4D` | Screen being drawn, `0`-`7` | byte |
| `$4E` | Screen Harry is on, `0`-`7` | byte |
| `$4F` | Screen of the cross Harry returns to | byte |
| `$51` | Phase of a change of screen, `1`-`4`; `0` when none is going on | byte |
| `$52` | The side Harry entered the screen from: `1` left, `0` right | byte |
| `$70` | The tune playing: `4` after a touch, `2` during the flight back, `3` on the balloon. A treasure sets it back to `0` | byte |
| `$77`-`$93` | Found marks, one byte for each level, bit *n* for screen *n*+1 | bits |
| `$99` | Harry's height above the floor of his level, `0`-`47` | byte |
| `$A1` | Harry's state; bit 7 marks a state that has just begun | byte |
| `$A4`, `$A5` | His picture, and the countdown of the state he is in | bytes |
| `$A6` | Frames of shaking left after a hard landing | byte |

Harry's level is `$1C` + `$1D` − 2, plus 1 when `$1E` is 2 or more: the rows of objects move up one when the scroll reaches 2. The trainer counts levels from 1 at the jungle floor and screens from 1 at the left, so its numbers are the stored ones plus 1 (screens) or minus 2 (`$1B`).

The states that matter here: `$00`/`$01` standing, `$04`/`$05` walking, `$02`/`$03` jumping on the spot, `$06`/`$07` a running jump, `$08`/`$09` swimming, `$0E`/`$0F` falling, `$10`/`$11` gliding across a shaft, `$12`/`$13` on the balloon, `$18` hurt and flying back. Odd numbers face left.

### The cavern

Three tables of 8 bytes a row describe it, eight screens wide:

| Address | Rows | Contents |
|---|---|---|
| `$A8E5` | 32 map rows | Which picture each 48-pixel band of each screen uses (low six bits, into 12-byte entries at `$A6BD`) |
| `$A182` | 29 levels | Objects. High four bits: `1` Quickclaw, `2` Rhonda, `3` and `4` a gold bar, `5` the Raj diamond, `6` a red cross, `7` the waterfall. Low four bits: `1` scorpion, `2` bat, `4` cave rat, `5` condor, `6` frog, `7` eel |
| `$A9E5` | 29 levels | Ground. Bit 7: a solid floor, and bits 2-3 choose its holes. Without bit 7 the cell is open air and bits 2-3 choose a ledge at the left (`X` below `$27`), the right (`$86` and up) or both. Bit 6 a ladder, bit 5 water, bit 4 a place where a balloon can appear, bit 1 a wall at the left, bit 0 a wall at the right |

Level *n* is map row *n*+1: the first two map rows are sky and treetops. Levels 28 and 29 are the river at the bottom.

The table holds 28 gold bars, which with the cave rat, the diamond, Rhonda and Quickclaw make 195,000 points on top of the 4,000 a game starts with.

A balloon is not in the table. A bat (creature 2) becomes one (creature 3) at `$9950` when it wraps round the right edge of a cell with bit 4 set while Harry stands on the level below. Bit 4 is set only on screen 5, levels 7 to 27.

### The score

| Routine | What it does | Called from |
|---|---|---|
| `$9C52` | Adds a treasure's points: the high four bits of A are thousands, the low four are ten-thousands | `$9A0B` (treasures, table `$9D1E`), `$9A62` (the cave rat, `#$51`) |
| `$9C1C` | Takes 100 points | `$8E33`, `$8EA9`: landing from a fall on a solid floor |
| `$9C26` | Takes 7 points | `$90C9`: every frame of the flight back to a cross |

All three do nothing unless `$02` is `$80`. The two that subtract stop at zero.

A touch costs nothing by itself. Harry stands dazed for 128 frames, then flies to the cross at one step a frame across and one pixel a frame up or down, through rock, and loses 7 points for every frame of it. Landing in water, on a ledge of an open cell, or from a glide costs nothing.

The game is won at `$87D2`, which is called after every treasure: when Quickclaw (`$78` bit 0), Rhonda (`$7C` bit 3) and the diamond (`$85` bit 1) are all marked found, it sets `$4C` and Harry jumps for joy until the tune ends, when `$02` becomes 0.

### The cave rat

The rat at `$989F` runs right until it reaches Harry. If Harry is within six steps to its right it carries him along and throws him onto the next screen (`$98DE`), whether he is on the ground or in the air, so it can't be jumped. A touch only counts for its 15,000 points when `$52` is not 0 (`$9A4C`), that is when Harry came onto the rat's screen from the left. Tested both ways.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Creatures can't hurt Harry | `$9AB9` | `85 A1` → `A5 A1` | `STA $A1` of the hurt state `$98` becomes `LDA $A1` |
| Bats can't burst the balloon | `$9AA0` | `A5 A1 29` → `4C C6 9A` | The code that ends a balloon ride jumps to the next object instead |
| The score never goes down | `$9C23` | `4C 36 9C` → `4C 50 9C` | The 100-point routine jumps to its `CLD` / `RTS` |
| | `$9C30` | `E9 07` → `E9 00` | `SBC #$07` in the flight routine becomes `SBC #$00` |

The first is Remember's, byte for byte, so the trainer shows it as on after a Y at the release's question. Remember's cheat doesn't cover the balloon: a creature that touches Harry or the balloon during a ride goes to `$9AA0`, not `$9AB7`, and the ride ends in a fall.

### Evidence

Each pair of runs started from the same snapshot with the same input, and each pair was run twice with the same result. `.docs/re/pf2/verify.py` repeats them.

| Test | Without the patch | With it |
|---|---|---|
| Stand on a scorpion's level for 8 s, no input | hurt, score `4000` → `3972` | not hurt, `4000` (`harmless`); hurt, but `4000` (`score`) |
| Hold right into a ladder hole and fall two levels (creatures off in both runs) | score `13783` → `13683` | `13783` (`score`) |
| Ride the balloon through a bat for 10 s, no input | the ride ends at 3.9 s and Harry falls to level 19, with or without Remember's cheat | still riding at level 10 (`balloon`) |
| Real trainer connected: each cheat on and off | | all three report on, then off, and every byte is back |

## Values

The trainer shows the score, the cross's screen and level, and Harry's screen and level (which can only be read: moving him takes more than those bytes). Written to `$45`-`$47`, a score appears on screen at once (tested with 123,456). With the cross set to screen 1, level 1, a scorpion's touch on screen 2, level 5 carried Harry to screen 1, level 1. While Harry stands on a real cross the game writes that cross to `$4F` and `$1B` every frame, so a value set there lasts only once he has stepped off.

The three found marks are the game's own bits. With Rhonda's set before he reached her, she wasn't drawn and gave no points; with Rhonda's and the diamond's set, reaching Quickclaw ended the game.

## Actions

**Go to the cross**, **Go to Rhonda**, **Go to the Raj diamond** and **Go to Quickclaw** all use the game's flight back to a cross, which ignores the ground and everything on it and sets Harry down by itself:

1. If *The score never goes down* is off, switch it on for the length of the move, so the flight's 7 points a frame are not taken.
2. Write the destination as the cross (`$1B`, `$4F`), then state `$18` to `$A1` with `$A4`, `$A5` = `$42`, `$00` so there is no dazed wait. Then write the cross again: while Harry stands on a real cross the game writes that cross back every frame until he is flying. If a frame in between ended the flight where he stood, start it again.
3. Clear `$99`, `$9F` and `$A6`, and write the view a new game starts with, moved down: `$19`-`$1E` = `$16`, `$7F`, level + 2, `1`, level, `8`. Set `$28` to `$C0`, or the game draws a strip of river across the new screen.
4. Start the game's own change of screen: `$4D` = screen, `$52` = 1, `$51` = 1. Over four frames it draws the screen for the new `$1D`/`$1E`, copies `$4D` to `$4E`, puts Harry at the screen's edge and loads the five rows of objects.
5. When `$51` is 0 again and Harry is still flying, write `$19` = `$31`. The flight ends on its next frame, because every cross is at `X` = `$31`. The trainer looks again every 15 ms until it has ended.
6. The three named places put the cross back to where it was.

Measured with the real trainer: 110 to 170 ms a move, from standing, from the balloon, from the water and from the middle of the dazed wait. 200 moves in a row between crosses and other floors all arrived and left the score as it was, and Rhonda's 10,000 points were added when Harry was set down on her. A destination with no floor at `X` = `$31` drops Harry from there; the trainer keeps to levels 1 to 27. A sweep of all 216 places on those levels left the game running every time.

An earlier version paused the game and wrote the score back instead of borrowing the cheat. One move in thirty then cost a few hundred points, when the write of `X` landed before the game's own.

**Go to the cross** uses the values frozen on the Values tab if they are frozen, and otherwise the game's bytes. The game's bytes can't be changed while Harry stands on a real cross.

`$52` is left at 1, so after a move the cave rat's screen counts as entered from the left.

**What is left to find?** reads the object table and the found marks and writes a sentence.

## Signatures

| Address | Code |
|---|---|
| `$9C52` | Add a treasure's points to the score |
| `$9A0E` | Mark a treasure as found in `$74`+row |
| `$87D2` | Test the three found marks that end the game |
| `$90CC` | Compare the cross's screen with Harry's and fly towards it |

All four are the same in the title picture, the title screen, play, and play with Remember's cheat on.

## Also learned

- A running jump that ends over an open cell becomes a glide (state `$10`/`$11`): one pixel down and one across every frame, bouncing off a wall, and landing free on a ledge. From the right-hand ledge of screen 3 at level 11 it reaches the left-hand ledge at level 15, which is the only way into the diamond's chamber, and from there the right-hand ledge at level 19. Walking off the same ledges is a plain fall to level 27 and costs 100 points. All tested.
- A balloon ride (`$8F69`) rises one pixel every second frame, every frame with the joystick up and every fourth with it down, and ends by itself when the cell above is not a balloon cell: at level 7, the top of the shaft on screen 5. Only the left-hand ledge is under Harry there. Riding straight up from the right-hand ledge at level 27, the bat on level 24 burst the balloon and Harry landed free on the ledge at level 25 (tested). That ledge is the only way into the chamber on screen 6 at levels 23 to 25; the chambers at 7 to 9, 11 to 13 and 15 to 17 are walled in the same way and open on the ledges at 9, 13 and 17. With the trainer's balloon cheat on, none of those can be reached by balloon.
- In water, down dives and up surfaces. The gold bar on screen 4, level 3 lies on the riverbed.
- From the left end of the upper river Harry can climb out onto Quickclaw's level, where the rat throws him back.
- The river at the bottom has no way out that was found: not at either end and not under the ladder on screen 8. An eel's touch, or **Go to the cross**, gets Harry out.
- The music's speed is set from a PAL/NTSC test at start-up (`$0C`).
- RESTORE jumps through `$0318` to the KERNAL's reset, which finds `CBM80` in RAM and starts the game again at its title screen.
