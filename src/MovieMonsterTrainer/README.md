# The Movie Monster Game trainer

A cheat program for The Movie Monster Game (Epyx, 1986) on the Commodore 64, running in the VICE emulator. It stops the monster tiring, keeps its special powers charged and can count a film's objective as done.

## Start it

The game isn't included. The trainer was made with `Movie Monster Game.d64`, the Nostalgia `+2` release (SHA-256 starts `8c86bc83`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "The Movie Monster Game" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space at the intro.
2. In the menu, move down to START GAME and press Return. Leave its two cheats at NO for the trainer.
3. On the marquee, push left or right to pick the monster, the city or the action, and up or down to change it.
4. Fire starts the film. Fire again skips the trailers.

The trainer connects **when the film starts**, and waits again when it ends. The marquee and the cinema are a different program.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited endurance | Nothing wears the monster down. |
| Unlimited special actions | Screaming, the monster's weapon and atomizing never run out. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Full endurance | Fills the endurance bar. |
| Recharge special actions | Scream, weapon and atomize power back to 100. |
| Objective met | Counts this film's objective as done, so leaving the city earns the bonus. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 999,999 | The score in the panel. |
| Endurance | 1 to 255 | The bar in the panel; 255 is full. The monster dies when it runs out, and recovers slowly between attacks. |
| Hunger | 0 to 255 | Lunch films only. Every bite brings it down; the bite that would take it below zero leaves you full. |
| Scream power | 0 to 100 | Each scream uses some. At none the monster can't scream. |
| Weapon power | 0 to 100 | For the monster's own weapon: fire, goo, laser, web or the sonic weapon. |
| Atomize power | 0 to 100 | For the atomize action. |

## Worth knowing

- Leaving the city at any edge ends the film. It pays a bonus only once the objective is met, so use *Objective met* before you walk out.
- The Nostalgia menu's endurance cheat shows here as "partly on". It stops the bar falling, but a monster that is already weak can still die. Switch on *Unlimited endurance* for the rest.
- Hunger matters only in Lunch films.
- Fire does the action shown in the panel. To choose another, hold fire, push up or down, and let go.

## More

- [Strategy guide](../../docs/MovieMonster_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/MovieMonster.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
