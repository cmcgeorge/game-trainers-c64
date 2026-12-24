# 1942 trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/1942.md](../../docs/1942.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/NineteenFortyTwoGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `NineteenFortyTwo()` runs the buttons against made-up memory |

The project is `NineteenFortyTwoTrainer` because a C# namespace can't start with a digit. The game's name, its documents and its `Run.ps1` entry are all `1942`.

## Before you change anything

- Lives and rolls are stored as one less than the number shown, and `$FF` means none. `OneLessCodec` in the game file does the sum. Don't swap it for `ValueCodec.Byte`.
- The score has no variable. It is the seven digit characters on the top row at `$442B`, and the game adds points to them there.
- `$0AC0` and the routine at `$09CE` are The BAM International's, not Elite's. Read "This release's rolls" in the document before touching the *Unlimited rolls* patch: its second site is what keeps the row lit.
- The release's own trainer writes the starting lives and stage into operands at `$0BF4`, `$0BBE`, `$CBF4` and `$CC03`. Keep signatures and patch sites away from them.
- *Skip to the next stage* works only because a plane lost before the third wave (`$C2 < 3`) restarts the stage in `$40`. It writes `$6A` last, so the game sees the rest in place. It adds a life first only if `$0CDD` still holds `DEC $6F`.
- *Call wingmen* writes each wingman's flag last for the same reason, and sets the wider limit on his side (`$AE` left, `$AC` right). The game narrows them again when a wingman is lost.
- *Smart bomb* copies the game's own loop at `$1328`, which covers all twelve enemy slots. Enemies still waiting to fly in (first byte of their record not 0) are left alone.
- `GameChecks` picks the buttons by position: rolls, triple shot, wingmen, bomb, skip.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `g42_title.bin`, `g42_play.bin` and `g42_play_yyy.bin` in `.data` it also checks the definition against real game memory. They hold the title screen, play on stage 24, and a game started from the release's trainer with 9 lives on stage 20.

- `python .docs\re\g42\verify.py` repeats every control run and field check from the snapshot `g42_play.vsf`. It isn't in the repository.
- Left alone at the start of stage 24, the plane is shot down in about 3.5 seconds. That is the quickest test of lives and invincibility.
- A wave's planes can be destroyed for a test by doing what *Smart bomb* does.

## Not confirmed

- Every control run was on stage 24. The code is resident and the same bytes were in place on stage 4.
- Only this image was examined. C64-Wiki's POKEs show that a copy with the same code at other addresses exists, and The Cutting Room Floor describes two revisions of the game. The trainer will stay on "Waiting" with a copy it doesn't recognise.
- *Call wingmen* while one wingman is exploding treats him as present. Pressing it again afterwards brings him back.
