# Raid Over Moscow trainer

A cheat program for Raid Over Moscow (Access Software, 1984) on the Commodore 64, running in the VICE emulator. It stops the countdown, keeps your aircraft, men and discs, and jumps to any stage.

## Start it

The game isn't included. The trainer was made with `Raid Over Moscow [REM].d64`, the Remember release (SHA-256 starts `0902428e`). Put yours in the `.game` folder under the same name. It was also tested with `Raid Over Moscow [The Radiating Rader].d64` (`d9e0d05d`); start that one with `-Disk`.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Raid Over Moscow" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. On the Remember disk, press Space to leave the intro. Wait until it offers `/`, press that, and a few seconds later it asks four cheat questions. Answer N to leave them to the trainer. The other disk has no questions.
2. On the title screen, F1, F3 and F5 choose the difficulty.
3. Space switches between the map and the hangar. In the hangar, fire lifts, up is thrust, and F7 opens the door once you are off the ground.
4. On the map, steer your squadron to the flashing launch site.

The trainer connects by itself once the game itself has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited aircraft and men | Losing a plane or a soldier no longer uses one up. |
| Squadron never shrinks | Being shot down doesn't send you back to the hangar for more planes. |
| Unlimited discs | Throw as many as you like at the robot. |
| Stop the countdown | The missiles never land. The clock jumps back to the full time limit and stays there. |
| No crashes in the hangar | Planes pass through the walls. If you fly off one side you come back on the other. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Jump to: Missile silo | Attack the launch site. |
| Jump to: Defence centre | The battle outside the Kremlin. |
| Jump to: Reactor room | The disc duel with the robot. |
| Jump to: Victory scene | The final explosion. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 999,900 | Kept in hundreds, so it is rounded down to a multiple of 100. |
| Aircraft / men | 0 to 9 | Everything you have left. The same number is your men in the two Moscow stages. |
| Aircraft launched | 0 to 9 | Planes out of the hangar and in the attack, shown in white. Keep it no higher than your aircraft. |
| Discs | 0 to 10 | Ammunition in the reactor room. |
| Time limit (mmss) | 0:00 to 9:59 | Minutes and seconds allowed for this launch, for example 957 for 9:57. The countdown is this minus the time already used. |

## Worth knowing

- The jump buttons only work on the map screen. They use shortcuts the programmers left in the game.
- Leave the controls alone for a minute and the game goes back to its title screen. That isn't a crash.
- Left at the title screen the game runs a demonstration, and ignores the function keys until that ends.
- Remember's questions and the trainer's cheats are the same changes, so a question answered Y shows as on here.
- A joystick in port 1 acts as the Space bar when you press its fire button.

## More

- [Strategy guide](../../docs/RaidOverMoscow_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/RaidOverMoscow.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
