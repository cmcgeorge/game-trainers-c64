# Centauri Alliance (Brøderbund, 1990)

Images examined: six disk images from a Hotline release (an intro scroller says "imported in June 1990").

| Image | SHA-256 starts | ID byte | What the game calls it |
|---|---|---|---|
| `caboot.d64` | `1eaa2276` | none | Boot disk: one file, `CENTAUR.ALLIANCE` |
| `carost1.d64` | `aa9d87c6` | `$40` | ROSTER disk |
| `carost4.d64` | `3ec878f4` | `$41` | SCENARIO Disk 1 |
| `carost5.d64` | `dcd93f42` | `$42` | SCENARIO Disk 2 |
| `carost2.d64` | `49c5911a` | `$43` | SCENARIO Disk 3 |
| `carost3.d64` | `b090d732` | `$44` | SCENARIO Disk 4 |

The file names don't follow the game's numbering. The game tells its disks apart by byte `$FE` of track 1, sector 0, and asks for the one it needs ("Insert SCENARIO Disk 2"). The five data disks have only dummy directory entries; everything on them is read sector by sector.

Everything below was read from the code and confirmed in the running game, except where it says otherwise.

## Loading

`CENTAUR.ALLIANCE` is the crack's intro and loader. After the intro (Space) and the story (Space), its loader at `$8840` reads tracks 4-8 of the disk in the drive, sector 20 down to 0, into `$0800`-`$1FFF` and `$4000`-`$83FF` (the bitmap at `$2000` is skipped), then decrypts them with `EOR #$AE` and jumps to `$0800`. With true drive emulation this takes about two minutes at normal speed. The game then asks for the ROSTER disk.

**Don't swap disks until the load has finished.** The loader reads whatever disk is in the drive: swap during the load and the last sectors come from the wrong disk. One symptom is that `$7D00`-`$83FF` fills with `$AF`, and viewing a character later prints program code as text. When `$8344` holds `C1 EC E9 F6 E5 DC` ("Alive\" decrypted in place) the program is complete.

The program stays at `$0800`-`$83FF` from then on. Everything else is loaded as needed.

## Resources

All other data is in 196 resources listed in the program's own table, which the loader at `$442C` reads (the resource number in `$32`):

| Table | Contents |
|---|---|
| `$466F`,X | Bits 4-6: disk (0 any, 1 roster, 2-5 scenario 1-4). Bits 0-3: type |
| `$4733`,type | Load page for each type: `$84` code overlay, `$98` event, `$C8` map, `$E0` regional overlay, `$94` |
| `$4738`,X | Number of sectors |
| `$47FC`,X / `$48C0`,X | First track and sector |

Sectors are read downwards from the first, continuing on the next track from its highest sector, and decrypted with `EOR #$AE` (`$453C`). For a disk-specific resource the loader first reads track 1 sector 0 and compares byte `$FE` with `$40` + disk - 1; if it differs it prints "Insert ROSTER disk" or "Insert SCENARIO Disk n".

There are 50 maps (type 2: 12 on the roster disk, 8 on Scenario 1 and 10 on each of the others) and 134 events (type 1). An event's number on a map is its resource number: walking onto the square loads it at `$9800` and jumps there (`$846A`).

**Two of these images are incomplete.** On `carost5.d64` (Scenario 2) and `carost3.d64` (Scenario 4) the sectors that should hold the events, and the shared stairway resources on track 35, hold unencrypted leftovers of other files instead: their first two bytes are ordinary DOS track and sector links (`1D 0F`, `1D 01`). All 34 events of Scenario 2 and all 25 of Scenario 4 are affected; every event on the other disks decodes to code and text. The maps on all disks are intact, so the trainer's map works everywhere, but the shops, stairs and story events of Scenarios 2 and 4 can't run from these images.

**Event `$27` can't be loaded.** Seven port maps (`$0C`, `$0D`, `$0E`, `$11`, `$12`, `$13`, `$15`) have an event `$27`, a 30-sector overlay for `$8400` that the table puts on track 0, sector 0 of the ROSTER disk. No disk has a track 0, so the read fails, the loader takes that for the wrong disk, and it asks for the ROSTER disk again for as long as the player presses keys. Planted on a Lunabase square, it did exactly that.

## Characters

The party is eight 256-byte records from `$B200` (`$B200` + 256 × member). `$B000` holds a working copy of whichever record is being shown. The layout came from the character sheet (`$4BB4`), which prints each field from a fixed offset, and the skill list at `$5243`, which gives the offset of each skill.

