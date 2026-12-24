# Ghostbusters trainer

A cheat program for Ghostbusters (Activision, 1984) on the Commodore 64, running in the VICE emulator. It catches every ghost, keeps the men, backpacks and traps topped up, and brings on the finale when you are ready for it.

## Start it

The game isn't included. The trainer was made with `Ghostbusters.d64` (SHA-256 starts `7e3bfc52`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Ghostbusters" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 1: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. On the title screen press F1.
2. Type a name and press Return, then answer N to the account question.
3. In the shop, press fire to lift an item, push right to the car and press fire to drop it. You can't leave without at least one trap.
4. On the map, drive next to a flashing red building and press fire.

The trainer connects by itself once the game has loaded, on the title screen. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Never miss a ghost | Firing the trap always catches the ghost, wherever it is. |
| Men can't be slimed | A missed ghost no longer puts a man out of action. |
| Safe to cross the streams | Crossing them no longer costs two men and all your power. |
| Backpacks never drain | Keep the streams on as long as you like. |
| Traps are never used up | No need to go back to headquarters to empty them. |
| PK energy never rises | Stops both the steady rise and the jumps when ghosts reach Zuul. The finale won't come until you turn this off. |
| Marshmallow Man can't squash you | Walk straight past him into Zuul's temple in the finale. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Restock the team | Three men, full backpacks, five empty traps and five bait. |
| Make me rich | Sets your balance to $999,999. |
| Start the finale | Raises PK energy to 9990, and your money if you don't have enough to face Zuul. |

Below them, **Equipment in the car** has a box to tick for each item: PK energy detector, Image intensifier, Marshmallow sensor, Ghost bait, Ghost vacuum, Laser confinement system. Items added here take up no cargo space.

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Money ($) | 0 to 999,999 | Your bank balance. The finale only starts if it is at least your starting balance. |
| Starting balance ($) | 0 to 999,999, shown only | What you began with. You need at least this much when the city's PK energy peaks. |
| City's PK energy | 0 to 9,999 | At 9999 the Gatekeeper and Keymaster meet at Zuul and the finale begins. Freeze it low for an endless game. |
| Men left | 0 to 3 | You need two to bust a ghost. |
| Backpack power (%) | 0 to 99 | Drains while the streams are on. |
| Empty traps | 0 to 9 | Traps ready to use. |
| Traps owned | 0 to 9 | How many are emptied for you at headquarters. |
| Ghost bait | 0 to 99 | Press B during a marshmallow alert to use one. |

## Worth knowing

- The joystick goes in **port 1**. Nearly every other game here uses port 2.
- The finale only comes if your balance is at least what you started with. *Start the finale* tops it up for you. It works once you are out on the city map.
- *PK energy never rises*, or a frozen PK energy, also holds the finale back. The button tells you which one to turn off.
- The game shows backpack power, empty traps and men only when you press Space on the map.

## More

- [Strategy guide](../../docs/Ghostbusters_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/Ghostbusters.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
