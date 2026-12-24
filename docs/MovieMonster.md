# The Movie Monster Game (Epyx, 1986)

Image examined: `Movie Monster Game.d64`, SHA-256 `8c86bc83…`, the Nostalgia release `movie mon.+2`. Its loader brings in the 420-block `- moviemonster -` file and offers two cheats of its own, "endurance" and "actions". Leave them at NO for the trainer, or set YES and the trainer shows them as on. The disk also carries the original instructions (`dox movie m.`).

Everything below was read from the code and confirmed in the running game, with Mr. Meringue escaping San Francisco and Godzilla at lunch in the same city.

## Memory

The marquee and the cinema are one program and the film is another, loaded when the film starts. The trainer's signatures are in the film's code, so it connects only while a film is running. The film's code was the same for both monsters and both objectives tried.

## How the variables were found

The panel at the bottom is a text screen at `$F400`. Store watchpoints on it led to the score printer at `$3DC3`, the clock printer at `$39C1` and the bar painter at `$3FF4`, which is called with `LDA $B7` for endurance and `LDA $B8` for hunger. The names of the actions are plain text at `$3ADA`.

## Variables

| Address | Meaning | Form |
|---|---|---|
| `$15`-`$1A` | Score | one decimal digit per byte |
| `$B6`, `$B7` | Endurance, `$FFFF` full. The bar shows `$B7` | word, low byte first |
| `$B8` | Hunger in a Lunch film, 255 at the start | byte |
| `$709E` | Scream power, 100 at the start | byte |
| `$709F` | Weapon power: fire, goo, laser, web or sonic weapon | byte |
| `$70A0` | Atomize power | byte |
| `$11` | Monster: 0 Godzilla, 1 Mr. Meringue… | byte |
| `$13` | Objective: 0 Escape, 1 Lunch, 2 Search, 3 Destroy landmark, 4 Beserk | byte |
| `$1B` | Non-zero once the objective is met | byte |
| `$BA` | Set when endurance runs out; starts the death scene | byte |

Damage goes through `$3EFE`, which subtracts an amount from a table chosen by the monster (`$11`) from `$B6`/`$B7`. If that borrows, `$3F1F` sets endurance to 0 and `$BA` to `$FF`; nothing else sets `$BA`. `$3F37` adds a little back every few frames, up to `$FFFF`.

Each special action checks its power first (`BMI` returns without acting), subtracts a cost from a per-monster table and stores the result (`$3C45`, `$3C66`, `$3CAA`, `$3D1B`).

Leaving the city at any edge ends the film (`$3617`). If `$1B` is set it first adds the objective's bonus. Escape and Beserk set `$1B` at the start (`$404B`, `$408A`); Lunch sets it when a bite takes hunger below zero (`$202B`); Search and Destroy set it when the young one or the landmark is found (`$2190`).

Doing the job in Lunch, Search and Destroy pays 2,500 on the spot (`$202F`, `$218B`; *read only from code*). What leaving then adds was measured by running the exit routine once for each objective: Escape 2,500, Lunch 2,000, Search 0, Destroy 1,500, Beserk 2,500. Walking off an edge wasn't managed in VICE: about 240 seconds of game time in each of four directions didn't reach one.

## Patches

| Cheat | Address | From → to | What the code did |
|---|---|---|---|
| Unlimited endurance | `$3F1A` | `85` → `A5` | `STA $B7` becomes `LDA $B7`, so the high byte keeps its value |
| | `$3F1C` | `90 01` → `90 00` | `BCC $3F1F` now lands on the `RTS` that follows it |
| Unlimited special actions | `$3C45`, `$3C66`, `$3CAA`, `$3D1B` | `8D` → `AD` | `STA` of the new power becomes `LDA` of the old one |

The Nostalgia endurance cheat changes `$3F1A` only, so with it alone the trainer shows "Unlimited endurance" as partly on. That is the true state: `BCC $3F1F` still sees the borrow from the subtraction, so a monster whose endurance is already low still dies. The actions cheat is the same four bytes as the trainer's. After `LDA` the `BPL` that follows tests the unchanged, positive power, so the action is never refused.

### Evidence

Each pair of runs started from the same snapshot with the same input.

| Test | Without the patch | With it |
|---|---|---|
| Mr. Meringue under attack, 40 s, no input | endurance `$57FF` → 0, dead | `$57FF` → `$65EF` |
| The same from `$08FF` | dead | `$08FF` → `$16EF` |
| The same from `$08FF`, Nostalgia's byte alone | dead | dead |
| Six screams | scream power 100 → negative, screams refused | 100 → 100 |
| Trainer connected, both cheats on, 40 s | | endurance 88 → 102 |

## Signatures

| Address | Code |
|---|---|
| `$3F37` | Recover endurance |
| `$3DC3` | Print the score |
| `$3FF4` | Draw a bar in the panel |
| `$394D` | Once a second: the clock and the panel |
