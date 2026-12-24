# Pitfall II: Lost Caverns trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/PitfallII.md](../../docs/PitfallII.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/PitfallIIGame.cs` | The definition: signatures, values, cheats, buttons, found marks and help lines, and the move the buttons share |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `PitfallII()` runs the buttons against made-up memory, with a stand-in for the game's change of screen |

## Before you change anything

- The joystick is in port 1. `Run.ps1` and the definition both say so.
- *Creatures can't hurt Harry* uses Remember's byte. Keep it. The other two cheats are the trainer's own.
- Screens and levels are shown counted from 1. The game keeps the screen from 0 (`$4E`, `$4F`), the cross's level plus 2 (`$1B`), and Harry's level as three bytes (`$1C`-`$1E`). `Numbered` does the arithmetic. The numbers must stay the same as on the guide's maps.
- A move is the game's own flight back to a cross (state `$18`), not a write to Harry's position. Keep the order of the writes: the destination as the cross first, then the flying state, then the view, then the change of screen (`$51` = 1) last. With the state written first and Harry already standing on his cross, the flight ends before it has anywhere to go.
- `$28` must be `$C0` before the change of screen, or a strip of river is drawn across the new screen.
- The move switches *The score never goes down* on for its own length if it was off, and off again afterwards, because the flight costs 7 points a frame. Don't write the score back instead: a treasure at the landing place is picked up a frame or two after Harry lands, and Rhonda's 10,000 must not be lost.
- While Harry stands on a real cross the game writes that cross back every frame. That is why the move writes the destination twice, and why *Go to the cross* prefers frozen values.
- The three found marks are single bits in different bytes, so they are three flag groups of one item each. The window shows the first group's name and help above all of them. Their masks must differ, because the window names each box by its mask. That is why the cave rat (`$77` bit 1) has no box: the diamond's mask is also `$02`.
- *Bats can't burst the balloon* takes away the game's own way of stepping off a ride half-way up. The README says so. Don't fold it into *Creatures can't hurt Harry*: that one must stay Remember's single byte so the two agree.
- Levels 28 and 29 are the bottom river. *Cross: level* stops at 27 because the view the move writes can't go lower.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `pf2_title.bin`, `pf2_play.bin` and `pf2_play_yyy.bin` in `.data` it also checks the definition against real game memory. They hold the title screen, a new game, and a new game with Remember's cheat on.

- To be hurt without playing, freeze *Cross: screen* at 2 and *Cross: level* at 5, press *Go to the cross* and wait: a scorpion walks into Harry within three seconds.
- For a fall, go to screen 1, level 2 and walk right into the ladder hole: two levels and 100 points.
- For the balloon, stand on a ledge of the shaft on screen 5 (level 15 on the left side works) and jump when the balloon passes overhead.
- `.docs/re/pf2/verify.py` runs every control pair from snapshots, if the scratch folder is still there.

## Not confirmed

- The cheats were compared with control runs at one place each. The creature and score routines are single routines for the whole cavern, so they should hold everywhere.
- Only the PAL game was run. The code tests for PAL or NTSC at start-up to set the music's speed, and nothing the trainer touches depends on it.
- No way out of the bottom river was found. That isn't the same as there being none.
- Once in about thirty moves within one screen, the write that ends the flight landed before the game had put Harry at the screen's edge. Why the game seemed ready early was not found. The move now looks again every 15 ms and repeats the write, and 200 moves in a row arrived.