| Offset | Meaning | Form |
|---|---|---|
| `00`-`0F` | Name, lower-case high-bit ASCII, padded with `$FF`; `$00` if the place is empty | text |
| `10`-`13` | Strength, IQ, Vitality, Agility | bytes |
| `14`, `16` | LIFE maximum and current | words, low byte first |
| `18`, `1A` | PSI maximum and current | words, low byte first |
| `1C` | Race: 0 Human, 1 Valkyryn, 2 Praktor, 3 Donsai, 4 Manstrak, 5 Arcturian | byte |
| `1D` | PROT | byte |
| `1E` | Condition: 0 alive, 1 stunned, 2 dead | byte |
| `1F` | SHIELD, used up before LIFE in battle | byte |
| `20`-`25` | Credits | six digits, one per byte |
| `26`-`2B` | M-Credits | six digits |
| `2C`-`2F` | Melee, Thrown, Sidearm, Master | bytes |
| `30`-`35` | Experience still needed before the Academy will train the character | six digits |
| `36`-`3D` | Hardware, Weaponry, Bio, Ancient, Mind, Body, Matter, Energy | bytes |
| `3E`, `3F`, `44` | Metamorph, Shape, Piloting | bytes |
| `40` | Sex: 0 male, 1 female | byte |
| `41` | Kind: 0 character; 2 and up are mechanoids, aliens, illusions and constructs | byte |
| `50`-`CF` | Eight items: a 15-byte name and a count (rounds or charges; `$FF` none, `$FE` jammed) | 16 bytes each |
| `D0`-`FF` | Six bytes of data for each item | |

Experience counts down: it is the amount still to earn, and the manual says the Academy trains a character when it reaches 0. New characters start with 1000.

## The map

`$F0` is points north and `$F1` points east of the reference marker (the south-west corner), `$F4` the facing (0 north, 1 east, 2 south, 3 west), and `$89` the port the starship last landed at, 0-11 in the order of the table at `$4987`: Lunabase, Veladron II, Port Minkar, Kasdran, Kevner's World, Chronum, Epsilon Indi, Omicron VII, Andrini Cluster, Gamma Base, Keppa Var, Tau Eridani. Changing map (`$4505`) remembers the old position in `$FF`, `$7F`, `$96` and puts the party at 0, 0 facing north.

The current map is the 2 KB block at `$C800`:

| Address | Contents |
|---|---|
| `$C800`, `$C900`, `$CA00`, `$CB00` | The wall to the north, south, east and west of each square: 256 bytes each, index (15 - north) × 16 + east |
| `$CC00`-`$CC0F`, `$CC10`-`$CC17` | Up to eight event squares (north, east) and their events |
| `$CC21` | Damage done by this map's hazard squares, less one |
| `$CC23` | The regional overlay for this map (loaded at `$E000`) |
| `$CC30`-`$CC3F` | The maps of this place's levels, for the stairways |
| `$CC40`-`$CC4F`, `$CC50`-`$CC5F` | Teleport squares and where each leads |
| `$CC60`-`$CE5F` | 16 kinds of monster, 32 bytes each: a name with singular and plural endings, then their abilities |
| `$CE60`-`$CFFF` | 13 items, 32 bytes each |

