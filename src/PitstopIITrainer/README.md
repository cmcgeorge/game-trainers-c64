# Pitstop II trainer

A cheat program for Pitstop II (Epyx, 1984) on the Commodore 64, running in the VICE emulator. It gives Driver 1 endless fuel and everlasting tyres, stops cars colliding and freezes the clock.

## Start it

The game isn't included. The trainer was made with the tape image `PITSTOP2.T64`, the Remember `+4` release (SHA-256 starts `ca03f659`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Pitstop II" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space at the intro. On the page that follows, Space reads the instructions and RUN/STOP (Esc in VICE) starts the game.
2. Press Space at the title picture. Then press N for the normal game, or T for Remember's own trainer and N for each of its four questions. This trainer works with either.
3. On the setup screen move between the lines with up and down, change them with left and right, and press fire on START THE RACE.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited fuel | Driver 1's fuel tank stays at 72 and never runs dry. |
| Tyres never wear or burst | Driver 1's tyres stay fresh and never blow out on kerbs or in collisions. |
| No fuel tank explosion in the pits | Overfilling the fuel tank in the pit lane will not blow it up. |
| No car collisions | Cars pass cleanly through each other without spinning out or damaging tyres. |
| Freeze the race clock | Stops the lap and race timer from advancing. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Full pit service (fuel and tyres) | Refills Driver 1's fuel to 72 and puts four fresh tyres on the car. |
| Empty opponent's fuel | Drains Driver 2's fuel tank to zero. |
| Advance Driver 1 to final lap | Sets Driver 1's completed laps to one short of the finish. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Fuel (Driver 1) | 0 to 72 | Driver 1's fuel gauge on the top screen (0 empty to 72 full). |
| Fuel (Driver 2) | 0 to 72 | Driver 2's or the computer car's fuel gauge on the bottom screen. |
| Front-left tyre wear | 0 to 6 | 0 is a fresh black tyre, 6 is worn yellow, and 7 bursts it. |
| Rear-left tyre wear | 0 to 6 | 0 is a fresh black tyre, 6 is worn yellow, and 7 bursts it. |
| Front-right tyre wear | 0 to 6 | 0 is a fresh black tyre, 6 is worn yellow, and 7 bursts it. |
| Rear-right tyre wear | 0 to 6 | 0 is a fresh black tyre, 6 is worn yellow, and 7 bursts it. |
| Laps completed (Driver 1) | 0 to 9 | Laps finished so far by Driver 1. |
| Laps completed (Driver 2) | 0 to 9 | Laps finished so far by Driver 2. |
| Race length (laps) | 3 to 9 | Total laps required to finish the race (3, 6 or 9). |

## Worth knowing

- The fuel, tyre and tank cheats are for **Driver 1**, the top half of the screen. They don't help the computer or a second player.
- *No car collisions* and *Freeze the race clock* apply to both cars.
- A tyre goes from 0 (black) to 6 (yellow), and 7 bursts it.
- *Advance Driver 1 to final lap* works only after the race has started.
- Driver 1's joystick goes in port 2 and Driver 2's in port 1.

## More

- [Strategy guide](../../docs/PitstopII_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/PitstopII.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
