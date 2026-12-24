# Spy Hunter trainer

A cheat program for Spy Hunter (Bally Midway / Sega, 1984) on the Commodore 64, running in the VICE emulator. It keeps the cars coming, makes the car and the boat impossible to wreck, loads the special weapons and puts them on one fire button.

## Start it

The game isn't included. The trainer was made with `SPYH.D64`, a disk copy of the Sega cartridge that opens with "The Umbria Cracking Service presents" (SHA-256 starts `e3bc9a99`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "Spy Hunter" -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 1, which is the port this game steers from: 8 and 2 to speed up and slow down, 4 and 6 to steer, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. The screen stops at THE UMBRIA CRACKING SERVICE PRESENTS with a cursor in the corner. Press Return twice.
2. After the title the game plays a demonstration. Press the joystick button, and wait for the tune to end.
3. At KEY OR JOY press J for the joystick or K for the keyboard.
4. At NOVICE OR EXPERT press N or E. A van drives up and unloads your car.

The trainer connects by itself once the game has loaded. The dot under its title turns green when it has.

## The second fire button

Spy Hunter wants two buttons. The joystick in port 1 steers and fires the machine guns. Oil and smoke are on the button of a second joystick in port 2, and with `-Numpad` nothing is plugged in there. You can:

- switch on *Special weapons on the fire button* in the trainer, so one button does both;
- give port 2 a keyset joystick in VICE (Settings, Input devices, Joystick) and use its fire key;
- or play on the keyboard: press K at KEY OR JOY, then I and K speed up and slow down, J and L steer, A fires and Z works the special weapons. The game takes one key at a time.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited cars | A crash after the timer has run out no longer takes a car from the reserve. |
| No crashes | Nothing wrecks your car or boat: trees, water, collisions, gunfire, bombs or tyre slashers. Drive off one side of the screen and you come back on the other. |
| Freeze the free-car timer | The counter that starts at 999 stops, so crashes stay free for as long as it is on the panel. |
| Unlimited special weapons | Oil, smoke and missiles are never used up. A crash still takes them away. |
| No penalty for hitting civilians | Wrecking a civilian or the weapons van no longer stops the score for a couple of seconds. |
| Special weapons on the fire button | The port 1 button works the oil and smoke as well as the guns, for playing without a second joystick. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Load all special weapons | Gives you missiles, oil and smoke, 255 of each, as if all three weapons vans had called. |
| Restart the free-car timer | Puts 999 back on the timer and makes crashes free again. |
| Fill the reserve | Puts six cars in reserve, the most the game allows. |

The buttons do nothing during the demonstration. Start a game first.

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 999,999 | Six digits. The panel shows the new figure when points are next added. |
| High score | 0 to 999,999 | Shown on the options screen. It follows the score as soon as the score passes it. |
| Free-car timer | 0 to 999 | Counts down from 999. Until it reaches 0 a crash costs nothing. Once it has run out, use the button to start it again. |
| Cars in reserve | 0 to 6 | Spare cars, shown on the panel once the timer has run out. With 0 the next crash ends the game. |
| Missiles | 0 to 255 | For the helicopter. The van loads three at a time. |
| Smoke screen | 0 to 255 | One is used for every moment the button is held. The van loads 255. |
| Oil slick | 0 to 255 | One is used for every moment the button is held. The van loads 255. |

## Worth knowing

- The panel shows the timer or the reserve cars, never both. The cars appear when the timer has run out, and the Values tab then shows the timer as "run out".
- With *No crashes* on you can leave the road altogether, cross the bridge that is out and drive the car along the river. To get the boat you still have to enter a boathouse.
- *Unlimited special weapons* keeps what you have. It doesn't give you any: dock with a van, or press *Load all special weapons*.
- Each press of the special-weapons button changes between oil and smoke when you carry both. Missiles go off by themselves when you hold fire with the helicopter in range.
- A high score makes the game hand out bonus cars: one at 20,000 and one for every 10,000 after that (every 20,000 in an Expert game), up to six. Setting the score far ahead fills the reserve.
- F7 pauses, F1 starts the game again and F3 goes back to the options. Hold the key for half a second.

## More

- [Strategy guide](../../docs/SpyHunter_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/SpyHunter.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
