# Killed Until Dead (Accolade, 1986)

Image examined: `Killed_Until_Dead_1986_Accolade_cr_EMU.d64` (Emulator crack with The Ignorance fastload menu of the 1986 Artech Digital Entertainments / Accolade release), SHA-256 `cb06f8842b41863608b3f52b477228ddf23741f7e2d830f9716f71f91c1dcec5`.

Everything below was read from the code and confirmed in the running game.

## Loading and overlays

The boot file `"KILLED U. DEAD"` starts with the Emulator crack intro (`$1881`, press Space), followed by The Ignorance menu (`$9000`, where F1 toggles the fastloader between PAL and NTSC, F3 restores the save file `"K37"` on disk, and Return boots the game at `$10F0`).

The resident engine stays at `$0800`–`$353F` throughout the game, with `$01 = $35` (RAM visible under BASIC and KERNAL ROMs, I/O mapped at `$D000`–`$DFFF`) and screen RAM at `$F800`–`$FBE7`. Everything else is stored on disk as 38 compressed overlays named `"K00"` through `"K37"`.

The overlay loader at `$0800` loads a file to its two-byte load address, then checks whether the byte immediately before the end of the file is `$00` (uncompressed) or `$01` (compressed). Compressed overlays are unpacked backward in place by the bit-stream LZ + RLE decompressor at `$0900`–`$0A1E`, which reads bits MSB-first through `$09A7`:

- `1` + 8 bits: literal byte.
- `01` + 8-bit offset + length: short backward copy (`10` -> 2 bytes; `11` -> 3 bytes; `0` + 8 bits -> `N` bytes, or `256` if `0`).
- `001` + 8-bit count + 8-bit value: run-length fill of `count + 3` copies.
- `000`: long backward copy (12-bit offset; length `1` -> 3 bytes, `01` -> 4 bytes, `001` -> 5 bytes, `000` + 8 bits -> `N` bytes, or `0` to finish).