In each wall byte, bit 5 is a wall, and bit 0 or 1 makes it a door: `I` stops at any wall, `K` kicks through one with either bit (`$857A`). Bits 2 and 3 only decorate. The top two bits of the four planes are flags, which `$88AD` gathers into one byte: `$80` a possible fight, `$40` seen (for the game's own map, `V`), `$20` an event, `$10` indoors, `$0C` a hazard, `$01` a teleport.

A fight can start only on a square with the `$80` flag: one step in 16 there, after which `$8851` clears the flag.

The trainer names the map in memory by an FNV-1a hash of `$CC60`-`$CFFF`, which is different for all 50 maps and doesn't change during play. The names are the trainer's own.

## Overlays

The exploring code is at `$8400`-`$A7FF`. A fight moves it to `$D000`-`$DFFF` (+`$4C00`) and loads the battle code over it from disk; the battle code isn't kept, so it comes from disk again for each fight. Events load at `$9800` and stay there until the next one. Patches in an overlay apply whenever that overlay is in memory, because the trainer re-applies them on every poll.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| The party can't be hurt | `$9ACB` | `A5 75 10` → `4C 12 9B` | Start of the battle code that takes damage (`$3F`) from a member's SHIELD and then LIFE (`$9AAF`). The jump goes to its "no harm done" exit |
| | `$866E` | `91 2F` → `B1 2F` | Hazard squares: the store of the reduced LIFE or PSI becomes a load. The site starts at `$866A` to be specific |
| Unlimited PSI | `$8F1D` | `D1 2F` → `18 EA` | Psionics while exploring: the comparison of the cost with PSI becomes CLC, so the BCC to "enough" is always taken |
| | `$8F5C` | `91 2F` → `B1 2F` | ... and the store of the reduced PSI becomes a load |
| | `$E3EB`, `$E41A` | the same | The same two places in the battle code |
| | `$68F4` | `A5 2A` → `18 60` | Technical abilities (`$68D1`): return "paid" without checking or paying |
| One-hit kills | `$9A25` | `D1 46` → `C9 01` | In the battle code that damages a monster (`$99AF`): a foe dies when the damage is at least its LIFE; now when it is at least 1 |
| Unlimited ammunition | `$1B0A` | `E9 01` → `E9 00` | `$1ACC`, which uses up a round or charge: subtract 0 instead of 1. A gun jams only at 0 rounds, so it no longer jams either |
| Free shopping and training | `$5ACB` | three `SBC` → `SBC #$00` | `$5AA6` pays from a character's credits (in binary, after converting the digits), then adds the item (`$5B35`). Subtracting nothing keeps the payment and the purchase. Returning early instead skipped the item |
| No random encounters | `$8851` | `A5 8A` → `18 60` | The check for a fight on the current square returns "no fight" at once |

### Evidence

Each patch was compared with a control run from the same snapshot and the same keys, and each pair was run at least twice with the same result.

| Test | Without the patch | With it |
|---|---|---|
| Battle with two Sandralks, everyone dodging for six rounds | Party LIFE 142 → 107 | 142 throughout |
| Walk onto Lunabase's hazard square (14, 9) | Party LIFE 142 → 136 | 142 |
| Myriel uses SPSEN while exploring | PSI 22 → 20; with 1 PSI "too weak" | With 1 PSI it works, and PSI stays 1 |
| Myriel uses PSIAS in battle | PSI 22 → 18; with 1 PSI "too weak" | Works with 1 PSI; 22 stays 22 |
| Madrak (Bio 2) repairs 12 LIFE | With 8 PSI "Insufficient PSI"; with 60 PSI it works and leaves 42 | Works with 8 PSI and leaves 8; 60 stays 60 |
| Vynda fires her Automag at a Sandralk set to LIFE 200 | Hit for 14, the Sandralk is at 186 | Hit for 14, the Sandralk is killed |
| The same shot | Rounds 4 → 3 | 4 → 4 |
| Ransom buys a Dagger (price 40) at the Armory | Credits 4000 → 3960, Dagger in his items | 4000, Dagger in his items |
| Walk onto an encounter square with the 1-in-16 test turned off | A battle starts | No battle |

PSI also comes back by itself. With all seven members of a party in Lunabase set to 1, each gained a point about every 20 seconds of standing still and stopped at their maximum.

## Moving the party

Writing `$F0` and `$F1` moves the party, but the view is drawn only after a key. The trainer therefore writes the position and then puts J and L (`$CA`, `$CC`) into the game's key buffer at `$0248`, with the count in `$DE` written last. The party turns left and back and the game draws the new place; anything on the square happens as if the party had walked in. It does this only while the walking loop is waiting for a key: the code at `$8400` is in place, `$C5` (set in Alliance HQ and in battle) is 0, `$D5` (set by the loop before it waits, cleared when an event starts) is 1, `$5D` (set while the character sheet is open) is 0, and no keys are waiting.

## Signatures

`$11CC` prints a character, `$442C` loads a resource, `$4505` changes map, and `$0F7A` prints a six-digit number. All four are in the program from the moment it has loaded until the machine is reset, in Alliance HQ, walking around and in battle.

## Driving the game from a script

- The game's ESC is the C64's left-arrow key, which VICE's symbolic keymap puts on End. Esc is RUN/STOP.
- VICE's remote text monitor (`-remotemonitor`) has `attach "file" 8`, which swaps disks without a hotkey.
- The game prints through `$11CC` with the character in A, so a checkpoint there logs everything it says. Keys posted while the logger is stopping the emulation are often lost.
