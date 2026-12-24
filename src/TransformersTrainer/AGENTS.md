# Transformers trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/Transformers.md](../../docs/Transformers.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/TransformersGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `Transformers()` runs the buttons against made-up memory |

## Before you change anything

- The bars on screen (`$8EF6`, `$8EF0`, `$8EF3`) follow the real values a step behind. Read and write the real ones.
- Strength is 16-bit with the **high** byte first: the whole part, then a fraction. A repair writes both bytes.
- Each Autobot has its own maximum for each bar, in tables indexed by `$C868`. A number above 4 there means that no Autobot is in play, and the repair refuses.
- The three `SBC #$00` patches rely on the `SEC` just before them, and on the `BCS` just after always being taken.
- This release has no cheats of its own, so there are no shared bytes to keep.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `tf_title.bin`, `tf_play.bin` and `tf_over.bin` in `.data` it also checks the definition against real game memory. They hold the game before it starts, in play and after it has ended. The trainer recognises all three.

- The clock can be set close to 30:00 to test the time limit quickly: at 29:57 the game ended within eight seconds without the patch.

## Not confirmed

- What the once-a-minute check at `$93CB` does with its list at `$9450`. The trainer doesn't change it.
