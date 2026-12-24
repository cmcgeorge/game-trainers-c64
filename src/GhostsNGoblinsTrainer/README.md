# Ghosts 'n Goblins trainer

A cheat program for Ghosts 'n Goblins (Elite Systems, 1986) on the Commodore 64, running in the VICE emulator. It keeps Sir Arthur alive and in his armour, stops the clock and gives him the weapon you want.

## Start it

The game isn't included. The trainer was made with `GHOSTNG1.D64`, the Remember `+7` release (SHA-256 starts `49d2f846`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Ghosts 'n Goblins" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space at the intro, and again at the page of instructions.
2. Press H for the plain game, which asks only whether to reset the high scores. Or press T for Remember's own cheats, which include a starting weapon, a starting level and a level skip on the Commodore key. This trainer works with either.
3. Press fire on the title screen.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited lives | Dying or running out of time never takes a knight away. |
| Invincibility | Monsters, projectiles and traps pass right through Sir Arthur. |
| Keep steel armour | Taking a hit never strips Arthur down to his boxers. |
| Freeze the stage clock | The countdown at the top left stops ticking. |
| Keep current weapon | Weapon pickups will not replace the weapon you carry. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Restore steel armour | Puts Arthur back in steel armour if he was knocked down to his boxers. |
| Reset clock to 3:00 | Sets the stage countdown back to three minutes. |
| Equip sword | Gives Arthur the fast-flying sword (weapon 3). |
| Equip shield | Gives Arthur the shield (weapon 5), the best weapon against the dragon. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 999,900 | Kept in hundreds, so it is rounded down to a multiple of 100. |
| High score | 0 to 999,900 | Top score on the table, also kept in hundreds. |
| Lives | 0 to 99 | Remaining knights. The row of helmets updates when a life is lost or gained. |
| Clock (mss) | 0:00 to 9:59 | Minutes and seconds left on the stage clock, for example 300 for 3:00. |
| Weapon | 1 to 5 | 1 lance, 2 torch, 3 sword, 4 axe, 5 shield. |
| Stage | 0 to 3 | 0 graveyard and forest, 1 ice palace and village, 2 clouds and fire bridge, 3 caverns and castle. |

## Worth knowing

- Arthur dies when the clock reaches 0:00, even with *Invincibility* on. Switch on *Freeze the stage clock* as well, or *Unlimited lives*.
- *Keep steel armour* only matters without *Invincibility*, which stops hits from landing at all.
- The sword and shield are the names this release uses. The arcade game calls the sword a dagger.
- The row of helmets is redrawn when a life is won or lost.
- Four of Remember's cheats are the trainer's own: lives, time, invincibility and keeping your weapon. Any you answer Y show as on here.

## More

- [Strategy guide](../../docs/GhostsNGoblins_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/GhostsNGoblins.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
