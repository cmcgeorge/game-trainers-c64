# The Bard's Tale

Images examined:

- `bt-2.d64`, volume `city disk`, SHA-256 `145f6a4b…`. Boot / Character / City disk containing `bard intro /3532` and `bard's tale/3532`, plus the sample party `*SENSEIS`. Its list names six (`SAM FRIEMASTER`, `SIR DWARF`, `ORG THE WORRIER`, `LA FANTA`, `LA DET KOSTE`, `OMAR`), but the disk has no record for `LA DET KOSTE`, so five join.
- `bt-1.d64`, volume `bards tale`, SHA-256 `a9340f46…`. Dungeon disk.

Once `bard's tale/3532` finishes loading into RAM (`$0800`–`$9FFF` and `$C000`–`$FFFE`), the main game engine stays in place across the Adventurer's Guild, Skara Brae and all dungeon levels.

Everything below was read from the code and confirmed in the running game, except where it says otherwise.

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

The roster prints, for each member, the name, AC (`+$3F`), then under **Hits** the condition if there is one and otherwise the maximum hits (`$10E2`), under **Cond** the current hits, under **SpPt** the current spell points, and the class (`+$38`). It is redrawn only from a handful of places (`$0960`, `$4C62`, `$4D02`, `$4EAB`, `$5FC9`, `$6231`, `$6408`), not after every key, so a value written by the trainer can take a while to show there. A member's sheet (`1`–`6`) reads the record when it opens.

## Variables

### Global coordinates

| Address | Meaning | Form |
|---|---|---|
| `$28` | Party East coordinate in Skara Brae or the current dungeon (`0`-`29`) | byte |
| `$29` | Party North coordinate in Skara Brae or the current dungeon (`0`-`29`) | byte |

These two have not been confirmed by walking the party: in the session that checked the rest, the keys tried in the street turned the party but never moved it, and neither byte changed. Dungeon levels are 22 squares across, so 0-21 there.

### Character record layout (`base = $CB80 + (slot - 1) * $80`)

| Offset | Meaning | Form |
|---|---|---|
| `+$00`-`+$0E` | Character name (high-bit ASCII, padded with `$FF` at `+$0F`; `+$00 == $00` if slot is empty) | 15 bytes |
| `+$10`-`+$13` | Attributes, packed (below) | bitfield |
| `+$14`-`+$1F` | Experience points | 12 bytes, one decimal digit per byte, high digit first |
| `+$24`-`+$2F` | Gold | 12 bytes, one decimal digit per byte, high digit first |
| `+$30`, `+$31` | Maximum hits | 16-bit word, **high** byte first |
| `+$32`, `+$33` | Current hits | 16-bit word, **high** byte first |
| `+$34`, `+$35` | Maximum spell points | 16-bit word, **high** byte first |
| `+$36`, `+$37` | Current spell points | 16-bit word, **high** byte first |
| `+$38` | Class (`0` Warrior, `1` Wizard, `2` Sorcerer, `3` Conjurer, `4` Magician, `5` Rogue, `6` Bard, `7` Paladin, `8` Hunter, `9` Monk), in the order of the roster's abbreviations at `$A175` | byte |
| `+$39` | Race (`0` Human, `1` Elf, `2` Dwarf, `3` Hobbit, `4` Half-Elf, `5` Half-Orc, `6` Gnome) | byte |
| `+$3E` | Condition (`0` OK, `1` Poisoned, `2` Old, `3` Dead, `4` Stoned, `5` Paralyzed, `6` Possessed, `7` Nuts) | byte |
| `+$3F` | Armour class as the roster shows it | byte |
| `+$40`-`+$43` | Spell levels (`0`-`7`) in Sorcerer, Conjurer, Magician and Wizard magic, the order of the sheet's `Sorc: Conj: Magi: Wizd:` | 4 bytes |
| `+$48`-`+$57` | Inventory (8 two-byte item slots: byte 0 = flags/charges, byte 1 = item ID) | 16 bytes |
| `+$65` | Songs remaining (Bard) | byte |

The class, race and spell-school orders were checked against the `*SENSEIS` records on the disk, whose classes the game shows as So, Pa, Wa, Ba and Wi, and against a sheet's spell levels.

**Gold multiplication**, the trick in the clue book, was tested on a copy of the disk. Three characters pooled 1,136,683 gold (P on the second page of a sheet). The first was removed in the Guild, which saves the record, and added again; the pool went to the second, who was removed too. Going back to an empty Guild without saving anything else, and adding both again from that disk, gave each of them 1,136,683.

### Attributes

Six values share the four bytes, three to a pair: St, IQ and Dx in `+$10`/`+$11`, then Cn, Lk and the hit points the character was rolled with in `+$12`/`+$13`. Character creation packs them at `$436B` and the sheet unpacks them at `$43A6`:

| Value | Bits |
|---|---|
| First (St, Cn) | bits 7-3 of the first byte |
| Second (IQ, Lk) | bits 2-0 of the first byte, then bits 7-6 of the second |
| Third (Dx, starting hits) | bits 4-0 of the second byte. Bit 5 is unused |

So 18 in all five attributes is `94 92 94 8x`, where `x` keeps the starting hit points. La Fanta's `7C 0E 73 D3` unpack to St 15, IQ 16, Dx 14, Cn 14, Lk 15 and starting hits 19, which is what her sheet showed. An earlier version of the trainer wrote `94 A5 29 40`, which the sheet showed as St 18, IQ 18, Dx 5, Cn 5, Lk 5.

The trainer's Values tab shows each member's current hits and spell points as whole 16-bit numbers, all twelve digits of experience, and the first member's gold.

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

## Actions

Each changes every member present: a record whose first byte is `0` is an empty place.

- **Heal and cure the party** clears `+$3E` and copies the maximum hits and spell points to the current ones.
- **Give everyone 9,999 hits and spell points** writes `27 0F` to all four words.
- **Give everyone 1,000,000 gold and experience** writes `000001000000` to `+$14` and `+$24`.
- **Raise every attribute to 18 and every spell level to 7** writes the attribute bytes above, keeping bit 5 of `+$11` and the starting hits in `+$13`, and `7` to `+$40`-`+$43`. With La Fanta's sheet open afterwards the game showed St 18, IQ 18, Dx 18, Cn 18, Lk 18 and Sorc 7, Conj 7, Magi 7, Wizd 7. Experience set to 12,345,678 on the Values tab showed on the same sheet.
