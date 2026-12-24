# Commando trainer

A cheat program for Commando (Elite Systems, 1985) on the Commodore 64, running in the VICE emulator. It keeps Super Joe alive, keeps him in grenades, quietens the enemy and takes him to the gate at the end of an area, or straight through it.

## Start it

The game isn't included. The trainer was made with `Commando.t64`, a one-file copy with no intro (SHA-256 starts `61c5187a`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer Commando -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. The game loads straight to its title screen. This copy has no intro and no cheat menu of its own.
2. Press fire to start.
3. The space bar throws a grenade.

The trainer connects by itself once the title screen is up. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited men | Losing a man never takes one off the count. |
| Invincibility | Bullets, grenades and enemy soldiers pass straight through Super Joe. |
| Safe trenches and water | Super Joe walks across trenches and the river instead of falling in. |
| Unlimited grenades | Throwing a grenade doesn't use one up. |
| Soldiers hold their fire | Enemy soldiers stop shooting and throwing grenades. Touching one still kills. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Finish this area | Jumps to the gate at the end of the area, opens it and sends Super Joe through. |
| Go to the gate | Puts the gate a few steps ahead, with the whole of the last battle still to fight. |
| Refill grenades | Gives Super Joe 99 grenades. |
| Nine men | Sets the men on the panel to nine. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 999,900 | Kept in hundreds, so it is rounded down to a multiple of 100. The panel catches up the next time you score. |
| High score | 0 to 999,900 | Top of the score table, also kept in hundreds. The panel shows it when the next man starts. |
| Men | 1 to 9 | As the panel counts them: 1 is your last man. The panel catches up when a man is lost or won. |
| Grenades | 0 to 99 | The panel catches up with your next throw. |
| Rows to the gate | 1 to 165 | How far the area still has to scroll, in rows of the map: 175 or 166 at the start and 0 at the gate. Set it and take a step forward, and the screen jumps there. |
| Gate soldiers to come | 0 to 20 | Soldiers still to pour out of the gate at the end of the area. At 0 the area is won as soon as none of them is left on screen. |
| Area | shown only | The game counts 0, 1, 3 for the three areas and carries on with 4, 5, 7 for the second time round. Use Finish this area to move on. |

## Worth knowing

- *Invincibility* doesn't cover the ground. Trenches and the river in the 2nd area and the trenches beside the walls in the 3rd still kill unless *Safe trenches and water* is on as well. With both on, nothing in the game can kill Super Joe.
- *Soldiers hold their fire* stops rifles and thrown grenades, including the motorcyclist's on the bridge. Mortar shells and bazooka rockets still come, and walking into a soldier still costs a man.
- *Finish this area* works anywhere in an area. Press it twice more and you have seen all three; after the third the game starts again from the first.
- After *Go to the gate*, or after setting *Rows to the gate*, nothing moves until you push the joystick up. After setting *Rows to the gate* yourself, the area's fixed objects (grenade boxes, prisoners, bunkers) stop appearing until a man is lost. *Go to the gate* takes care of that.
- Setting *Gate soldiers to come* to 0 in the middle of an area ends it on the spot, wherever Super Joe is standing. *Finish this area* does the same and shows the gate first.
- The panel is redrawn only when something changes. *Refill grenades* and *Nine men* update it at once; numbers typed on the Values tab show up later.
- The Values tab shows leftovers on the title screen before the first game: 202,000 points and 32 men are what memory holds until a game starts.
- The game has no pause key. VICE's own pause is Alt+P.

## More

- [Strategy guide](../../docs/Commando_Guide.pdf): how to play and win without the trainer, maps of all three areas, and the game's own cheats and POKEs.
- [How the game works inside](../../docs/Commando.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
