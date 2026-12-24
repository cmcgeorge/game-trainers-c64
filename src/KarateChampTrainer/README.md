# Karate Champ trainer

A cheat program for Karate Champ (Data East, 1985) on the Commodore 64, running in the VICE emulator. It stops the round clock, keeps the opponent from scoring and turns any scoring blow into a win.

## Start it

The game isn't included. The trainer was made with `KARATECH.D64`, the Cyberpunx `+1` release (SHA-256 starts `4d86626d`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Karate Champ" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space at the intro. Leave infinite time OFF for the trainer; it is a switch you move with the joystick, not a Y or N question.
2. During the demonstration press any key for the option menu.
3. Space changes the highlighted line and Return accepts it. The last Return starts the game.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Stop the round clock | The 30-second round timer stays frozen. |
| Opponent can't score | Red's kicks and punches never land on White. |
| One-hit round win | Any scoring strike by White immediately awards two full points and wins the round. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Win current round | Gives White two full points (4 half-points) and clears Red's points. |
| Reset round clock to 30 | Sets the round timer back to 30 seconds. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| White score | 0 to 9,900 | First two digits of White's score, kept in hundreds. |
| Red score | 0 to 9,900 | First two digits of Red's score, kept in hundreds. |
| Round clock | 0 to 30 | Seconds left in the round (starts at 30). |
| White half-points | 0 to 4 | Half-points scored this round (0 to 4, where 4 is two full points and wins the round). |
| Red half-points | 0 to 4 | Red's half-points scored this round (0 to 4). |
| Match wins | 0 to 99 | Matches won by White. |
| Stage / Dan | 1 to 12 | Current stage, counting from 1. |

## Worth knowing

- The cheats help **White**, the player in port 2. Red is the computer or a second player.
- Hold fire **before** you push a direction. The other way round, you move instead of striking.
- Four half-points win a round. A blow scores one or two.
- The score boxes hold only the first two digits, so they count in hundreds.
- During a fight F7 pauses, F5 turns the sound on or off and F1 quits to the demonstration.

## More

- [Strategy guide](../../docs/KarateChamp_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/KarateChamp.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
