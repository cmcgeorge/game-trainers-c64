# Spy Hunter (Bally Midway / Sega, 1984)

The Commodore 64 conversion of Bally Midway's arcade game, which Sega published on cartridge. Image examined: `SPYH.D64`, SHA-256 `e3bc9a99…`, a one-file disk copy of that cartridge (`SPYH`, 93 blocks) that opens with `THE UMBRIA CRACKING SERVICE PRESENTS`. The cartridge header is still in memory at `$8000`: the `CBM80` mark and the text `09/14/84,VER-1.1,(C)1983 BALLY`. The release has no cheat menu.

The intro stops with a cursor in the top left corner. It is the cartridge copy's disk check with the disk commands removed: what is left reads a line from a file that was never opened, so the KERNAL reads the keyboard instead. Press Return twice and the game starts. During the demonstration press the joystick button, wait for the tune to end, then press `J` (joystick) or `K` (keyboard) and `N` (Novice) or `E` (Expert).

Nothing is loaded after the game starts. The program is at `$8000`-`$BFFF` and is the same on the title screen, on the road and on the water. Its variables are in zero page and at `$4D00`-`$4DCB`.

Everything below was read from the code and confirmed in the running game, except where it says otherwise.

## How the variables were found

The score routine at `$A8A1` adds an entry of the table at `$A893` to `$E0`-`$E2` in decimal mode, copies the score to `$02`-`$04` when it is the higher, and compares its top byte with `$4D06` to hand out a bonus car. The panel is redrawn every frame by `$A95D`: a weapon icon for each of `$F6`-`$F9` that is not zero, and then either the timer at `$4D01`-`$4D02` or one car for each of `$4D15`, depending on `$4D12`. The timer itself is counted down at `$A319`, and the code that takes a car away is at `$9A32`.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$E0`-`$E2` | Score, six digits. Printed when points are added | packed decimal, low pair first |
| `$02`-`$04` | High score, shown on the options screen | packed decimal, low pair first |
| `$4D01`-`$4D02` | Free-car timer. Starts at 999 and loses 1 every fourth game tick while `$E3` is not zero (it is zero while the car is inside a weapons van). Only three digits are printed. After 0 it goes on counting, from 9999 down, with the panel showing cars instead; the trainer shows that as "run out" | packed decimal, low pair first |
| `$4D12` | `0` while the timer runs and crashes are free, `$FF` once it has reached 0 | byte |
| `$4D15` | Cars in reserve. The game starts with `1`, adds one at each bonus score up to `6`, and ends when a crash takes it below 0 | byte |
| `$4D06` | Top byte of the next bonus score: `2` (20,000) at the start, then plus `$4D14` each time | packed decimal |
| `$4D13` | `0` in the demonstration, `1` Novice, `2` Expert | byte |
| `$4D14` | The same choice, kept for the bonus cars: `1` or `2` | byte |
| `$4D11` | `1` joystick, `2` keyboard | byte |
| `$F6` | Missiles. A missile van adds 3 | byte |
| `$F7` | Smoke screen. A van sets it to `$FF`; one is used on every tick the button is held | byte |
| `$F9` | Oil slick, likewise | byte |
| `$4D1E` | Which of oil and smoke the next press uses when both are loaded | byte |
| `$49` | What the player is doing: `1` waiting for the van, `2` driving, `3` in a boathouse, `4` in the boat, `0`, `6`, `7`, `8` wrecked | byte |
| `$42`, `$44` | The region of the map and the kind of road now scrolling in | byte |
| `$FA` | Season, `0`-`3`: green, yellow, snow, yellow. In snow and in the boat the steering answers on every other tick only (`$872C`) | byte |
| `$4DCA` | Ticks left of the `NO PTS` penalty | byte |

A game tick is two frames. On a PAL machine the timer takes about two minutes and forty seconds to run out.

### The objects

Eight objects are updated by the loop at `$8A78`. Each has a type at `$A2`+slot (bit 7 set when the slot is free) and a state at `$9A`+slot, and each type has a collision routine and a table of state routines in the table at `$8B35`. Sprite positions are at `$CA`/`$CB`+2×slot.

| Slot | Holds |
|---|---|
| 0 | What the object in slot 1 throws: the helicopter's bomb (`$08`), the Enforcer's shot (`$0A`), Doctor Torpedo's torpedo (`$1A`) |
| 1 | Specials: weapons van (`$01` missiles, `$02` oil, `$03` smoke; `$00` when it only brings a car), helicopter (`$07`), Enforcer (`$09`), puddle on a bridge (`$11`) |
| 2-5 | Traffic. On the road: Road Lord (`$0C`), Switch Blade (`$0D`), civilian cars (`$0E`, `$0F`), motorcycle (`$10`). On the water: Doctor Torpedo (`$12`, slot 3 only) and Barrel Dumpers (`$13`) |
| 6 | The player: car (`$05`) or boat (`$06`) |
| 7 | The player's bullet (`$0B`), or the van that brings the first car (`$15`-`$17`) |

In a Novice game slots 3, 4 and 5 are switched off at the start (`$4D1A`-`$4D1C`) and one is switched on each time the map comes round to region `$1C`. In an Expert game all are on from the start. The helicopter is sent only when `$DD` is not zero, which the first pass of region `$1C` also sees to. The Enforcer is sent once, when the timer reaches 0 (`$A355` sets `$FC`, `$8C1B` spends it).

The weapons van is called when the road is a wide straight (segment `$11`). `$4D16` says which van comes next: smoke first, then oil, then missiles, and round again.

### Points

`$4DC3`-`$4DC9` count events of seven classes, and `$A837` pays them out from the table at `$A893`.

| Class | Points | For |
|---|---|---|
| 1 | 15 | Distance on the water |
| 2 | 25 | Distance on the road |
| 3 | 150 | Road Lord, Switch Blade, Barrel Dumper |
| 4 | 500 | Enforcer |
| 5 | 700 | Helicopter |
| 6 | 1,500 | Reaching a boathouse, and Doctor Torpedo |

Doctor Torpedo's 1,500 was measured in the game (score 11,930 → 13,445 with the boat marked as rammed, including 15 for distance); published tables say 500. While `$4DCA` is counting, all points are thrown away and `NO PTS` is shown.

### What wrecks the car

The player's collision routine at `$99E7` runs every tick. Three characters under the car are turned into terrain codes (`$4D69`, `$4D79`, `$4D71`: left, middle, right), and the car is wrecked when none of them is road (`0`), road edge (`4`) or bridge (`6`, `7`); the boat needs water (`2`, `5`). Code `9` is the boathouse. It is also wrecked when its hit flag `$4D89` is set: by the Enforcer's shot or the helicopter's bomb (`$9B49`), by a collision at very different speeds (`$9CCA`), or when a spin carries it off the top or bottom of the screen (`$9368`). All of these end at `$9A32`, which clears the three weapons, takes a car if `$4D12` is not zero, and starts the explosion.

A Switch Blade does not set the flag. Touching it puts the car into state 5 (`$9C9D`), a spin that lasts until the car leaves the screen.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited cars | `$9A3F` | `CE 15 4D` → `AD 15 4D` | `DEC $4D15` becomes `LDA $4D15` |
| No crashes | `$9A32` | `A2 00 86` → `4C F7 99` | The wreck routine becomes a jump to `$99F7`, which clears the hit flag and returns |
| | `$9C9D` | `85 A0` → `24 A0` | `STA $A0` (start the spin) becomes `BIT $A0` |
| Freeze the free-car timer | `$A336` | `E9 01` → `E9 00` | `SBC #$01` on the timer becomes `SBC #$00` |
| Unlimited special weapons | `$A4AE` | `C6 F9` → `A5 F9` | `DEC` of the oil becomes `LDA` |
| | `$A4C3` | `C6 F7` → `A5 F7` | The same for the smoke |
| | `$8CFB` | `C6 F6` → `A5 F6` | The same for the missiles |
| No penalty for hitting civilians | `$9BAD` | `A9 3C` → `A9 01` | The `NO PTS` count for a wrecked civilian or van is 1 tick, not 60 |
| | `$9C7E` | `A9 3C` → `A9 01` | The same for a motorcycle knocked over |
| Special weapons on the fire button | `$A174` | `AD 00 DC` → `AD 01 DC` | The second button is read from port 1, not port 2 |

