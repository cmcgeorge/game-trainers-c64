# 1943: One Year After trainer

A cheat program for 1943: One Year After (Greve Graphics / American Action, 1986) on the Commodore 64, running in the VICE emulator. It keeps your planes and your loops, makes you invincible, fires for you, silences the enemy's guns and flies you straight to the next carrier.

This is not Capcom's 1943: The Battle of Midway. It is a Swedish shoot-'em-up that came out a year before the official conversion, and was later sold again as '43: One Year After.

## Start it

The game isn't included. The trainer was made with the tape image `1943.T64`, a one-file copy with no intro and no cheat menu (SHA-256 starts `bbe8b099`). Put yours in the `.game` folder under the same name.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer 1943 -Play -Numpad
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. `-Numpad` makes the number pad the joystick in port 2: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have a joystick set up in VICE. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. The game loads straight to its title screen and score table. Press fire.
2. Your plane waits over the big 1943 lettering. Move the joystick or press fire again and it flies on to the first carrier.
3. The game lands the plane, shows the stage number on the deck and takes off again. From there you are flying.

Space flies a loop. RUN/STOP (Esc in VICE) pauses the game, and moving the joystick carries on.

The trainer connects by itself once the title screen is up. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Unlimited lives | Being shot down never takes a plane away. This is the game's own hidden cheat. |
| Invincibility | Enemy planes, their bullets and POW signs pass through your plane. |
| Unlimited loops | Flying a loop never uses one up. |
| Autofire | Hold the fire button down to keep shooting. |
| Enemies hold their fire | Enemy planes never shoot. They can still ram you. |
| Bombers go down with one hit | The big bomber takes one hit instead of three. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Refill lives and loops | Three planes and three loops, with their symbols drawn at the right of the screen. |
| Fly to the next carrier | Over open sea: brings the next aircraft carrier into view, where the stage ends. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Score | 0 to 99,999 | Shown at the top right. The game counts in tens and stops adding at 99,990. |
| Top score | 0 to 99,999 | First place in the table on the title screen. It shows the next time the table is drawn, after a game ends. |
| Lives | 1 to 3 | Planes left, counting the one you are flying. The game never has more than three. |
| Loops | 0 to 3 | Loops left. Every landing and every lost plane brings them back to three. |
| Stage | 0 to 999 | The number painted on the deck at the last landing. The next landing adds one. |
| Pace (higher is slower) | 1 to 255 | A delay that sets how fast the planes and bullets move, yours included. A game starts at 140, and from the second lap of the map the game halves it three times a lap. |

## Worth knowing

- *Unlimited lives* is the switch the game's own cheat sets. If you type the hidden code on the title screen and press `!`, it shows here as on. The [strategy guide](../../docs/1943_Guide.pdf) says more about it.
- With *Unlimited lives* your plane still blows up and you start again from the same spot. *Invincibility* stops the hit itself.
- The plane and loop symbols at the right are drawn only when one is lost or won, so a number set on the Values tab doesn't show at once. *Refill lives and loops* redraws them.
- *Fly to the next carrier* works over open sea and refuses while an island or a ship is still scrolling in, or just after a take-off. The little plane on the map at the left doesn't jump with you. It catches up when the map starts its next lap.
- The number at the top left of the game screen is a copy of the top score made when a game ends with a new entry in the table, so it lags behind *Top score*.
- *Pace* changes your plane's speed as much as the enemy's. The sea scrolls at the same speed whatever it is set to.

## More

- [Strategy guide](../../docs/1943_Guide.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/1943.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
