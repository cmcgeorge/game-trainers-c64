# Pitfall Adv trainer

A cheat program for Pitfall Adv (Mark D. Rejhon, 1986) on the Commodore 64, running in the VICE emulator. It forgives wrong answers, opens the doors without the key, accepts any word at the puzzle, and can type the right answers for you.

**This is not Activision's Pitfall!.** The image `PITFALLA.T64` holds a different game with a similar name: a short adventure written in BASIC, in which you answer sixteen questions by typing a word. This trainer is for that game and does nothing for the Activision one.

## Start it

The game isn't included. The trainer was made with `PITFALLA.T64` (SHA-256 starts `d3269815`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Pitfall Adv" -Play
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. The game is played from the keyboard, so `-Numpad` isn't needed. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. The game starts by itself and shows `HELLO` for about seven seconds.
2. Press RETURN at `*PRESS RETURN TO START*`.
3. Type `YES` at `1.WALK AHEAD?` and press RETURN. Every screen after that ends in a numbered question.

The trainer connects as soon as the program has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Wrong answers don't end the game | A losing answer at question 3, 5, 7, 8, 9, 10, 12, 14 or 16 is taken as the right one, and the game goes on. |
| The doors open without the key | Question 16 lets you in even if you left the key behind at question 15. |
| Any word solves the puzzle | Whatever you type at WHAT WORD is accepted, and you walk on to the crown. |
| Every treasure counts at the end | The final score lists the ring, the diamond and the money, 500 points each, whether you picked them up or not. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Type the right answer | Types the answer that goes on at the question on screen and presses RETURN. At WANT TO PLAY AGAIN it types YES. |
| Shorten every walk | Cuts the four walking scenes to one step each. A walk already under way finishes at its old length. |
| Restore the walks | Puts the four walks back to 20, 30, 42 and 20 steps. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Jungle walk (steps) | 1 to 99 | The walk after question 1. The game sets 20 steps, about 9 seconds. A new number counts from the next time the walk starts. |
| Tunnel walk (steps) | 1 to 99 | The walk after question 4. The game sets 30 steps, about 8 seconds. |
| Cavern walk (steps) | 1 to 99 | The walk after question 13. The game sets 42 steps, about 9 seconds. |
| Walk to the crown (steps) | 1 to 99 | The last walk, after the puzzle. The game sets 20 steps, about 10 seconds. |
| Score screen pause | 0 to 9,999 | How long the final score stays on screen, in turns of an empty loop. The game sets 8000, about 20 seconds; 1000 is about 2. |
| Where the game is | shown only | The question on screen, or the BASIC line being run between questions. |

## Worth knowing

- With the first three switches on, no answer can lose. Question 1 still wants `YES`: anything else only asks again.
- *Type the right answer* works while the game waits at a question mark. If you have typed something yourself, delete it first: the game reads the whole line, so the two would run together.
- The game never keeps a score. It prints the lines you have earned, 7,500 points at most, and *Every treasure counts at the end* gets you all of them.
- The game is a BASIC program, and the trainer changes its lines in memory. If you stop it with RUN/STOP and change a line yourself, the trainer no longer recognises it. Load the game again.
- To undo a cheat, switch it off before closing the trainer.

## More

- [Strategy guide](../../docs/PitfallAdv_Guide.pdf): every question and its answer, the score, and the loopholes BASIC leaves open.
- [How the game works inside](../../docs/PitfallAdv.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
