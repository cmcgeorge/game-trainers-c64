# Kung-Fu Master trainer

A cheat program for Kung-Fu Master (Data East / US Gold, 1985) on the Commodore 64, running in the VICE emulator. It keeps Thomas alive, stops the clock, makes every blow a knockout and sends him to any floor.

## Start it

The game isn't included. The trainer was made with `KUFU!FAC.D64`, the FAC release (SHA-256 starts `dacf2f9f`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Kung-Fu Master" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. At FAC's prompts, press N for "Prepare for disk" and N for "Infinite lives".
2. During the demonstration, press Space for the options screen.
3. Press Return for one player, type a difficulty from 1 to 5 and press Return, then press Return again to start. The difficulty is also the floor you begin on.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited lives | Dying never reduces your remaining lives. |
| Unlimited energy | Grapplers, knives, projectiles and bosses deal no damage. |
| Freeze the stage clock | The 2000-unit countdown never ticks down. |
| One-hit kills (enemies and bosses) | A single punch or kick defeats any enemy or floor guardian. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Refill energy and time | Restores full player energy (36) and resets the clock to 2000. |
| Weaken floor boss | Drops the current boss's energy to 1 so the next hit finishes him. |
| Set floor 1 | The first floor, guarded by the Stick Fighter. |
| Set floor 2 | The second floor, guarded by the Boomerang Thrower. |
| Set floor 3 | The third floor, guarded by the Giant. |
| Set floor 4 | The fourth floor, guarded by the Black Magician. |
| Set floor 5 | The fifth floor: Mr. X, and Sylvia. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Lives remaining | 0 to 7 | Reserve lives for Player 1. A new game starts with 2. |
| Player energy | 0 to 36 | Thomas's health bar. Standard full energy is 16; values up to 36 extend the bar. |
| Stage timer | 0 to 7,999 | Four-digit stage countdown. Each floor starts at 2000 (maximum 7999). |
| Player 1 score | 0 to 999,999 | Six-digit score for Player 1. |
| High score | 0 to 999,999 | Top score shown on the status bar. |
| Current floor | 1 to 5 | The floor being played (1 to 5). The floor buttons set this and the floor Thomas starts again on, which is what makes a jump work. |
| Player 1 saved floor | 1 to 5 | The floor Player 1 starts again on after losing a life. |
| Difficulty (starting floor) | 1 to 5 | The difficulty level from the options screen, which is also the floor a new game starts on. A change counts from the next new game. |

## Worth knowing

- The floor buttons take effect the next time Thomas loses a life. If he climbs the stairs first, he goes to the floor after the one you chose.
- A normal full bar is 16 energy. *Refill energy and time* gives 36, the most the bar can show.
- The stage timer accepts at most 7999. The game treats anything higher as run out.
- Lives, score and saved floor are player 1's.
- During play, Space switches fire between kicks and punches, F7 pauses and F1 quits to the demonstration.

## More

- [Strategy guide](../../docs/KungFuMaster_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/KungFuMaster.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
