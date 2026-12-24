# Ghostbusters trainer: notes for coding agents

Read the [repository guidelines](../../AGENTS.md) first. The addresses, the code behind each patch and the evidence are in [docs/Ghostbusters.md](../../docs/Ghostbusters.md). This file has only what is particular to this trainer.

## Files

| File | Contents |
|---|---|
| `Game/GhostbustersGame.cs` | The definition: signatures, values, cheats, buttons and help lines |
| `Program.cs` | Opens the shared window |
| `README.md` | For players. Its tables repeat the names, ranges and help texts of the definition |
| `../../test/FormatCheck/GameChecks.cs` | `Ghostbusters()` runs the buttons against made-up memory |

## Before you change anything

- The balance and starting balance are packed decimal with the **high** pair first. PK energy is packed decimal with the **low** pair first.
- *Start the finale* must never leave the balance below the starting balance: at 9999 PK energy the game forecloses and ends. It also refuses before the city map (scene `$12`), in the finale (`$29`), and while PK energy is patched or frozen.
- `Restock` finds the bait flag by its position in `Equipment.Items`. Keep the order, or change both.
- Traps have no bit in the equipment byte `$6D`, only counters.

## Testing

`.\Run.ps1 -Test` needs no emulator. With `gb_title.bin` and `gb_map.bin` in `.data` it also checks the definition against real game memory. They hold the title screen and the city map.

- The program is one file that stays in memory, so an address found in any scene holds in all of them.
- The status line (Space on the map) prints power, traps and men, which is the quickest way to confirm a write.

## Not confirmed

- The count of ghosts in the laser confinement system (`$6C`) was only read in the code, and car types 0 to 2 are presumed to follow the shop's order. The trainer uses neither.
