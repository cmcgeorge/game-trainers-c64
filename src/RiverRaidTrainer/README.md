# River Raid trainer

A cheat program for River Raid (Activision, 1984) on the Commodore 64, running in the VICE emulator. It keeps the jets and the fuel coming, lets you fly through whatever you choose, and clears the river ahead at a click.

## Start it

The game isn't included. The trainer was made with `RIVERRAI.D64`, Remember's release `River Raid +5 & Highscore-Saver` (SHA-256 starts `1c8a5754`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "River Raid" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 1: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space at the intro and again at the Firebird and Activision picture. Three pages of instructions follow: Space turns the page and RUN/STOP (Esc in VICE) leaves them.
2. Remember's menu offers five cheats of its own. Move with the cursor keys, change an answer with Return, and press Return on `START THE GAME`. This trainer works whatever you answer.
3. On the title screen, F3 chooses one of the eight games (they differ in the bridge you start at and in one or two players) and F1 starts it.
4. Press fire or move the joystick to take off.

The trainer connects by itself when the title screen appears. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited jets | Bringing out a new jet never takes one from the reserve. |
| Unlimited fuel | The fuel gauge stops falling. |
| Fly through enemy craft | Ships, helicopters, balloons and jets pass through you. You can still shoot them, and what they fire still hits. |
| Fly through bridges | A bridge you haven't shot lets you through. It isn't destroyed, so it doesn't count as passed. |
| Fly over the river banks | Touching land no longer destroys the jet. |
| Nothing destroys the jet | Banks, bridges, enemy craft and enemy fire all leave the jet flying. Craft and bridges it touches blow up, for no points. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Refuel | Fills the tank. |
| Nine jets in reserve | Gives the player who is flying nine jets in reserve, the most the game allows, and shows it on the panel. |
| Clear the river | Blows up every enemy craft on screen. Bridges and fuel depots are left alone, and nothing is scored. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Jets in reserve | 0 to 9 | The number beside PLANES. The panel itself catches up the next time a jet is lost or won; the button on the Cheats tab changes both at once. |
| Fuel | 0 to 255 | 255 is a full tank. The warning sounds below 64 and the jet comes down at 0. |
| Score | 0 to 9,999,990 | The score of the player who is flying, kept in tens. The game ends the moment it would pass 9,999,990, so leave some room. |
| Bridge | 1 to 9,999 | The number beside BRIDGE: the next bridge to destroy. |
| River section | 1 to 80 | How far down the river the game takes you to be. It decides how scarce fuel is and what the enemy does, from the next stretch of river drawn. It stops rising at 80. |
| Jets in reserve (other player) | 0 to 9 | The waiting player's jets in a two-player game. |
| Score (other player) | 0 to 9,999,990 | The waiting player's score in a two-player game. The panel shows it when their turn comes. |

## Worth knowing

- *Unlimited jets* shows 4 beside PLANES in a new game instead of 3, because the first jet isn't taken from the four you start with either.
- *Unlimited fuel* holds the gauge where it is. Press *Refuel* first if it is low.
- With *Fly through bridges* on, shoot the bridges anyway. One you only fly through isn't counted, and after a crash the next jet starts back before it.
- With *Nothing destroys the jet* on, flying into a bridge destroys it and moves you on, but scores nothing. Shoot it for the 500 points.
- *River section* is the game's real measure of difficulty and *Bridge* is the number it shows. Setting the section to 1 makes the next stretch of river as gentle as the start; a high one brings jets, tanks that fire and shooting helicopters at once.
- Setting the score to its maximum ends the game at the next thing you shoot. That is the game's own rule.
- In a two-player game the values and buttons follow whoever is flying.
- Remember's menu stops its high-score saver when you answer yes to any of its cheats. The trainer's switches don't, so RUN/STOP with RESTORE (Esc with Page Up in VICE) still writes the scores to the disk image.

## More

- [Strategy guide](../../docs/RiverRaid_Guide.pdf): how to play and win without the trainer, a map of the first ten sections of the river, and the game's own cheats and exploits.
- [How the game works inside](../../docs/RiverRaid.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
