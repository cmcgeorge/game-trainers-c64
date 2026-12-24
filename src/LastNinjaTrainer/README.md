# The Last Ninja trainer

A cheat program for The Last Ninja (System 3, 1987) on the Commodore 64, running in the VICE emulator. It keeps Armakuni's lives and health, fells guards with one blow and fills his pouch with shurikens and smoke bombs.

## Start it

The game isn't included. The trainer was made with four disk sides, `LNINJA1A.D64` (SHA-256 starts `62944c42`) to `LNINJA1D.D64`. Put yours in the `.game` folder under the same names.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "The Last Ninja" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Start with side A. Triad's menu offers limited lives on or off and a level to start on. Leave both alone: the trainer's switch does the same as turning limited lives off, and a game started on a later level can't be finished, because you have no pouch to put things in.
2. When the game asks for another side, attach the next image in drive 8 (Alt+8 in VICE) and press fire.

The trainer connects by itself once the game itself has loaded. The dot under its title turns green when it has. It stays connected when you change disks.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited lives | Dying in traps, water or combat never subtracts a life. |
| Unlimited health | Enemy strikes and projectiles never reduce Armakuni's health bar. |
| One-hit kills | Any blow you land immediately defeats the opposing guard. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Refill health | Restores Armakuni's health bar to 32. |
| Defeat current guard | Sets the opposing guard's damage taken to 32. |
| Stock 99 shurikens and smoke bombs | Sets both shurikens and smoke bombs to 99. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Lives | 1 to 99 | Remaining ninjas. |
| Health | 1 to 32 | Armakuni's health bar (1 to 32). |
| Enemy damage taken | 0 to 32 | Damage dealt to the current guard (0 full health to 32 defeated). |
| Screen number | 1 to 30 | Current screen within the level (1 at the start of the level). |
| Shurikens | 0 to 255 | Remaining throwing stars once collected. |
| Smoke bombs | 0 to 255 | Remaining smoke bombs once collected. |

## Worth knowing

- RUN/STOP, which is Esc on a PC keyboard, costs you a life. It isn't pause: that is F7.
- Triad's own lives cheat makes the same change as *Unlimited lives*, so the trainer shows its switch as on when you use it. You can turn it off there too.
- The published `POKE 30855,165` does the same job as *Unlimited lives*, but with other bytes. With the POKE in place the trainer says that its own switch isn't available.
- Shurikens and smoke bombs have to be picked up before you can throw them. *Stock 99* sets only how many you have.
- Space changes weapon, and F3 and F5 change the object in your hand.

## More

- [Strategy guide](../../docs/LastNinja_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/LastNinja.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
