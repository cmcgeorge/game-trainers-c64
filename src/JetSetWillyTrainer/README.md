# Jet Set Willy trainer

A cheat program for Jet Set Willy (Software Projects, 1985) on the Commodore 64, running in the VICE emulator. It makes the mansion harmless, stops the clock, and lists every room with the items left in it and a button to go there.

## Start it

The game isn't included. The trainer was made with the tape image `JETSETW1.T64`, the Commo Bam `+3` release (SHA-256 starts `5e40ca0d`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Jet Set Willy" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. The scrolling message waits for Space.
2. Three questions follow: Unlimited lives, Stop time and Sprite collision. Answer N to leave them to the trainer.
3. On the title screen press Return.
4. Left and right walk and fire jumps.

The trainer connects by itself on the title screen. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited lives | Losing a life no longer takes a Willy away. |
| Guardians can't hurt you | Willy walks through everything that moves: guardians, arrows and Maria. |
| Hazards can't hurt you | The deadly scenery that doesn't move becomes harmless, and Willy walks through it. |
| Survive any fall | Willy can drop any distance and land safely. |
| Stop the clock | Time stands still, so the game never reaches 12:00. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Send Maria to bed | Maria leaves the Master Bedroom, as she does when you pick up the 50th item. |
| Turn back the clock | Sets the clock to 7:00:00, the time the game starts. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Spare lives | 0 to 10 | The dancing Willies under the panel. Lose a life with none left and the game is over. A smaller number shows after the next life is lost. |
| Items collected | 0 to 80 | Out of 80. Maria leaves the Master Bedroom when a pick-up brings this to 50; a number set here doesn't move her, so use Send Maria to bed. The panel shows it after the next pick-up. |
| Clock (hhmmss) | 0:00 to 11:59:59 | The time on the panel. Type it as one number, for example 93000 for 9:30:00. The game starts at 7:00:00 and ends at 12:00:00. |

## The Rooms tab

Rooms lists all 60 rooms and the items left in each. *Go* takes Willy there, onto the nearest floor that no guardian or arrow can reach. Seven rooms have no such floor. The trainer says so when you go to one, and Willy should move off at once.

## Worth knowing

- The keys A to L pause the game, which is easy to do by accident. Space carries on.
- After losing a life Willy starts where he came into the room. If that place kills him again and again, switch on the cheats or use Rooms to go elsewhere.
- Maria leaves the Master Bedroom when a pick-up makes the count exactly 50. A number typed in doesn't move her; *Send Maria to bed* does.
- If Willy is in the bedroom when you send her away, she stays, and can still kill him, until he leaves the room and comes back.
- There is no ending. With Maria gone Willy can reach the bed, and nothing happens.
- The number of items on the panel changes at the next pick-up, and a smaller number of lives shows after the next one is lost.

## More

- [Strategy guide](../../docs/JetSetWilly_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/JetSetWilly.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