| Overlay | Unpacked address | Contents |
|---|---|---|
| `K00` | `$3540`–`$A6C2` | Main gameplay engine (desk, phone, surveillance monitor, break-ins, tape recorder, accusations) |
| `K01`–`K21` | `$A780`–`$B57D` | The 21 mystery case files (7 Elementary, 5 Sweaty Palms, 5 Spine Tinglers, 4 Brain Drainers) |
| `K22`–`K27` | `$B580`–`$CFFF` | Room backgrounds and suspect portrait/animation overlays swapped in during play |
| `K28`, `K29` | `$4000`–`$57DD`, `$A700`–`$A749` | Pre-game case selector and dossier updater (loads before `K00` and saves `"@0:K37"`) |
| `K30` | `$A780`–`$B1FF` | *Hercule Holmes School of Sleuthdom* interactive tutorial |
| `K31`–`K35` | `$B580`–`$C34C` | Post-game evaluation and rank screens |
| `K36` | `$B580`–`$B72D` | Title list for all 21 cases, indexed by difficulty (`$1EB5`, `0`–`3`) and case (`$1EB6`) |
| `K37` | `$B580`–`$CFFF` | Persistent suspect dossiers (`5` suspects, updated after each solved or failed case) |

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$0EDC` | Current half-hour slot (`0` = 12:00 PM .. `23` = 11:30 PM; midnight ends the case) | byte |
| `$0EDD` | Sub-second tick counter (`0`–`1`) incremented by `$3994` | byte |
| `$3975`–`$3979` | ASCII clock string `"12:00"` drawn on the desk (`$3977` is `':'`) | text |
| `$0C00` | Murder phase state (`$00` = normal, `$3F` = murder imminent, `$7F`/`$FF` = murder committed) | byte |
| `$0C05` | Active desk view (`0` = desk, `1` = TV monitor, `2` = phone directory, `3` = phone call, `4` = notepad, `5` = dossiers) | byte |
| `$0C07`–`$0C0B` | Phone status for each suspect (`0` = password required, `$01`–`$0A` = game minutes until a suspect who hung up will talk again, `$FF` = unlocked) | 5 bytes |
| `$0C0C` | Suspect currently on the telephone (`0`–`4`, or `5`/`6` for Chief of Police) | byte |
| `$0C0D` | Suspect cooperation level (`0`–`5`; increases when passwords or true clues are found, drops on wrong accusations) | byte |
| `$0C10`–`$0C14` | Current room location of each suspect (`0`–`4` = suspect's own room, `5` = Hall, `6` = Foyer, `7` = Library, `8` = Patio, `$FF` = dead) | 5 bytes |
| `$10C8`–`$10CC` | Room alarm lockout timers (`0` = clear, otherwise the game minutes left, from `$0A`, after tripping a burglar alarm: `$5655`–`$565F`) | 5 bytes |
| `$10CE`, `$10CF` | Ringing telephone flag and scheduled Chief of Police call index into `($A782)` | bytes |
| `$10D6` | Expected answer index (`0`–`3`) for the current phone password or room burglar alarm trivia question | byte |

Each suspect, weapon, and room uses the same numbering across all 21 cases:

- **Suspects (`0`–`4`)**: `0` Agatha Maypole, `1` Claudia Von Bulow, `2` Lord Peter Flimsey, `3` Sydney Meanstreet, `4` Mike Stammer (`5` Hercule Holmes).
- **Weapons (`0`–`4`)**: `0` Knife, `1` Chainsaw, `2` Gun, `3` Poison, `4` Bomb.
- **Rooms (`0`–`8`)**: `0`–`4` Agatha's, Claudia's, Peter's, Sydney's, and Mike's rooms; `5` Hall; `6` Foyer; `7` Library; `8` Patio.

## Mystery case header (`$A780`–`$A7CC`)

Every mystery overlay (`K01`–`K21`, plus tutorial `K30`) unpacks to `$A780` with the same header layout:

| Address | Meaning |
|---|---|
| `$A780`–`$A781` | Pointer to the surveillance monitor event table (`7`-byte records terminated by `$FF`) |
| `$A782`–`$A783` | Pointer to the camera / incoming phone call table (`7`-byte records terminated by `$FF`) |
| `$A784`–`$A788` | **Primary murder plot**: Killer (`0`–`4`), Victim (`0`–`4`), Weapon (`0`–`4`), Room (`0`–`8`), Murder half-hour (`$18` = 12:00 AM). Verified when confronting a suspect on the phone (`$5E8E`–`$5FC6`) and at the end of the case (`$375F`) |
| `$A789`–`$A78D` | **Secondary / decoy plot**: Killer, Victim, Weapon, Room, Half-hour (identical to the primary plot in single-plot cases; holds a second murder plot or red-herring conspiracy in `K01`, `K03`, `K10`, `K11`, `K12`, `K15`, `K16` that suspects know about via `$A78E`+`4`..`7`) |
| `$A78E`–`$A7B5` | `5 × 8` knowledge matrix (`5` suspects × `8` bytes: `[K1, V1, W1, R1, K2, V2, W2, R2]`). Non-zero means that suspect knows that fact |
| `$A7B6`–`$A7BF` | `5` word pointers to each suspect's phone password question (`1` byte correct answer `0`–`3` followed by screen text lines) |
| `$A7C0`–`$A7C9` | `5` word pointers to each suspect's room movement schedule (`3`-byte entries `[half_hour, room, companion]`, terminated by `$FF`) |
| `$A7CA`–`$A7D3` | `5` word pointers to each room's break-in clues |
| `$A7D4`–`$A7DD` | `5` word pointers to each room's burglar-alarm trivia question (`1` byte correct answer `0`–`3` followed by screen text lines) |
| `$A7DE`–`$A7E7` | `5` word pointers to each suspect's true dossier traits |
| `$A7E8` | Expected motive answer index (`0`–`3`) followed at `$A7E9` by the motive question and choices |

When the player asks suspect `S` (`$0C0C`) a phone question of category `Q` (`$10D3`, `0` = killer, `1` = victim, `2` = weapon, `3` = room) about subject `V` (`$10D4`), `$5B02`–`$5B59` checks whether `V` matches Plot 1 (`$A784,X`) or Plot 2 (`$A789,X`) and looks up `$A78E + 8*S + Q` (or `+ 4` for Plot 2). If that matrix entry is non-zero, `$56F2` is set to `$FF` and cooperation (`$0C0D`) is incremented via `$5C5C`. Then `$5BCA` checks whether `$0C0D >= 4` and `$56F2 != 0`: if both hold, `$5BF0` gives a truthful conditional clue linking that fact to another true fact of the murder; otherwise `$5BD6` fabricates a false conditional statement.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Freeze the game clock | `$39A7` | `20 CD 39` → `EA EA EA` | `JSR $39CD` in `$397A`, which ticks the clock every two seconds and adds time penalties for phone calls, surveillance, and break-ins. `$39CD` also counts down the phone and alarm waits (`$39E7`, `$39F4`), so those stand still too |
| Bypass phone passwords | `$5888` | `BD 07 0C D0 28` → `A9 FF EA D0 28` | `LDA $0C07,X; BNE $58B5` when dialing a suspect (`0` asks a password question, `$01`–`$0A` is hung up, `$FF` answers immediately) |
| Safe room break-ins | `$55DD` | `BD C8 10 F0 10` → `A9 00 EA F0 10` | `LDA $10C8,X; BEQ $55EF` checking whether the room's burglar alarm lockout timer is active |
| | `$55F2` | `A0 04 B9 10 0C` → `4C 0F 56 EA EA` | Loop checking `$0C10,Y` to see if any suspect is currently inside the room |
| | `$5655` | `CD D6 10 F0 18` → `CD 0B 0D F0 18` | `CMP $10D6; BEQ $566F` comparing the chosen trivia answer (`$0D0B`) with the expected answer (`$10D6`); comparing `$0D0B` with itself always succeeds |
| Maximum suspect cooperation | `$5BCA` | `AD 0D 0C C9 04 90 05` → `A9 05 8D 0D 0C D0 00` | `LDA $0C0D; CMP #$04; BCC $5BD6` before deciding whether a suspect who knows a fact (`$56F2 != 0`) tells the truth (`$5BF0`) or lies (`$5BD6`) |

