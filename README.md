# C64 game trainers

Windows trainers for Commodore 64 games running in the [VICE](https://vice-emu.sourceforge.io/) emulator. Start a game in VICE, start its trainer, and the trainer connects by itself. VICE needs no special settings, and the disk and tape images are never changed.

| Game | Trainer highlights |
|---|---|
| [**Ghostbusters**](src/GhostbustersTrainer/README.md) (Activision, 1984) | Never miss a ghost, safe to cross the streams, nothing runs out, all equipment, jump to the finale and walk past the Marshmallow Man |
| [**Phantoms of the Asteroid**](src/PhantomsOfTheAsteroidTrainer/README.md) (Mastertronic, 1985) | Unlimited fuel, oxygen and energy, harmless energy beams, a live map of the whole asteroid, click to teleport |
| [**Raid Over Moscow**](src/RaidOverMoscowTrainer/README.md) (Access Software, 1984) | Unlimited aircraft, men and discs, stopped countdown, no hangar crashes, jump to any stage |
| [**Kung-Fu Master**](src/KungFuMasterTrainer/README.md) (Data East / US Gold, 1985) | Unlimited lives and energy, frozen stage clock, one-hit kills for enemies and bosses, jump to any floor |
| [**Master of Magic**](src/MasterOfMagicTrainer/README.md) (Mastertronic, 1985) | Unlimited body and mind, one-hit kills, frozen clock, empower stats, claim the Amulet of Immortality, teleport to it or to the pedestal, and finish the quest |
| [**The Bard's Tale**](src/BardsTaleTrainer/README.md) (Interplay / Electronic Arts, 1985) | Party invulnerability, unlimited spell points, free shopping, one-hit kills, heal and cure, every member's hits, spell points and experience, 9,999 hits and spell points, 1,000,000 gold and experience, every attribute 18 and every spell level 7 |
| [**Kane**](src/KaneTrainer/README.md) (Mastertronic, 1986) | Unlimited lives, arrows and bullets, stopped ride clock, leave one bad guy in the gunfight, finish the ride |
| [**Karateka**](src/KaratekaTrainer/README.md) (Brøderbund, 1984) | Unlimited energy, opponents can't recover, one-hit kills, the palace gate can't fall on you |
| [**The Movie Monster Game**](src/MovieMonsterTrainer/README.md) (Epyx, 1986) | Unlimited endurance and special actions, full endurance, count the film's objective as met |
| [**Transformers**](src/TransformersTrainer/README.md) (Denton Designs / Ocean, 1985) | Unlimited shields, firepower and strength, no time limit, repair the Autobot in play |
| [**Jet Set Willy**](src/JetSetWillyTrainer/README.md) (Software Projects, 1985) | Unlimited lives, harmless guardians, hazards and falls, stopped clock, send Maria to bed, and every room listed with the items left in it and a button to go there |
| [**Centauri Alliance**](src/CentauriAllianceTrainer/README.md) (Brøderbund, 1990) | A party that can't be hurt, unlimited PSI and ammunition, one-hit kills, free shopping and training, no random encounters, heal and revive, credits, training at once, and a live map of every square with a click to go there |
| [**Killed Until Dead**](src/KilledUntilDeadTrainer/README.md) (Accolade, 1986) | Frozen mansion clock, all phone passwords pass, suspects always answer honestly, bedroom break-in trivia alarms disarmed, live clock and phone timers, and the case's murder plots |
| [**Ghosts 'n Goblins**](src/GhostsNGoblinsTrainer/README.md) (Elite Systems, 1986) | Unlimited lives, invincibility, keep steel armour, frozen stage clock, keep current weapon, restore armour, equip sword or shield |
| [**Karate Champ**](src/KarateChampTrainer/README.md) (Data East, 1985) | Stopped round clock, opponent can't score, one-hit round wins, win current round at once |
| [**Pitstop II**](src/PitstopIITrainer/README.md) (Epyx, 1984) | Unlimited fuel, tyres never wear or burst, no fuel tank explosion in the pits, no car collisions, frozen race clock, full pit service, drain opponent's fuel, advance to final lap |
| [**The Last Ninja**](src/LastNinjaTrainer/README.md) (System 3, 1987) | Unlimited lives and health, one-hit kills, refill health, defeat current guard, stock 99 shurikens and smoke bombs |
| [**1942**](src/NineteenFortyTwoTrainer/README.md) (Elite Systems, 1986) | Unlimited lives and rolls, invincibility, wingmen that can't be shot down, power-ups kept after losing a plane, refill rolls, triple shot, call wingmen, smart bomb, skip to the next stage |
| [**1943: One Year After**](src/NineteenFortyThreeTrainer/README.md) (Greve Graphics / American Action, 1986) | Unlimited lives (the game's own hidden cheat) and loops, invincibility, autofire, enemies that hold their fire, one-hit bombers, refill planes and loops, fly straight to the next carrier |
| [**Commando**](src/CommandoTrainer/README.md) (Elite Systems, 1985) | Unlimited men and grenades, invincibility, safe trenches and water, soldiers that hold their fire, go to the gate at the end of an area or straight through it, 99 grenades, nine men |
| [**Pitfall Adv**](src/PitfallAdvTrainer/README.md) (Mark D. Rejhon, 1986) | Wrong answers forgiven, doors that open without the key, any word solves the puzzle, every treasure scored, the right answer typed for you, walks cut to one step |
| [**Pitfall II: Lost Caverns**](src/PitfallIITrainer/README.md) (Activision, 1984) | Harmless creatures, a balloon the bats can't burst, a score that never goes down, straight to Rhonda, the Raj diamond, Quickclaw or any cross, and what is left to find |
| [**River Raid**](src/RiverRaidTrainer/README.md) (Activision, 1984) | Unlimited jets and fuel, fly through enemy craft, bridges and river banks, nothing destroys the jet, refuel, nine jets in reserve, clear the river of enemy craft |
| [**Spy Hunter**](src/SpyHunterTrainer/README.md) (Bally Midway / Sega, 1984) | Unlimited cars, a car and boat that can't be wrecked, frozen free-car timer, unlimited oil, smoke and missiles, no penalty for hitting civilians, special weapons on the one fire button, load all weapons, restart the timer, fill the reserve |

Every trainer also lets you change and freeze values such as score, money and time. Follow a game's link for how to start it, everything its trainer does and what to watch out for.

## Getting started

You need Windows, the .NET 8 SDK or later, and VICE:

```powershell
winget install --id VICE-Team.VICE.GTK3 --exact
```

Then, in this folder:

```powershell
.\Run.ps1                                        # choose a trainer from a menu
.\Run.ps1 -Trainer Ghostbusters -Play -Numpad    # start the game too
```

`-Play` starts VICE with the game's disk or tape image from the `.game` folder, or the one you give with `-Disk`. `-Numpad` makes the number pad the joystick for that session, in the port the game uses: 8, 2, 4 and 6 to move, 0 to fire. Leave it out if you have already set up a joystick in VICE.

Disks load at the speed of a real C64. To hurry one along, turn on warp mode in VICE (Alt+W) and turn it off when the game appears.

Other options: `-Test` runs the checks, `-Publish` makes a program you can copy to another PC, and `Get-Help .\Run.ps1 -Full` lists the rest.

## Using a trainer

- **Cheats** has switches that change the program, and one-click buttons. The switches show what is really in memory, so if your copy of the game has a cheat menu of its own, cheats you chose there show as on. You can turn those off too.
- **Values** shows live numbers. Type a new one and press Set. Freeze holds it.
- **Map** (Phantoms only) shows the asteroid, you, and everything left to collect. Click an open part of the cave to go there.
- **Rooms** (Jet Set Willy only) lists every room and the items left in it. Go takes Willy there, onto a floor out of the guardians' reach where the room has one.
- **Map** (Centauri Alliance) shows the map the party is on: walls, doors, events, teleports, hazards and the squares where a fight can start. Click a square to go there.
- **Help** explains the controls and what each game expects of you.
- **Keep on top**, in the corner of the title bar, keeps the trainer in front of VICE while you play.

If you reset the C64 or load something else, the trainer stops writing at once. Load the game again and it reconnects, with your switches and frozen values back in place. To undo a cheat, switch it off before closing the trainer: closing it leaves the game as it is.

## Which versions work

The trainers were written for, and tested with, these disk and tape images:

| Game | Image | SHA-256 starts |
|---|---|---|
| Ghostbusters | `Ghostbusters.d64` | `7e3bfc52` |
| Phantoms of the Asteroid | `phantoms.d64` (Nostalgia) | `53628d0d` |
| Raid Over Moscow | `Raid Over Moscow [REM].d64` | `0902428e` |
| Raid Over Moscow | `Raid Over Moscow [The Radiating Rader].d64` | `d9e0d05d` |
| Kung-Fu Master | `KUFU!FAC.D64` (FAC Systems) | `dacf2f9f` |
| Master of Magic | `Masmagic.d64` (Remember `+2`) | `a0c870c5` |
| The Bard's Tale | `bt-2.d64` (Character/City) and `bt-1.d64` (Dungeon) | `145f6a4b`, `a9340f46` |
| Kane | `Kane.d64` (ACI) | `2810f8ad` |
| Karateka | `Karateka.d64` (Remember `+3`) | `ed7a8157` |
| The Movie Monster Game | `Movie Monster Game.d64` (Nostalgia `+2`) | `8c86bc83` |
| Transformers | `Transformers.d64` (Mr Z) | `d856f088` |
| Jet Set Willy | `JETSETW1.T64` (Commo Bam `+3`) | `5e40ca0d` |
| Centauri Alliance | `caboot.d64` (Hotline), with `carost1.d64` to `carost5.d64` | `1eaa2276` (boot) |
| Killed Until Dead | `Killed_Until_Dead_1986_Accolade_cr_EMU.d64` (The Ignorance) | `cb06f884` |
| Ghosts 'n Goblins | `GHOSTNG1.D64` (Remember `+7`) | `49d2f846` |
| Karate Champ | `KARATECH.D64` (Cyberpunx `+1`) | `4d86626d` |
| Pitstop II | `PITSTOP2.T64` (Remember `+4`) | `ca03f659` |
| The Last Ninja | `LNINJA1A.D64` to `LNINJA1D.D64` | `62944c42` (side A) |
| 1942 | `1942.D64` (The BAM International, trainer version) | `76ed617d` |
| 1943: One Year After | `1943.T64` (one file, no intro or cheat menu) | `bbe8b099` |
| Commando | `Commando.t64` (one file, no intro) | `61c5187a` |
| Pitfall Adv | `PITFALLA.T64` (a BASIC adventure; not Activision's Pitfall!) | `d3269815` |
| Pitfall II: Lost Caverns | `PITFALL2.T64` (Remember `+`) | `f3e6e3d5` |
| River Raid | `RIVERRAI.D64` (Remember `+5`) | `1c8a5754` |
| Spy Hunter | `SPYH.D64` (The Umbria Cracking Service, a copy of the Sega cartridge) | `e3bc9a99` |

Other releases may well work, because the trainers look for the game's code rather than for a file. If a trainer doesn't recognise a version it stays on "Waiting", and if it meets unfamiliar code it leaves that code alone.

## Troubleshooting

- **It stays on "Waiting for … to finish loading".** Wait for the game's own title screen. A crack intro or loading picture isn't the game yet. The Movie Monster Game trainer connects only once a film starts, because the marquee and the cinema are a separate program. The Centauri Alliance trainer connects once the game has finished loading after its story, when it asks for the ROSTER disk. The Killed Until Dead trainer connects once the title screen loads after The Ignorance menu. The River Raid trainer connects when the title screen appears, not at Remember's cheat menu before it.
- **Kane stops at `READY.` with a black border.** It was loaded with warp mode on, which this copy can't take. Reset VICE and load it at normal speed.
- **The joystick does nothing.** Check the port in the trainer's title bar. Ghostbusters, Pitfall II, River Raid and Spy Hunter use port 1, The Bard's Tale, Centauri Alliance and Pitfall Adv use the keyboard, and the others use port 2.
- **Raid Over Moscow goes back to its title screen.** It does that after a minute without input.
- **Centauri Alliance doesn't respond to ESC.** The game's ESC is the C64's ← key, which is End on a PC keyboard in VICE. Esc is RUN/STOP.
- **Centauri Alliance asks for a disk you can't find.** The file names don't match the game's numbers: the ROSTER disk is `carost1.d64`, and Scenario Disks 1 to 4 are `carost4`, `carost5`, `carost2` and `carost3`. Wait for each load to finish before swapping; a disk changed mid-load leaves the game with wrong data.
- **Centauri Alliance misbehaves on Scenario 2 or 4.** In the images this trainer was written with, `carost5.d64` and `carost3.d64` lack the code for their shops, stairways and story events, so those places can't be played properly. The maps on them are intact.
- **Jet Set Willy stops moving.** The keys A to L pause it. Press Space to carry on.
- **Willy dies again as soon as he reappears.** After losing a life he starts where he came into the room, so a guardian or a fall there can take every life. Turn on the cheats, or use Rooms to go somewhere else.
- **1942's ROLLS row is empty.** On the BAM International disk it goes dark after the first roll or lost plane, though the rolls are still there, and they come back after every third. Turn on *Unlimited rolls* or press *Refill rolls* to light it.
- **The 1943 trainer stays on "Waiting" with Capcom's 1943.** It is for 1943: One Year After, the Swedish game of 1986 that was later sold as '43: One Year After. Capcom's 1943: The Battle of Midway is a different program.
- **Commando shows 202,000 points and 32 men on its title screen.** That is what memory holds before the first game. The real numbers appear when you press fire.
- **`PITFALLA.T64` isn't Pitfall!.** It holds Pitfall Adv, a short BASIC adventure in which you type answers to sixteen questions. The Pitfall Adv trainer is for that game. Activision's Pitfall! needs an image of its own and has no trainer here.
- **Pitfall II: Harry is in the river at the bottom and can't get out.** There is no way out of it. The game expects an eel to send him back to his cross, which can't happen while *Creatures can't hurt Harry* is on. Press *Go to the cross*.
- **Pitfall II: the cross on the Values tab jumps back to what it was.** Harry is standing on a real cross, and the game writes it back. Tick Freeze on both cross values before pressing *Go to the cross*.
- **River Raid's disk image has changed.** Remember's high-score saver writes the scores into the image when you press RUN/STOP and RESTORE (Esc and Page Up in VICE). Keep a spare copy if you want yours untouched.
- **Spy Hunter stops at "The Umbria Cracking Service presents".** Press Return twice. The copy waits there for the keyboard.
- **Spy Hunter's oil and smoke do nothing.** They are on the button of a second joystick in port 2. Switch on *Special weapons on the fire button* in the trainer, or give port 2 a keyset joystick in VICE.
- **"Windows won't let the trainer into VICE".** VICE is running as administrator. Run it normally, or run the trainer as administrator as well.
- **VICE says an Action Replay cartridge "is not a valid CRT file".** Many old `.crt` files give a header length of 32 bytes instead of 64, and current VICE refuses them. Changing the byte at offset `0x13` from `20` to `40` fixes it.

## More

- [docs/Ghostbusters.md](docs/Ghostbusters.md), [docs/PhantomsOfTheAsteroid.md](docs/PhantomsOfTheAsteroid.md), [docs/RaidOverMoscow.md](docs/RaidOverMoscow.md), [docs/KungFuMaster.md](docs/KungFuMaster.md), [docs/MasterOfMagic.md](docs/MasterOfMagic.md), [docs/BardsTale.md](docs/BardsTale.md), [docs/Kane.md](docs/Kane.md), [docs/Karateka.md](docs/Karateka.md), [docs/MovieMonster.md](docs/MovieMonster.md), [docs/Transformers.md](docs/Transformers.md), [docs/JetSetWilly.md](docs/JetSetWilly.md), [docs/CentauriAlliance.md](docs/CentauriAlliance.md), [docs/KilledUntilDead.md](docs/KilledUntilDead.md), [docs/GhostsNGoblins.md](docs/GhostsNGoblins.md), [docs/KarateChamp.md](docs/KarateChamp.md), [docs/PitstopII.md](docs/PitstopII.md), [docs/LastNinja.md](docs/LastNinja.md), [docs/1942.md](docs/1942.md), [docs/1943.md](docs/1943.md), [docs/Commando.md](docs/Commando.md), [docs/PitfallAdv.md](docs/PitfallAdv.md), [docs/PitfallII.md](docs/PitfallII.md), [docs/RiverRaid.md](docs/RiverRaid.md) and [docs/SpyHunter.md](docs/SpyHunter.md) explain how each game works inside and how that was established.
- Strategy guides and clue books for playing without a trainer, with maps drawn from the games' own data and each game's built-in cheats: [Ghostbusters](docs/Ghostbusters_Guide.pdf), [Phantoms of the Asteroid](docs/PhantomsOfTheAsteroid_Guide.pdf), [Raid Over Moscow](docs/RaidOverMoscow_Guide.pdf), [Kung-Fu Master](docs/KungFuMaster_Guide.pdf), [Master of Magic](docs/MasterOfMagic_Guide.pdf), [The Bard's Tale](docs/BardsTale_ClueBook.pdf), [Kane](docs/Kane_Guide.pdf), [Karateka](docs/Karateka_Guide.pdf), [The Movie Monster Game](docs/MovieMonster_Guide.pdf), [Transformers](docs/Transformers_Guide.pdf), [Jet Set Willy](docs/JetSetWilly_Guide.pdf), [Centauri Alliance](docs/CentauriAlliance_ClueBook.pdf), [Killed Until Dead](docs/KilledUntilDead_Guide.pdf), [Ghosts 'n Goblins](docs/GhostsNGoblins_Guide.pdf), [Karate Champ](docs/KarateChamp_Guide.pdf), [Pitstop II](docs/PitstopII_Guide.pdf), [The Last Ninja](docs/LastNinja_Guide.pdf), [1942](docs/1942_Guide.pdf), [1943: One Year After](docs/1943_Guide.pdf), [Commando](docs/Commando_Guide.pdf), [Pitfall Adv](docs/PitfallAdv_Guide.pdf), [Pitfall II: Lost Caverns](docs/PitfallII_Guide.pdf), [River Raid](docs/RiverRaid_Guide.pdf) and [Spy Hunter](docs/SpyHunter_Guide.pdf).
- [AGENTS.md](AGENTS.md) explains the code and how to add a game. Each trainer's folder has an `AGENTS.md` of its own as well, with what to know before changing that one.
