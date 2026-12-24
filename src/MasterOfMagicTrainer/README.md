# Master of Magic trainer

A cheat program for Master of Magic (Mastertronic, 1985) on the Commodore 64, running in the VICE emulator. It keeps body and mind full, kills with one blow, and takes you to the Amulet of Immortality, to the pedestal, or straight to the ending.

## Start it

The game isn't included. The trainer was made with `Masmagic.d64`, the Remember `+2` release (SHA-256 starts `a0c870c5`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Master of Magic" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Press Space at the intro.
2. On the page that follows, Space shows the instructions and RUN/STOP (Esc in VICE) starts the game.
3. Answer N to both questions to leave unlimited body and mind to the trainer.
4. Fire leaves the demonstration and starts the game.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited body strength | Monsters' blows, and the potion that halves body strength, do you no harm. |
| Unlimited mind | Casting costs nothing, a spell kept going costs no more, and the potion that halves your mind does nothing. |
| One-hit kills | Any melee strike or offensive spell slays the target monster at once. |
| Freeze the game clock | Stops the clock at the top right. The game has no time limit, so this only matters if you are timing yourself. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Refill body and mind | Restores body and mind to 30/30. |
| Empower hero | Raises attack, defense and dexterity to 200. |
| Claim the Amulet of Immortality | Places the Amulet of Immortality directly into your inventory. |
| Teleport to the Amulet chamber | Moves you to where the Amulet lies, guarded by the Minotaur (31, 150). |
| Teleport to the pedestal | Moves you beside the black pool (119, 150). Put the Amulet down here to win. |
| Finish the quest | Thelric takes his Amulet and sends you home: the game's own ending. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Body strength | 0 to 30 | Your physical health. At zero the game ends. Only potions bring it back. |
| Max body strength | 1 to 30 | The most a healing potion can bring your body strength up to. |
| Mind | 0 to 30 | Your power to cast spells. Each spell costs some, and a spell kept going, such as the Magical Shield, keeps costing more. |
| Max mind | 1 to 30 | The most a potion that restores mind can bring it up to. |
| Attack power | 0 to 255 | Base melee strike power before weapon bonuses (starts at 18). |
| Defense rating | 0 to 255 | Reduces incoming monster blows (starts at 40). |
| Dexterity | 0 to 255 | Hit accuracy in combat (starts at 25). |
| Cavern X | 0 to 255 | Where you stand across the caverns (123 at the start). The four levels lie side by side, 32 squares wide each. A new value moves you at once, so choose open floor. |
| Cavern Y | 0 to 255 | Where you stand the other way (148 at the start). A new value moves you at once, so choose open floor. |

## Worth knowing

- The menu across the middle of the screen shows what you can do. Move its flashing cursor with the joystick and press fire. It starts on RUN, and more choices appear as you go.
- To win, put the Amulet down beside the black pool at 119, 150. You begin at 123, 148, which is close but isn't the place.
- The buttons that move you or the Amulet, or finish the quest, work only during a game.
- Weapons work from the right hand.
- Remember's two questions are the same changes as the trainer's body and mind cheats, so answer Y and they show as on.

## More

- [Strategy guide](../../docs/MasterOfMagic_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/MasterOfMagic.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
