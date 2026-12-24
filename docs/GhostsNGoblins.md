# Ghosts 'n Goblins (Elite Systems, 1986)

By Chris Butler, with music by Mark Cooksey. Image examined: `GHOSTNG1.D64`, SHA-256 `49d2f846…`, the Remember release `ghosts'n goblins+7`. Once unpacked, the game stays in RAM from `$0800` upwards across all four stages.

The release opens with an intro (Space) and a page of instructions (Space), and then asks `PLAY HIGHSCORE OR TRAINER GAME [H/T]`. `H` asks only whether to reset the high scores. `T` asks seven questions: unlimited lives, unlimited time, invincibility, the weapon to start with (`1` to `5`), never losing it, the level to start on (`1` to `4`) and a level skip on the Commodore key. Answer N and leave the cheats to the trainer, or Y and the trainer shows them as on. Its signatures and patch sites are the same in both games, and on level 3 as on level 1.

Everything below was read from the code and confirmed in the running game.

## How the variables were found

The lower panel draws `TIME`, `WEAPON`, `SCORE`, `TOP` and the row of knights on the character screen at `$CC00`. Following the panel printer and the Remember release's own patches led to the score and timer block at `$3598`-`$359C`, the high-score table at `$0D78`, and Sir Arthur's state bytes at `$3527`-`$3536`.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$3598`-`$3599` | Score, kept in hundreds (the last two zeros on screen are fixed) | packed decimal, high pair first |
| `$0D78`-`$0D79` | High score (`TOP`), also kept in hundreds | packed decimal, high pair first |
| `$359A` | Lives | byte |
| `$359B`-`$359C` | Stage clock, minutes (`$359B`) then seconds (`$359C`) | packed decimal, high pair first |
| `$3527` | Armour state: `$40` steel armour, `$80` boxers, `$C0` dead | byte |
| `$3528` | Weapon: `1` lance, `2` torch, `3` sword, `4` axe, `5` shield | byte |
| `$3536` | Stage, shown to the player as levels 1 to 4, `0`-`3` (`0` graveyard and forest, `1` ice palace and village, `2` clouds and fire bridge, `3` caverns and castle) | byte |

The arcade game calls weapon `3` a dagger. The names here are the ones the release's starting-weapon question uses.

Each life starts with `2:59` on the clock. A score of 50,000 gives an extra life (confirmed: `5` → `6`). After the ending the game returns to stage `0` with the score and lives kept.

When a life starts, `$28E0` writes `$40` to `$3527` to put Arthur in steel armour. When an enemy or projectile hits him, `$1141` checks for invulnerability frames and `$1165` runs `CLC; ADC #$40; STA $3527; BMI $1176`. The first hit turns `$40` into `$80` (boxers) and calls `$28C1` to scatter the armour pieces; the second turns `$80` into `$C0`, which takes the `BMI` branch into the death sequence and eventually runs `DEC $359A` at `$0936`.

The stage clock ticks every 50 frames at `$0F2B`-`$0F54`. In decimal mode, `$0F3C` subtracts 1 from the seconds at `$359C`, and when a borrow occurs `$0F45` resets seconds to `$59` and subtracts 1 from the minutes at `$359B`. When both bytes reach zero (`$0F54`), Arthur dies even if collision invincibility is on.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited lives | `$0936` | `CE 9A 35` → `AD 9A 35` | `DEC $359A` becomes `LDA $359A` |
| Invincibility | `$1141` | `A9 FC` → `60 FC` | The player hit handler returns at once |
| Keep steel armour | `$1166` | `69 40` → `69 00` | `ADC #$40` on `$3527` becomes `ADC #$00`, so a hit without invincibility leaves the armour on |
| Freeze the stage clock | `$0F3C` | `E9 01` → `E9 00` | `SBC #$01` on the seconds becomes `SBC #$00` |
| Keep current weapon | `$172D` | `8D 28 35` → `AD 28 35` | `STA $3528` when picking up a dropped weapon pot becomes `LDA $3528` |

The first, second, fourth and fifth patches use the same replacement bytes as the Remember release, so the trainer and the release's startup menu agree on whether each cheat is on.

### Evidence

Each pair of runs started from the same Stage 1 snapshot with the same input.

| Test | Without the patch | With it |
|---|---|---|
| Clock set to `0:01`, wait 3 s | clock `0:01` → `0:00`, lives `5` → `4` | lives `5` → `5` (`lives`), or clock stays `0:01` (`clock`) |
| Walk right into zombies for 6 s | armour `$40` → `$80` (boxers) → `$C0` (dead) | armour stays `$40` (`invincible` or `armour`) |
| Pick up a torch pot while holding the sword | weapon `3` → `2` | weapon stays `3` (`weapon`) |
| Trainer connected, all cheats on, actions invoked | | armour `$40`, clock `3:00`, weapon `3` / `5` |

### Published POKEs

- `POKE 7086,n` changes what a killed monster turns into (`$1BAE`, the operand of `LDA #$04`). The guide lists the values tried.
- `POKE 4170,10` changes `$104A` from `$34` to `$0A`. It switches off every touch, not only the monsters': with it Arthur took no hits in 8.4 s, standing or walking, where the control run lost its armour or a life, but a key dropped on him wasn't picked up either (the control run took it). `POKE 4170,52` puts the old value back. The trainer's *Invincibility* patches the hit handler instead and doesn't have this fault.

## Actions

- **Restore steel armour** writes `$40` to `$3527`.
- **Reset clock to 3:00** sets the stage clock at `$359B`-`$359C` to `3:00`.
- **Equip sword** and **Equip shield** write `3` or `5` to `$3528`.

## Signatures

| Address | Code |
|---|---|
| `$0954` | Compare score at `$3598` against the high score at `$0D78` |
| `$0F88` | Add points in decimal mode to `$3598`-`$3599` |
| `$28E0` | Initialise steel armour (`$3527 = $40`) and sprite colours on spawn |