With *No crashes* the wreck routine is never reached, so the car also keeps its weapons. A car that leaves the road keeps going, and one that goes off the side of the screen comes back on the other side, because the sprite position wraps. Docking with the weapons van, the boathouses and the boat were all driven with the patch on.

*Unlimited cars* uses the same byte as the published `POKE 39487,173`.

### Evidence

Each pair of runs started from the same snapshot with the same input, and each pair was run twice with the same result. `.docs/re/spy/verify.py` repeats them.

| Test | Without the patch | With it |
|---|---|---|
| Timer run out, 3 cars; steer right into the trees | cars `3` → `2` | cars `3` → `3` (`cars` or `nocrash`) |
| The same, with the hit flag `$4D89` set by hand | cars `3` → `2` | cars `3` → `3` (`nocrash`) |
| A Switch Blade alongside; drive on for 7 s | spins out, cars `3` → `2` | no spin, cars `3` → `3` (`nocrash`) |
| Drive for 3 s | timer `930` → `912` | timer stays `931` (`timer`) |
| Port 2 button held twice for 0.8 s | smoke `255` → `235`, oil `254` → `234` | both stay `255` (`weapons`) |
| Helicopter overhead, 9 missiles, fire held | missiles `9` → `8`, helicopter shot down | missiles `9` → `9`, helicopter shot down (`weapons`) |
| A civilian car marked as hit | `NO PTS` count `54` a quarter of a second later, score still `150` after 1.5 s | count `0`, score `175` → `325` (`civilians`) |
| Port 1 button held for 1 s, oil and smoke loaded | smoke stays `255` | smoke `255` → `231` (`onebutton`) |

