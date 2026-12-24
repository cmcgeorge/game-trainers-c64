# The Bard's Tale trainer

A cheat program for The Bard's Tale (Interplay / Electronic Arts, 1985) on the Commodore 64, running in the VICE emulator. It protects the whole party, makes spells and shopping free, and can turn a new party into a powerful one with four buttons.

## Start it

The game isn't included. The trainer was made with two disks: `bt-2.d64`, which boots and holds the characters and the city (SHA-256 starts `145f6a4b`), and `bt-1.d64`, the dungeons (`a9340f46`). Put yours in the `.game` folder under the same names.

In the repository's main folder:

```powershell
.\Run.ps1 -Trainer "The Bard's Tale" -Play
```

`-Play` starts VICE with the image from the `.game` folder, or with the one you name after `-Disk`. The game is played from the keyboard, so it needs no joystick. The [main README](../../README.md) covers installing VICE, the other options and general troubleshooting.

## Getting into the game

1. Start with `bt-2.d64`. If the intro ends at `READY.`, type `LOAD"BARD'S TALE/3532",8` and then `RUN`.
2. When the game asks for the CHARACTER disk, press a key, then S on the utilities menu.
3. In the Adventurers' Guild, A adds members. The disk's ready-made party is `*SENSEIS`, with the asterisk. E leaves for the street.
4. When the game asks for the dungeon disk, attach `bt-1.d64` in VICE (Alt+8).

The trainer connects by itself once the main program has loaded. The dot under its title turns green when it has.

## Cheats

Switches on the Cheats tab. Each shows what is really in memory.

| Switch | What it does |
|---|---|
| Party invulnerability | Monsters and traps never take hits away, and never poison, stone, paralyse or kill anyone. |
| Unlimited spell points | Casting costs no spell points, in a fight or out of one, and never fails for want of them. |
| Free shopping and services | Garth's shop, Roscoe's, temples and taverns never check or take your gold. |
| One-hit kills | Any physical hit or damaging spell kills the targeted monster immediately. |

The buttons beside them act once:

| Button | What it does |
|---|---|
| Heal and cure the party | Cures poison, old age, stone, paralysis and death, and fills everyone's hits and spell points. |
| Give everyone 9,999 hits and spell points | Raises every member's maximum and current hits and spell points to 9,999. |
| Give everyone 1,000,000 gold and experience | Every member gets 1,000,000 gold and 1,000,000 experience points. |
| Raise every attribute to 18 and every spell level to 7 | St, IQ, Dx, Cn and Lk become 18, and all seven levels of all four kinds of magic are open, for every member. |

## Values

On the Values tab, type a number and press Set. Freeze holds it there.

| Value | Range | Notes |
|---|---|---|
| Hits, members 1 to 6 | 0 to 9,999 | The member's hit points now, under Cond on the roster. At 0 the member is dead. |
| Spell points, members 1 to 6 | 0 to 9,999 | The member's spell points now, under SpPt on the roster. Casting spends them. |
| Experience, members 1 to 6 | 0 to 99,999,999 | The Review Board turns enough of it into a new level. |
| Gold, member 1 | 0 to 99,999,999 | Gold carried by the first member. P on a member's sheet pools the whole party's gold onto that member. |
| Squares east | 0 to 29 | How far east the party stands: 0 to 29 in Skara Brae, 0 to 21 in a dungeon level. |
| Squares north | 0 to 29 | How far north the party stands: 0 to 29 in Skara Brae, 0 to 21 in a dungeon level. |

## Worth knowing

- The roster under the picture is redrawn only now and then, so it can show old numbers after a change. A member's own sheet (keys 1 to 6) is always up to date.
- Each button changes every member of the party, and does nothing until there is one.
- Only the first member's gold is listed. P on a member's sheet pools the party's gold onto that member.
- Squares east and north come from the game's code. They haven't been checked by walking the party, so try them with care.
- Five members join from `*SENSEIS`, not six: the disk has no record for La Det Koste.

## More

- [Clue book](../../docs/BardsTale_ClueBook.pdf): how to play and win without the trainer, and the game's own cheats and exploits.
- [How the game works inside](../../docs/BardsTale.md): every address, patch and test behind this trainer.
- [AGENTS.md](AGENTS.md): notes for changing the trainer.
