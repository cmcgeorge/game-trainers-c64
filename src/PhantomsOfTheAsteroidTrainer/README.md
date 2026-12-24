# Phantoms of the Asteroid trainer

A cheat program for Phantoms of the Asteroid (Mastertronic, 1985) on the Commodore 64, running in the VICE emulator. Besides the usual unlimited supplies it has a live map of the whole asteroid, and a click on the map takes you there.

## Start it

The game isn't included. The trainer was made with `phantoms.d64`, the Nostalgia release (SHA-256 starts `53628d0d`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Phantoms of the Asteroid" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. The disk opens with a menu of its own cheats: unlimited fuel, energy and oxygen, all switched on at first. Leave them, or switch them off there or in the trainer.
2. Start the game. Up is thrust, left and right move, and fire shoots.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited fuel | The jet pack never runs dry. |
| Unlimited oxygen | Take as long as you like. |
| Unlimited energy | Creatures, falling debris and firing cost nothing. |
| Energy beams can't kill you | Touching a beam normally ends the game at once, however much energy you have. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Refill everything | Full fuel, energy and oxygen. |
| Go to the next uranium | Teleports to the nearest piece you haven't collected. You pick it up by standing on it. |
| Collect all the uranium | Takes every remaining piece at once, without points, and starts the escape timer. |
| Go to the exit | Teleports onto the exit pad. With all the uranium collected, this wins the game. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Fuel | 0 to 90 | Used by the jet pack. |
| Energy | 0 to 165 | Lost to creatures, debris and firing. The game ends at zero. |
| Oxygen | 0 to 82 | Runs down steadily. The game ends at zero. |
| Score | 0 to 9,999,999 | Your score. |
| Top score | 0 to 9,999,999 | Redrawn after your next game. |
| Creatures shot | 0 to 9,999 | The counter on the panel. |
| Uranium left to find | 0 to 36, shown only | Out of 36. Use the buttons on the right to change it, so that the pieces and the panel stay in step. |
| Escape timer | 1 to 65,535 | Counts down once you have all the uranium, 50 to the second. Reach the exit before it ends. |

## The Map tab

The Map tab shows the asteroid, you, the uranium, fuel, energy and oxygen still to be found, and the exit. Click an open part of the cave to go there. The game has to be running and not paused: it is the game that makes the move.

## Worth knowing

- The vertical coloured beams kill you whatever your energy is. Switch on *Energy beams can't kill you* before teleporting around.
- The exit does nothing until all 36 pieces of uranium are collected. Then the escape timer starts, and you have to reach the exit before it runs out.
- *Collect all the uranium* gives no points. Picking the pieces up yourself earns 10,000 each.
- Uranium left to find can't be typed in, because the pieces, the panel and the number have to change together. Use the buttons.

## More

- [Strategy guide](../../docs/PhantomsOfTheAsteroid_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/PhantomsOfTheAsteroid.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
