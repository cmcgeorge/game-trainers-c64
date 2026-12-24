# Kane trainer

A cheat program for Kane (Mastertronic, 1986) on the Commodore 64, running in the VICE emulator. It keeps your lives, arrows and bullets, stops the ride's clock, and gets you past the gunfight and the ride.

## Start it

The game isn't included. The trainer was made with `Kane.d64`, the ACI release (SHA-256 starts `2810f8ad`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Kane" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Let it load at **normal speed**, without warp mode.
2. On the title screen press fire to start, F1 to practise or F7 for the scores.

The trainer connects by itself on the title screen. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited lives | Gunshots, falls from the horse and running out of time no longer cost a badge. |
| Unlimited arrows and bullets | The bird hunt then goes on until 39 birds get home. |
| Stop the ride clock | Take as long as you like to reach the end of the ride. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Nine lives | Sets your badges to nine. |
| Refill arrows / bullets | Ten arrows in the bird hunt, or ten bullets in the gunfight. |
| One bad guy left | In the gunfight: the next bad guy you shoot is the last. |
| Finish the ride | In the ride: the end is a few strides away. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 99,999,999 | The panel catches up the next time you earn points. |
| Lives | 0 to 9 | The badges. Each round starts with none: the bird hunt gives one for every three birds you shoot (four in the second round, five in the third). |
| Arrows / bullets | 0 to 10 | Arrows in the bird hunt, bullets in the gunfight. The hunt ends when the arrows run out. |
| Birds shot | 0 to 30 | In the bird hunt. Each bird you shoot sets your lives to this number divided by three (four, five). |
| Ride clock (mss) | 0:00 to 9:59 | Minutes and seconds left to finish the ride, for example 140 for 1.40. Run out and you lose a life. |
| Round (0-2) | 0 to 2 | 0 is the first. Later rounds ask for more birds per life. Finish the train chase in round 2 to see the ending. |

## Worth knowing

- If it stops at `READY.` with a black border, warp mode was on while it loaded. Reset VICE and load it again.
- Your badges are your lives, and you earn them in the bird hunt: one for every three birds in the first round, four in the second, five in the third. Every bird you hit works the number out again, so set lives after the hunt.
- The game redraws the badges only when one is won or lost. A number you set shows up then.
- With *Unlimited arrows and bullets* the bird hunt goes on until 39 birds have got home.
- *One bad guy left* works only in the gunfight, and *Finish the ride* only on the ride.

## More

- [Strategy guide](../../docs/Kane_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/Kane.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
