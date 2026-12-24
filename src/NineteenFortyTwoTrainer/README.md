# 1942 trainer

A cheat program for 1942 (Elite Systems, 1986) on the Commodore 64, running in the VICE emulator. It keeps your plane and its wingmen in the air, hands out rolls and power-ups whenever you want them, and skips stages.

## Start it

The game isn't included. The trainer was made with `1942.D64`, the trainer version by The BAM International (SHA-256 starts `76ed617d`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer 1942 -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. The disk loads straight to the title screen, which takes turns with the high-score table.
2. Press fire to play.
3. Or push the joystick in any direction for the release's own trainer. There, left adds lives and right lowers the stage you start on. Fire takes you back to the title screen, and fire again starts the game. This trainer works either way.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

In the game, fire shoots once for each press and Space rolls the plane.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited lives | Losing a plane never takes one away. |
| Invincibility | Enemy planes and bullets pass through your plane. |
| Unlimited rolls | Rolling never uses a roll up, and the ROLLS row stays lit. |
| Wingmen can't be shot down | The two escort planes survive every collision and bullet. |
| Keep power-ups after losing a plane | The triple shot and the wingmen are still there when the next plane takes off. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Refill rolls | Gives back all three rolls and lights the ROLLS row. |
| Triple shot | Fits the third gun, as the POW on stages 24, 20, 16, 12, 8 and 4 does. |
| Call wingmen | Brings in the two escort planes, as the POW on stages 22, 18, 14, 10, 6 and 2 does. |
| Smart bomb | Blows up every enemy plane on screen, as the POW on stages 23, 19, 15, 7 and 3 does. |
| Skip to the next stage | Ends this stage and starts the next one from the carrier, without costing a plane. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 9,999,999 | The seven figures at the top left. Every 100,000 points bring another plane, up to six. |
| Lives | 1 to 99 | Planes left, counting the one in the air. The row shows three at most and is redrawn when you lose a plane or roll. |
| Rolls | 0 to 3 | Rolls left. The row is redrawn when you roll or lose a plane. |
| Stages left | 1 to 24 | The number in LAST 24 STAGE: 24 is the first stage and 1 the last. A new number decides what a POW gives at once, and the map when you next lose a plane. Finish the stage instead and you go on to the one after it. |
| Triple shot | 0 to 1 | 1 fires three bullets at a time and does double damage to the bigger planes. Freeze it at 1 to keep it for good. |

## Worth knowing

- The stages count down. `LAST 24 STAGE` is the first and `LAST 01 STAGE` the last, and after that the game starts again at 24.
- On this disk the ROLLS row goes dark after your first roll or lost plane, and the rolls come back by themselves after every third. That is a slip in the release, not the trainer. *Unlimited rolls* keeps three rolls and keeps the row lit.
- *Skip to the next stage* shows `LIVES LEFT` as if a plane had been lost, but the count is the same as before. The triple shot and the wingmen go unless *Keep power-ups after losing a plane* is on.
- The buttons other than *Refill rolls* need a plane in the air. During a message, or while the plane explodes, they tell you to wait.
- Wingmen and the triple shot don't fly together. While wingmen are there the game puts the triple shot aside, and so does the *Triple shot* button. It comes back when they leave at the end of the stage.
- With wingmen the game leaves two or three planes out of every attack wave, because the wingmen need their sprites. The `SHOOTING DOWN` percentage still counts them, so the stage bonus is lower.
- *Smart bomb* gives 50 points for each small plane. The bigger planes blow up without points, as they do with the game's own bomb.
- The high score at the top right follows the score only when the game adds points to it.
- To undo a cheat, switch it off before closing the trainer. Closing it leaves the game as it is.

## More

- [Strategy guide](../../docs/1942_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/1942.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
