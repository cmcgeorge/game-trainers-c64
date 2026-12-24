# Karateka trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/Karateka.md](../../docs/Karateka.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/KaratekaGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `Karateka()` runs the buttons against made-up memory |

## Before you change anything

- Every energy field has a minimum of 1. At 0 the game ignores all further blows, so the fight could never end. `GameChecks` enforces it.
- `$A000` to `$BFFF` is replaced on every level. The gate patch at `$B9B4` includes its neighbouring instructions so that it can only match on level 2. Elsewhere its state is Unknown, and that is right.
- Three of the four cheats use the bytes that Remember's questions write. Keep them.
- Remember also changes `$B9E2` and `$BAF9`. Those affect only how the arrows drain once the gate has killed you, and the trainer leaves them alone on purpose.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `kara_title.bin`, `kara_start.bin`, `kara_palace.bin` and `kara_start_yyy.bin` in `.data` it also checks the definition against real game memory. They hold the title screen, the first guard and the palace, and the first guard again with Remember's cheats on.

- Keep the disk attached during a test, because levels load as you go.
- Test the gate patch inside the palace. It can't be seen working anywhere else.

## Not confirmed

- Nothing outstanding. Only the Remember release was examined.
