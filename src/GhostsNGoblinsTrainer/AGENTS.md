# Ghosts 'n Goblins trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/GhostsNGoblins.md](../../docs/GhostsNGoblins.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/GhostsNGoblinsGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `GhostsNGoblins()` runs the buttons against made-up memory |

## Before you change anything

- Four of the five patches use Remember's bytes. Keep them. *Keep steel armour* is the trainer's own.
- Weapon 3 is the sword and 5 the shield, after this release's own question. Earlier versions of the trainer and guide said dagger and cross.
- The score and high score are kept in hundreds with the high pair first. The clock is two bytes, minutes then seconds.
- Armour is `$40` for steel, `$80` for boxers and `$C0` for dead. Each hit adds `$40`, and the armour patch makes that 0.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `gng_title.bin`, `gng_play.bin` and `gng_play_yyy.bin` in `.data` it also checks the definition against real game memory. They hold the title screen, play, and play with Remember's cheats on.

- To test lives without fighting, set the clock to 0:01 and wait.

## Not confirmed

- The patches were compared with a control run on level 1 only. The same bytes were seen in place on level 3, so they should hold on the others.
