# C64 game trainers

Windows trainers for Commodore 64 games running in the [VICE](https://vice-emu.sourceforge.io/) emulator. Start a game in VICE, start its trainer, and the trainer connects by itself. VICE needs no special settings, and the disk and tape images are never changed.

| Game | Trainer highlights |
|---|---|
| **Ghostbusters** (Activision, 1984) | Never miss a ghost, safe to cross the streams, nothing runs out, all equipment, jump to the finale and walk past the Marshmallow Man |
| **Phantoms of the Asteroid** (Mastertronic, 1985) | Unlimited fuel, oxygen and energy, harmless energy beams, a live map of the whole asteroid, click to teleport |
| **Raid Over Moscow** (Access Software, 1984) | Unlimited aircraft, men and discs, stopped countdown, no hangar crashes, jump to any stage |
| **Kung-Fu Master** (Data East / US Gold, 1985) | Unlimited lives and energy, frozen stage clock, one-hit kills for enemies and bosses, jump to any floor |
| **Master of Magic** (Mastertronic, 1985) | Unlimited body and mind, one-hit kills, frozen clock, empower stats, claim the Amulet of Immortality or teleport to it |
| **The Bard's Tale** (Interplay / Electronic Arts, 1985) | Party invulnerability, unlimited spell points, free shopping, one-hit kills, heal and cure, 9,999 hits/mana, 1,000,000 gold/XP and max stats/spells |
| **Kane** (Mastertronic, 1986) | Unlimited lives, arrows and bullets, stopped ride clock, leave one bad guy in the gunfight, finish the ride |
| **Karateka** (Brøderbund, 1984) | Unlimited energy, opponents can't recover, one-hit kills, the palace gate can't fall on you |
| **The Movie Monster Game** (Epyx, 1986) | Unlimited endurance and special actions, full endurance, count the film's objective as met |
| **Transformers** (Denton Designs / Ocean, 1985) | Unlimited shields, firepower and strength, no time limit, repair the Autobot in play |
| **Jet Set Willy** (Software Projects, 1985) | Unlimited lives, harmless guardians, hazards and falls, stopped clock, send Maria to bed, and every room listed with the items left in it and a button to go there |

Every trainer also lets you change and freeze values such as score, money and time.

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
- **Help** explains the controls and what each game expects of you.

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

Other releases may well work, because the trainers look for the game's code rather than for a file. If a trainer doesn't recognise a version it stays on "Waiting", and if it meets unfamiliar code it leaves that code alone.

## Troubleshooting

- **It stays on "Waiting for … to finish loading".** Wait for the game's own title screen. A crack intro or loading picture isn't the game yet. The Movie Monster Game trainer connects only once a film starts, because the marquee and the cinema are a separate program.
- **Kane stops at `READY.` with a black border.** It was loaded with warp mode on, which this copy can't take. Reset VICE and load it at normal speed.
- **The joystick does nothing.** Check the port in the trainer's title bar. Ghostbusters uses port 1, The Bard's Tale uses the keyboard, and the others use port 2.
- **Raid Over Moscow goes back to its title screen.** It does that after a minute without input.
- **Jet Set Willy stops moving.** The keys A to L pause it. Press Space to carry on.
- **Willy dies again as soon as he reappears.** After losing a life he starts where he came into the room, so a guardian or a fall there can take every life. Turn on the cheats, or use Rooms to go somewhere else.
- **"Windows won't let the trainer into VICE".** VICE is running as administrator. Run it normally, or run the trainer as administrator as well.
- **VICE says an Action Replay cartridge "is not a valid CRT file".** Many old `.crt` files give a header length of 32 bytes instead of 64, and current VICE refuses them. Changing the byte at offset `0x13` from `20` to `40` fixes it.

## More

- [docs/Ghostbusters.md](docs/Ghostbusters.md), [docs/PhantomsOfTheAsteroid.md](docs/PhantomsOfTheAsteroid.md), [docs/RaidOverMoscow.md](docs/RaidOverMoscow.md), [docs/KungFuMaster.md](docs/KungFuMaster.md), [docs/MasterOfMagic.md](docs/MasterOfMagic.md), [docs/BardsTale.md](docs/BardsTale.md), [docs/Kane.md](docs/Kane.md), [docs/Karateka.md](docs/Karateka.md), [docs/MovieMonster.md](docs/MovieMonster.md), [docs/Transformers.md](docs/Transformers.md) and [docs/JetSetWilly.md](docs/JetSetWilly.md) explain how each game works inside and how that was established.
- [AGENTS.md](AGENTS.md) explains the code and how to add a game.
