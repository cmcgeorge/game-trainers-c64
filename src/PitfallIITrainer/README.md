# Pitfall II: Lost Caverns trainer

A cheat program for Pitfall II: Lost Caverns (Activision, 1984) on the Commodore 64, running in the VICE emulator. It makes the creatures harmless, protects the balloon and the score, and takes Harry straight to Rhonda, the Raj diamond, Quickclaw or any cross you name.

## Start it

The game isn't included. The trainer was made with `PITFALL2.T64`, the Remember release `PITFALL II+` (SHA-256 starts `f3e6e3d5`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Pitfall II" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 1: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space at the intro.
2. At the instructions press RUN/STOP (Esc in VICE), or Space to read them first.
3. Press fire at the title picture. Remember asks one question, `DO YOU WANT TO BE INVINCIBLE [Y/N] ?`. Answer N and leave it to the trainer, or Y and the trainer shows *Creatures can't hurt Harry* as on.
4. Press F1 to start a game.

The trainer connects by itself once the title picture is up. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Creatures can't hurt Harry | Frogs, bats, condors, scorpions and eels pass through him, and he is never sent back to a cross. |
| Bats can't burst the balloon | Nothing that touches Harry or his balloon ends the ride. |
| The score never goes down | Falls and the flight back to a cross cost no points. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Go to the cross | Takes Harry at once to the cross shown on the Values tab, at no cost in points. Freeze a screen and a level there to go anywhere. |
| Go to Rhonda | Takes Harry to his niece on screen 4, level 6. |
| Go to the Raj diamond | Takes Harry to screen 2, level 15. The diamond is a few steps to his right. |
| Go to Quickclaw | Takes Harry to the lion on screen 1, level 2, which ends the game if Rhonda and the diamond have been found. |
| What is left to find? | Counts the gold bars found and says where the nearest one left is, and where Rhonda, Quickclaw, the diamond and the cave rat are. |

Under the buttons, **Found already** has a box each for Quickclaw, Rhonda and the Raj diamond. Tick one and it is gone from the cavern and counts as found, without its points. The game ends once all three are found and Harry next picks something up.

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 999,999 | A game starts with 4,000 and a perfect one ends with 199,000. |
| Cross: screen | 1 to 8 | The screen of the cross Harry is carried back to, counted from 1 at the left. |
| Cross: level | 1 to 27 | The level of that cross. 1 is the jungle floor and 27 the lowest floor. |
| Harry: screen | shown only | The screen Harry is on, counted from 1 at the left. |
| Harry: level | shown only | The level Harry is on. 1 is the jungle floor; 28 and 29 are the river at the bottom. |

The screens and levels are the ones on the maps in the [strategy guide](../../docs/PitfallII_Guide.pdf).

## Worth knowing

- To go anywhere, type a number for *Cross: screen* and for *Cross: level*, tick Freeze on both and press *Go to the cross*. Freeze matters: while Harry stands on a real cross, as he does when a game starts, the game writes that cross back over anything you set. Untick Freeze afterwards, or every touch will carry Harry back to that place.
- Harry arrives a little way in from the left of the screen, where every real cross is. If there is no floor there he falls from that spot, so pick a level with a floor from the guide's maps. The real crosses are at screen 1 level 1, screen 8 level 5, screen 4 level 8, screen 1 level 14, screen 3 level 27 and screen 6 level 27.
- *The score never goes down* may show as on for a moment during a move. The trainer borrows it so that the trip costs nothing.
- *Go to Rhonda* and *Go to Quickclaw* set Harry down on top of them, so they are found a moment later. The three named buttons leave your cross where it was.
- For the cave rat's 15,000 points, go to screen 2, level 2 in that way and walk right into it. The rat only counts when Harry has come onto its screen from the left, and a move by the trainer counts as that.
- *Creatures can't hurt Harry* doesn't protect the balloon. That is how Remember's cheat works, and the trainer keeps its bytes. Switch on *Bats can't burst the balloon* as well.
- With *Bats can't burst the balloon* on, a ride ends only at the top of the shaft, on level 7. Keep to the far left for the last stretch: the ledge is there, and anywhere else Harry falls all the way back down. The game means you to let a bat burst the balloon to step off half-way up, which is the only way into the closed chambers on screen 6 (gold bars at levels 7, 11, 15, 23 and 24). Switch the cheat off for those, or freeze the cross at screen 6 and one of those levels and press *Go to the cross*.
- The river at the bottom of the cavern has no way out. The game expects an eel to send Harry back to his cross, so with harmless creatures he stays there. Press *Go to the cross*.
- The move buttons need a game in play and not paused. They work from anywhere, in the air and in the water too.
- After a touch the music turns slow and sad. That is the game: the next treasure brings the tune back.
- Ticking a found box gives no points and does not end the game by itself. Untick it and the treasure is back the next time its screen is drawn.

## More

- [Strategy guide](../../docs/PitfallII_Guide.pdf): the whole cavern mapped, the route, how to play for a perfect score, and the game's own tricks.
- [How the game works inside](../../docs/PitfallII.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
