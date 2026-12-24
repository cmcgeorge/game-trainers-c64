# 1943: One Year After trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/1943.md](../../docs/1943.md). This file has only what is particular to this trainer.

The game is Greve Graphics' 1943: One Year After, not Capcom's 1943: The Battle of Midway. A trainer for the Capcom game would be a different project.

## Files

| File | Contents |
|---|---|
| `Game/NineteenFortyThreeGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `NineteenFortyThree()` runs the buttons against made-up memory |

The project is spelled out because a C# namespace can't start with a digit. The documents keep the number: `docs/1943.md` and `docs/1943_Guide.pdf`.

## Before you change anything

- **Lives and loops must never exceed 3.** When one is lost the game rubs out a symbol at a screen address taken from a three-entry table (`$16C7` for lives, `$1686` for loops). Entry 3 reads the code that follows the table and lands in spare memory at `$03A9`. Entry 4 lands at `$7085` or `$7185`, which is map data. Lives must not be 0 either: the game would count down to 255.
- *Unlimited lives* is not a code patch. It is the flag at `$2D19` that the game's own title-screen cheat toggles between `$00` and `$80`. Keep it that way, so a cheat the player typed shows as on.
- *Unlimited loops* changes five bytes so that the symbol isn't rubbed out either. Patching only the `DEC $71` would rub out entry 3 on every loop.
- *Fly to the next carrier* writes the piece number and the sea rows left with one two-byte write at `$042B`. It refuses unless `$042D` is 0 (open sea) and the current piece is not a carrier or the airfield island, because during a landing the game counts rows in `$0431` and a second landing on top of the first would confuse it.
- The trainer can't move the plane on the map strip (sprite 2, a VIC register), so after a jump it lags until the map wraps.
- `InFlight` tests the interrupt vector at `$0314`: `$0A7E` in a game, `$1BDC` on the title screen and during name entry. *Refill lives and loops* needs it, because the same screen cells hold the score table on the title screen.
- The hidden code on the title screen ends in what looks like a real person's Swedish identity number. The documents give its form and where to read it, not the digits. Don't add them.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `g43_title.bin`, `g43_play.bin`, `g43_bomber.bin` and `g43_over.bin` in `.data` it also checks the definition against real game memory. They hold the title screen, flight just after the first take-off, stage 2 with a bomber on screen, and the name entry after a game.

`.docs/re/g43/verify.py` (git-ignored) repeats every control run against VICE from the snapshots `g43_fly`, `g43_bomber` and `g43_sea`. It counts events with checkpoints that don't stop the machine, which is the quickest way to measure anything in this game.

- With no input after `g43_fly` the plane is shot down at about 5.6, 13.4 and 23.3 seconds, the same every time. That is the control for lives and invincibility.
- The title screen reads the keyboard through the KERNAL, so the monitor's keyboard command can type the hidden code. In the game Space and RUN/STOP are read from the hardware and need posted keys.
- To get a bomber, run at several times normal speed with *Invincibility* on and wait for a sprite pointer of `$4A` at `$4BFB` to `$4BFF`.

## Not confirmed

- Only this one-file tape image was examined. The original tape or disk, and the later '43: One Year After release, may place the code elsewhere.
- The second lap of the map, where *Pace* starts to halve, was read from the code and tried by setting the bytes. It was not reached by playing.
- Stage numbers above 2 were reached with *Fly to the next carrier* and by setting *Stage*. Nothing in the code depends on the stage number.
