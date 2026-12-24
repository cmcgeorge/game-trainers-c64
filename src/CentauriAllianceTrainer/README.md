# Centauri Alliance trainer

A cheat program for Centauri Alliance (Brøderbund, 1990) on the Commodore 64, running in the VICE emulator. It protects and pays for the whole party, and has a live map of wherever you are that you can click to go anywhere on it.

## Start it

The game isn't included. The trainer was made with six disks, `caboot.d64` (SHA-256 starts `1eaa2276`) and `carost1.d64` to `carost5.d64`. Put yours in the `.game` folder under the same names.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Centauri Alliance" -Play
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. The game is played from the keyboard, so it needs no joystick. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space to skip the cracker's intro and the story, then wait for the game to finish loading: about two minutes at normal speed. Warp mode helps.
2. Only when the game asks for the ROSTER disk, attach `carost1.d64` (Alt+8 in VICE).
3. Choose Begin to start at Lunabase.
4. At Alliance HQ, Band loads characters. Type `ALLIES` for the ready-made party, or use Create to make your own.

The trainer connects by itself when the game asks for the ROSTER disk. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| The party can't be hurt | Blows, shots and psionic attacks in battle do no harm, nor do the hazardous floors some maps have. |
| Unlimited PSI | Psionics and technical abilities cost nothing, and work even with no PSI points left. |
| One-hit kills | Any blow, shot or psionic attack that does damage kills the foe it hits. |
| Unlimited ammunition | Guns, power packs and thrown weapons never run out, and guns never jam for want of rounds. |
| Free shopping and training | The Armory, the Academy and the Bio-Maintenance technicians take no credits. You still get what you pay for. |
| No random encounters | Fights no longer start at random as the party walks. Battles that are part of the story still happen. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Heal and revive the party | Brings back the dead and the stunned, and fills everyone's LIFE and PSI to their maximum. |
| Give everyone 999,999 credits | Fills every member's credits. Mechanoids and aliens carry none, so they are left alone. |
| Ready everyone for training | Clears the experience every character still needs, so the Academy will train them now. |
| Reveal this map | Marks every square of the current map as seen, so the game's own map (V) shows all of it. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| LIFE, members 1 to 8 | 0 to 999 | The member's LIFE points. At 0 the member dies. The roster (press 0) shows the new number. |
| PSI, members 1 to 8 | 0 to 999 | The member's PSI points, spent on psionics and technical abilities. The roster (press 0) shows the new number. |
| Credits, member 1 | 0 to 999,999 | Money carried by the first member. Shops can pool everyone's credits, so one rich member can pay for the party. |
| Points north | 0 to 15 | How far north of the reference marker (the south-west corner) the party stands. A change shows when the party next turns or steps; the Map tab moves the party at once. |
| Points east | 0 to 15 | How far east of the reference marker the party stands. A change shows when the party next turns or steps. |
| Facing | 0 to 3, shown as a word | 0 north, 1 east, 2 south, 3 west. A change shows when the party next turns or steps. |
| Planet or port | a name, shown only | Where the starship last set the party down. Travel by starport to change it. |

## The disks

The game asks for its disks by number, and the file names don't match:

| The game asks for | Attach |
|---|---|
| ROSTER disk | `carost1.d64` |
| SCENARIO Disk 1 | `carost4.d64` |
| SCENARIO Disk 2 | `carost5.d64` |
| SCENARIO Disk 3 | `carost2.d64` |
| SCENARIO Disk 4 | `carost3.d64` |

Wait for each load to finish before you swap. A disk changed in the middle of a load leaves the game with wrong data.

## The Map tab

The Map tab shows the map the party is on: walls, doors, events, teleports, hazards and the squares where a fight can start. Click a square to go there. It works while the party is walking around, not in Alliance HQ, in a battle or on a character's sheet. Whatever is on the square happens as if you had walked in.

## Worth knowing

- The game's ESC is the C64's ← key, which is End on a PC keyboard in VICE. The PC's Esc is RUN/STOP.
- Seven ports have a door marked on the Map tab that you should stay out of. The game looks for that building on a part of the disk that doesn't exist, and asks for the ROSTER disk for ever. Save first if you are curious.
- `carost5.d64` and `carost3.d64`, in the set this trainer was made with, have lost the shops, stairs and story of Scenarios 2 and 4. Their maps are intact, but those places can't be played properly.
- Experience counts **down**. At 0 the Academy will train the character, and *Ready everyone for training* takes everyone there.
- *One-hit kills* isn't available until a battle is loaded, and *No random encounters* isn't available during one. Both come back by themselves.
- A change to the party's position or facing shows when the party next turns or steps.

## More

- [Clue book](../../docs/CentauriAlliance_ClueBook.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/CentauriAlliance.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
