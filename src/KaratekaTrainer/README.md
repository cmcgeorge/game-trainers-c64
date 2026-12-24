# Karateka trainer

A cheat program for Karateka (Brøderbund, 1984) on the Commodore 64, running in the VICE emulator. It keeps your energy up and your opponents' down, and gets you safely past the hawk and the palace gate.

## Start it

The game isn't included. The trainer was made with `Karateka.d64`, the Remember `+3` release (SHA-256 starts `ed7a8157`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Karateka" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space to read the instructions, or RUN/STOP (Esc in VICE) to start.
2. Press fire at the Brøderbund logo, and E for the fast loader.
3. Answer N to the three cheat questions to leave them to the trainer.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited energy | Blows and the hawk no longer cost arrows, and the hawk can't kill you. |
| Opponents can't recover | The blue arrows no longer grow back between blows. |
| One-hit kills | The first blow that lands finishes the opponent. |
| The palace gate can't fall on you | Only matters inside the palace, where the gate drops on anyone who walks under it. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Refill your energy | Your arrows back up to your maximum. |
| Full strength | Your maximum back to at least 14, as at the start, and your arrows refilled. |
| Weaken the opponent | Leaves the opponent one arrow, so the next blow that lands finishes him. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Your energy | 1 to 28 | The red arrows. While you avoid being hit they grow back, one at a time, up to your maximum. |
| Your maximum energy | 1 to 28 | 14 at the start. Each new guard takes one from you and adds one to his own. Freeze it to stop that. |
| Opponent's energy | 1 to 28 | The blue arrows. At least 1: the game only lets a blow finish an opponent who still has an arrow. |
| Opponent's maximum energy | 1 to 28 | What the opponent's arrows grow back to. |

## Worth knowing

- Leave the disk in the drive. The game loads each part of the palace as you reach it.
- *The palace gate can't fall on you* says it isn't available until you are in the palace hall. That is normal: the gate's code is only in memory there.
- Energy can't be set below 1. In this game a fighter with no arrows left who is still standing can't be finished off.
- Each new guard takes one arrow from your maximum and adds one to his. Freeze your maximum to stop that.
- Without *Unlimited energy*, stay in a fighting stance near the hawk. If it catches you standing, it kills you outright.
- There are no extra lives. When you die, the game starts again from the cliff.
- Remember's three questions make the same changes, so any you answer Y show as on here.

## More

- [Strategy guide](../../docs/Karateka_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/Karateka.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
