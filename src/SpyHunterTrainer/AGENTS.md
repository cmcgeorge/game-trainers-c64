# Spy Hunter trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/SpyHunter.md](../../docs/SpyHunter.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/SpyHunterGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `SpyHunter()` runs the buttons against made-up memory |

## Before you change anything

- The joystick is in port 1, and only the button of port 2 is read. `Run.ps1` must keep `Port = 1`.
- *No crashes* takes the first three bytes of the wreck routine at `$9A32`, which include the first byte of the `STX $F6` that clears the missiles. A patch that keeps weapons after a crash can't share those bytes. Retarget the four branches to `$9A32` instead (`$9A09`, `$9A12`, `$9A17`, `$9A26`) if you need both.
- The second *No crashes* site matters as much as the first. A Switch Blade starts a spin (player state 5) that ends only when the hit flag is set, so with the wreck routine alone patched the car spins off the screen and never comes back.
- *Unlimited cars* is the published `POKE 39487,173`. Keep the byte.
- The score, high score and timer are packed decimal with the low pair first. The timer has four digits in memory and wraps to 9999 after 0, but the game prints three and tests for 0 once, so the field stops at 999 and shows anything above it as "run out". About 24 minutes after running out the count is below 1,000 again, and the field then shows a number although the panel shows cars.
- The buttons check `$4D13` and refuse during the demonstration, which plays with the same variables. `GameChecks.SpyHunter()` sets that byte before it presses them.
- The panel shows a weapon icon for any count that is not zero, and redraws every frame, so writes show at once. The score is the exception: it is printed only when points are added.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `spy_title.bin`, `spy_play.bin` and `spy_boat.bin` in `.data` it also checks the definition against real game memory. They hold the demonstration, a Novice game on the first straight, and the boat on the river.

- `.docs/re/spy/verify.py` runs every patch against a control from the same snapshot, twice, and reads the fields back from the panel. It needs the snapshots `spy_play`, `spy_slash` (a Switch Blade alongside) and `spy_heli` (helicopter overhead).
- Start VICE with the number pad on port 1. To press port 2's button from a script, set `JoyDevice2` to 2, `KeySetEnable` to 1 and `KeySet1Fire` to a key code, then post that key.
- To test cars without waiting two and a half minutes, write `$FF` to `$4D12`. To crash, hold right.
- The helicopter comes only after the first lap. Writing 1 to `$DD` brings it at once.
- The options keys and F1, F3 and F7 are read from the keyboard matrix and need a held key: 0.3 s for J, K, N and E, 0.7 s for the function keys. Keys pressed while the tune plays at KEY OR JOY are lost.

## Not confirmed

- An Expert game was not played. That its bonus cars come every 20,000 points and that all traffic slots are open from the start is read from the code.
- The slippery steering in the snow season is read from the code (`$872C`). The season's colours were seen.
- Doctor Torpedo was seen in slot 3 with every slot forced on. That a Novice game has none until its third lap follows from the code and was not played that far.
- The patches were tested on a PAL machine in Novice games only.
