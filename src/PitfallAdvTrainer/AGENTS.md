# Pitfall Adv trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the BASIC line behind each patch and the evidence are in [docs/PitfallAdv.md](../../docs/PitfallAdv.md). This file has only what is particular to this trainer.

The image `PITFALLA.T64` is not Activision's Pitfall!. It is a BASIC adventure with a similar name. A trainer for the Activision game would be a new project with a new image, and should not reuse anything here.

## Files

| File | Contents |
|---|---|
| `Game/PitfallAdvGame.cs` | The definition: signatures, values, cheats, buttons, help lines and the table of questions |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `PitfallAdv()` runs the buttons against made-up memory |

## Before you change anything

- The whole game is tokenised BASIC text at `$0801`-`$35AC`. A patch replaces digit characters of a `GOTO` target, or a comparison, with something of the same length. Never change a line's length: every later address would move.
- A `GOTO` target must be a line that exists, or the game stops with `?UNDEF'D STATEMENT ERROR`. Check new targets against the listing.
- BASIC variables are not at fixed addresses here. Losing branches create variables of their own, so the order depends on earlier games. Don't add a field for `N$` or the other answers; change the line that tests it, as the *door* and *treasures* cheats do.
- The walk lengths are fields and not cheats, so the two buttons write them through `session.Set`. A `FOR` limit is read when its loop starts.
- *Type the right answer* must stay limited to an exact `INPUT` line with a program running (`$9D` = 0) and nothing typed. Keys left in the buffer at any other moment would answer the next question, whatever it is.
- Answers with their RETURN must fit the KERNAL's ten-key buffer. `DIAMONDS` is the longest, at nine.
- The fourth signature covers the end of the program on purpose. It is what tells an edited listing from this one.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `pf_title.bin` and `pf_play.bin` in `.data` it also checks the definition against real memory. They hold the start prompt and question 9.

- `.docs/re/pf/verify.py` (git-ignored scratch) runs every patch against a control from snapshots taken at each question, and `live.py` there drives this definition against VICE. Both use the monitor's memory writes to type; posted keys are needed only for RUN/STOP.
- The questions are read through the KERNAL, so keys written to `$0277` with their count in `$C6` work.
- Speed 800 in VICE plays a whole game in a few seconds.

## Not confirmed

- RUN/STOP with RESTORE was not tried: the posted keys didn't reach VICE as an NMI. It should stop the program at a question, where RUN/STOP alone doesn't.
- Who Mark D. Rejhon is, and where the program was published, if it was. Nothing was found.
