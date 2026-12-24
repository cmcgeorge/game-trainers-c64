# Transformers trainer

A cheat program for Transformers (Denton Designs / Ocean, 1985) on the Commodore 64, running in the VICE emulator. It keeps your Autobots' shields, firepower and strength up and takes away the 30-minute limit.

## Start it

The game isn't included. The trainer was made with `Transformers.d64`, the Mr Z release (SHA-256 starts `d856f088`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Transformers" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space at Mr Z's message.
2. The five Autobots appear at the bottom, and the clock starts at once. Push left or right to choose one and press fire to send it in.

The trainer connects by itself as soon as Mr Z's message appears. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited shields | Hits, and running out of strength, no longer wear the shields down. |
| Unlimited firepower | Shoot as often as you like. |
| Unlimited strength | Moving no longer tires your Autobot. |
| No time limit | At 30:00 the clock starts again from 0:00 instead of ending the game. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Repair this Autobot | Fills the three bars of the Autobot in play to its own maximum. |
| Turn back the clock | Sets the clock to 0:00, so you have the full 30 minutes again. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 9,999,999 | Seven digits. |
| Shields | 1 to 127 | The red bar. Hits wear it down, and at none the Autobot is destroyed. It doesn't come back by itself. |
| Firepower | 0 to 127 | The green bar. Every shot uses one; at none your Autobot can't fire. |
| Strength | 0 to 127 | The blue bar. Moving uses it and standing still brings it back, up to the Autobot's own maximum. At none the shields start to drain. |
| Clock (mmss) | 0:00 to 29:59 | Minutes and seconds played, for example 1230 for 12:30. The game ends at 30:00. |

## Worth knowing

- On the panel the red bar is shields, the green one firepower and the blue one strength.
- Strength comes back while you stand still. Shields and firepower don't. *Repair this Autobot* fills all three to that Autobot's own maximum, which differs from one to the next.
- At no strength the shields drain, and at no shields the Autobot is destroyed.
- With *No time limit* the clock goes back to 0:00 at 30:00 and the game carries on.
- Fire shoots only once your Autobot has moved and faces a direction.

## More

- [Strategy guide](../../docs/Transformers_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/Transformers.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
