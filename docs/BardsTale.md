# The Bard's Tale

Images examined:

- `bt-2.d64`, volume `city disk`, SHA-256 `145f6a4b…`. Boot / Character / City disk containing `bard intro /3532` and `bard's tale/3532`, plus the sample party `*SENSEIS` (`SENSEI`, `MUGGER`, `NUKER`, `FINGERS`, `CHANTMAN`, `SIR LOIN`).
- `bt-1.d64`, volume `bards tale`, SHA-256 `a9340f46…`. Dungeon disk.

Once `bard's tale/3532` finishes loading into RAM (`$0800`–`$9FFF` and `$C000`–`$FFFE`), the main game engine stays in place across the Adventurer's Guild, Skara Brae and all dungeon levels.

Everything below was read from the code and confirmed in the running game.

## How the variables were found

The party roster renderer at `$1040`–`$10E6` loops over slots `0..6` using the pointer table at `$098D`–`$099A`:

| Slot | Address | Role |
|---|---|---|
| `0` | `$CB00` | Summoned creature / special slot |
| `1` | `$CB80` | Party member 1 |
| `2` | `$CC00` | Party member 2 |
| `3` | `$CC80` | Party member 3 |
| `4` | `$CD00` | Party member 4 |
| `5` | `$CD80` | Party member 5 |
| `6` | `$CE00` | Party member 6 |

Inspecting a character (`1`–`6`) calls `$10F5`–`$1340`, which formats the 128-byte character record pointed to by `($0F)` and prints attributes, experience, gold, hits, spell points and spell school levels.

## Variables

### Global coordinates

| Address | Meaning | Form |
|---|---|---|
| `$28` | Party East coordinate in Skara Brae or the current dungeon (`0`-`29`) | byte |
| `$29` | Party North coordinate in Skara Brae or the current dungeon (`0`-`29`) | byte |

### Character record layout (`base = $CB80 + (slot - 1) * $80`)

| Offset | Meaning | Form |
|---|---|---|
| `+$00`-`+$0E` | Character name (high-bit ASCII, padded with `$FF` at `+$0F`; `+$00 == $00` if slot is empty) | 15 bytes |
| `+$10`-`+$13` | Base attributes (`St`, `IQ`, `Dx`, `Cn`, `Lk`) packed 5 bits each (`18` in all five = `94 D2 49 20`) | bitfield |
| `+$14`-`+$1F` | Experience points | 12 bytes, one decimal digit per byte, high digit first |
| `+$24`-`+$2F` | Gold | 12 bytes, one decimal digit per byte, high digit first |
| `+$30`, `+$31` | Maximum hits | 16-bit word, **high** byte first |
| `+$32`, `+$33` | Current hits | 16-bit word, **high** byte first |
| `+$34`, `+$35` | Maximum spell points | 16-bit word, **high** byte first |
| `+$36`, `+$37` | Current spell points | 16-bit word, **high** byte first |
| `+$3B` | Class (`0` Warrior, `1` Paladin, `2` Rogue, `3` Bard, `4` Hunter, `5` Monk, `6` Conjurer, `7` Magician, `8` Sorcerer, `9` Wizard) | byte |
| `+$3C` | Race (`0` Human, `1` Elf, `2` Dwarf, `3` Hobbit, `4` Half-Elf, `5` Half-Orc, `6` Gnome) | byte |
| `+$3E` | Condition (`0` OK, `1` Poisoned, `2` Old, `3` Dead, `4` Stoned, `5` Paralyzed, `6` Possessed, `7` Nuts) | byte |
| `+$40`-`+$43` | Spell levels (`0`-`7`) in Conjurer, Magician, Sorcerer and Wizard schools | 4 bytes |
| `+$48`-`+$57` | Inventory (8 two-byte item slots: byte 0 = flags/charges, byte 1 = item ID) | 16 bytes |
| `+$65` | Songs remaining (Bard) | byte |

Because the trainer UI displays compact numeric fields, each slot's current hits (`+$33`) and spell points (`+$37`) are exposed as their low byte (`0`-`255`) and experience/gold as their lower 8 decimal digits (`+$18` and `+$28`), while the **Grant 9,999 hits and spell points to all** and **Grant 1,000,000 gold and XP to all** action buttons write the full 16-bit big-endian words (`$270F`) and 12-byte digit arrays.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Party invulnerability | `$5616` | `A0 32 A5` → `4C 63 56` | Start of the party damage and status-effect application block inside `$5540`; `JMP $5663` skips subtracting hits (`+$32`/`+$33`) and setting status conditions (`+$3E`) |
| Unlimited spell points | `$6B2E` | `90 26` → `EA EA` | `BCC $6B56` in `$6B12` when a caster's spell points are below the spell cost in `$95B7,X` |
| | `$6B44` | `A0 37` → `18 60` | Start of the spell-point subtraction in `$6B12`; `CLC; RTS` returns success without deducting mana |
| | `$52D5` | `DD B7 95` → `C9 00 EA` | `CMP $95B7,X` checking combat spell cost before queuing a spell |
| | `$48D1` | `DD B7 95` → `C9 00 EA` | `CMP $95B7,X` checking non-combat spell cost |
| Free shopping and services | `$0E10` | `38` → `18` | `SEC` at the failure exit of `$0DFE` (which compares a character's 12-digit gold at `+$24` against the price buffer at `$09BF`); `CLC` reports sufficient gold |
| | `$0E1E` | `98` → `60` | Start of `$0E1E` (which subtracts the 12-digit price from `+$24`); `RTS` leaves gold untouched |
| One-hit kills | `$5594` | `A5 45` → `B0 12` | Inside the monster damage handler at `$5582` (`SEC` is set at `$558C`); `BCS $55A8` jumps straight to the monster-killed path on any hit |

### Evidence

| Test | Without the patches | With them |
|---|---|---|
| Cast a spell in Skara Brae (`C`, choose caster, type `MAFL`) | Spell points decrease by the spell's cost (or fail with "Not enough spell points" at `0`) | Spell succeeds even at `0` spell points and deducts nothing |
| Buy items at Garth's Equipment Shoppe | Gold is checked at `$0DFE` and subtracted at `$0E1E` | Items can be bought with `0` gold and gold never decreases |
| Fight a monster group in Skara Brae | Party members lose hits and monsters take multiple blows | Party takes no damage or status ailments; every hit kills its monster target |