Values written and read back from the game's own panel: score `123456` (the panel showed `123506` after the next points), timer `578`, four cars shown as four cars, weapon icons on with a count and off at 0, and a high score of `214365` on the options screen.

### Published POKEs

- `POKE 39487,173` (GameSpot, "unlimited lives") is the trainer's *Unlimited cars*.
- `POKE 35914,255` (GameSpot, "cheat mode", with `SYS 32782`) changes `$8C4A`, the type of the vehicle sent when the timer runs out, from `$09` to `$FF`. The Enforcer then never comes: with the timer set to 10, a 35 s drive met an Enforcer without the POKE and nothing with it. `SYS 32782` is not a start address in this release, whose entry is `$8027` (`SYS 32807`); change the byte with a freezer cartridge or the VICE monitor while the game runs.

### Not confirmed in the running game

- An Expert game: bonus cars every 20,000 points and every traffic slot open from the start are read from the code. All tests were Novice games on a PAL machine.
- That the Enforcer comes only once. It was seen to come after the timer ran out and not in the two and a half minutes before.
- The slower steering in the snow. The season's colours were seen with `$FA` set to 2; the lap from green to yellow was driven.
- The penalty at `$9C7E` for a motorcycle, and that a Road Lord shrugs off bullets (`$9ABB` wrecks it only when its hit count is 2 or more, and a bullet sets 1).
- The left channel at the end of the river, which the map sends back to the start of the river.

## Actions

- **Load all special weapons** writes `$FF` to `$F6`, `$F7` and `$F9`.
- **Restart the free-car timer** writes 999 to `$4D01`-`$4D02` and `0` to `$4D12`.
- **Fill the reserve** writes `6` to `$4D15`.

All three refuse while `$4D13` is `0`, because the demonstration uses the same variables.

## Controls

`$2895` points at the routine that reads the controls: `$A148` for the joystick, `$A9EC` for the keyboard, `$A17F` for the demonstration. The joystick is read from port 1 (`$DC01`), and only the button of port 2 (`$DC00`). The keyboard routine takes one key at a time: `I` and `K` faster and slower, `J` and `L` left and right, `A` guns, `Z` special weapons. `$AA1F` watches `F7` (pause), `F3` (back to the options) and `F1` (start again); each must be held for 10 ticks.

## The map

The map is a chain of 31 regions. `$AC0D` gives each region two successors, and the car's column at the end of the region (`$4A`, left or right of 19) chooses between them; after a boathouse the choice is boat or car. Each region is a list of segments (`$AC4D`, `$AC6C`, `$AC8B`), and each segment is a block of screen rows repeated a number of times (`$AD59`-`$ADA7`). Segment `$11` is the wide straight where the van comes, `$12` the divided road before a fork, `$13` the turn-off to a boathouse, `$00`-`$02` bridges, `$03` the missing span, `$14` the river. Region `$1C` closes the lap and leads back to region `$01`.

## Signatures

| Address | Code |
|---|---|
| `$8A78` | Start of the object loop |
| `$9DD1` | Choosing the next weapons van from `$4D16` |
| `$A148` | Reading the joystick in port 1 |
| `$A8A1` | Adding points to the score in decimal mode |
