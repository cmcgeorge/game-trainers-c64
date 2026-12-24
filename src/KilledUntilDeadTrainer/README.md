# Killed Until Dead trainer

A cheat program for Killed Until Dead (Accolade, 1986) on the Commodore 64, running in the VICE emulator. It stops the clock, opens every phone and bedroom, makes the suspects tell the truth, and can simply name the murderer.

## Start it

The game isn't included. The trainer was made with `Killed_Until_Dead_1986_Accolade_cr_EMU.d64`, with The Ignorance's menu (SHA-256 starts `cb06f884`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Killed Until Dead" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. **Make a copy of the disk image first.** The game writes your progress to it.
2. Press Space at the intro, then Return on The Ignorance's menu.
3. On the title screen press Space, choose one of the four difficulty levels, and pick a mystery.

The trainer connects by itself on the title screen. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Freeze the game clock | Stops the 12:00 PM to midnight clock from advancing, and removes the time penalties from viewing rooms, phone tips and camera mistakes. |
| Bypass phone passwords | Every suspect answers the telephone at once without asking for a password. |
| Safe room break-ins | You can break into any room even when its alarm is ringing or a suspect is inside, and any trap choice succeeds. |
| Maximum suspect cooperation | Sets cooperation to 5/5 whenever you question a suspect, so anyone who knows a fact tells the truth instead of lying. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Rewind clock to 12:00 PM | Resets the clock display to 12:00 PM and the half-hour slot to 0. |
| Unlock all phones and clear alarms | Unlocks all five suspects' phone passwords and clears every room alarm and phone hang-up timer. |
| Reveal mystery solution | Shows the killer, victim, weapon and room for the mystery currently in memory. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Time slot | 0 to 23, shown as a time | Half-hour slot from 0 (12:00 PM) to 23 (11:30 PM). Suspects move and plant clues on the half-hour, and the murder happens at 24 (midnight). Use Rewind clock to 12:00 PM to reset both the clock display and this slot. |
| Suspect cooperation | 0 to 5 | How cooperative the suspect currently on the phone is, from 0 to 5. Suspects only tell the truth when this is 4 or 5. |
| Primary killer | a suspect, shown only | The culprit you must accuse to solve the case. |
| Primary victim | a suspect, shown only | The intended victim of the primary murder plot. |
| Primary weapon | a weapon, shown only | The murder weapon in the primary plot. |
| Primary room | a room, shown only | The room where the primary murder will take place. |
| Secondary plotter | a suspect, shown only | In the seven mysteries with a second plot, the one behind it; in the others, the same as the primary killer. |
| Secondary victim | a suspect, shown only | The intended victim of the secondary plot. |

## Worth knowing

- The switches can say they aren't available until a case is open, because the main part of the game is only loaded then.
- *Reveal mystery solution* names the killer, victim, weapon and room. To win you must still phone the killer and accuse them, and choose the motive yourself.
- Seven of the 21 cases have a second plot. Only the primary one counts when you accuse someone.
- With the clock frozen nobody moves, and a suspect who hung up or a room whose alarm went off stays shut, because those waits are counted by the same clock. *Bypass phone passwords* and *Safe room break-ins* ignore the waits.
- If a reset damages the suspects' file on the disk, press F3 on The Ignorance's menu to restore it.

## More

- [Strategy guide](../../docs/KilledUntilDead_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/KilledUntilDead.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