### Evidence

Each patch was compared against a control run from the same VICE snapshot with identical joystick inputs.

| Test | Without the patch | With it |
|---|---|---|
| Wait at the desk in *Weight Watchers* (`12:21`) | Clock advances to `12:22` and continues toward midnight | Clock stays at `12:21` indefinitely |
| Call Mike Stammer from the phone listing before unlocking his password | Prompts `"Why did Agatha send you that note?"`; wrong choice hangs up and sets `$0C0B = $0A` | Answers immediately with `"YEAH,.."` and opens the questioning menu |
| Ask Mike Stammer `"Could Sydney be the murderer?"` when cooperation `$0C0D` is `1` | Lies: `"If Sydney is the killer, the knife will not cause death."` | Sets `$0C0D = 5` and tells the truth: `"If Sydney is the killer, the bomb will be the weapon!"` |
| Break into Agatha's room and pick the wrong trivia answer (`"Barney Miller"` for `"Who was Sam Spade's partner?"`) | Burglar alarm rings, sets the lockout `$10C8` (`$0A` at first, `$04` when it was read), and ejects the player to the monitor | Disarms the trap on any choice and displays Agatha's room notes (`"Meet Sydney in Hall at 3p."`, `"Meet Claudia in Library at 4p."`) |

## Actions

- **Rewind clock to 12:00 PM** resets the ASCII clock at `$3975`–`$3979` to `"12:00"`, clears the half-hour index `$0EDC` and sub-tick `$0EDD`, and resets the murder state `$0C00` to `0`.
- **Unlock all phones and clear alarms** writes `$FF` to `$0C07`–`$0C0B` (all five suspects unlocked on the phone), zeros `$10C8`–`$10D0` (all room alarm lockouts cleared), and sets `$0C0D` to `5`.
- **Reveal mystery solution** reads `$A784`–`$A787` and `$A789`–`$A78C` and displays the killer, victim, weapon, and room for the active mystery in the trainer status bar (including both plots in two-part mysteries).

## Signatures

All three signatures are in the resident engine (`$0800`–`$353F`), which stays in RAM from the moment the game boots and is never modified by any overlay or patch:

- `$10F0` (`16` bytes): Resident game startup and IRQ setup.
- `$12FC` (`18` bytes): Joystick Port 2 (`$DC00`) directional and fire scanner.
- `$0960` (`16` bytes): Bit-stream LZ + RLE overlay decompressor.
