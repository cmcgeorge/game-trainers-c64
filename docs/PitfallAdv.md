# Pitfall Adv (Mark D. Rejhon, 1986)

Image examined: `PITFALLA.T64`, SHA-256 `d3269815…`. **It is not Activision's Pitfall!.** The tape image holds one file, `PITFALL ADV`, which loads to `$0801`-`$35AC`, and all of it is a BASIC program of 508 lines. There is no machine code, no sprite and no joystick routine. The program draws its scenes with PETSCII characters, asks sixteen numbered questions and reads the answers with `INPUT`. Its title screen says `HELLO` and `PITFALL ADV 1986 BY MARK D. REJHON`.

The sentence `THIS IS AN ADVENTURE GAME AND YOU HAVE ONLY ONE LIVE. *PRESS RETURN TO START*` is printed by lines 900 and 910 of the program, so it is the author's and not a cracker's. `ASS PRESENTS:` is the name in the tape image's header. It never appears on screen, and the same name is on the Pitfall II tape and the River Raid disk of the same collection. No published record of the program was found. Activision's Pitfall! needs an image of its own; nothing here applies to it.

Everything below was read from the listing and confirmed in the running game.

## Training a BASIC program

The interpreter reads the program text from RAM every time a line runs, so changing the text changes the game from the next time that line is reached. Two things make same-length changes possible:

- `GOTO` keeps its target as digit characters. Sending a branch somewhere else is a change of four characters.
- A `FOR` limit is digit characters too. It is read once, when the loop starts.

BASIC's own variables are no use as fixed addresses. They are created in the order the program first meets them, and the losing branches create some of their own (`F` after the eel, `Z` after the puzzle), so the address of `N$`, the key, depends on how earlier games went. The cheats that need a variable to look different change the line that tests it.

## How the program runs

Line 870 onwards is one game. The title (lines 10 to 860) is shown only after `RUN`, and lasts 7.4 seconds.

| | `INPUT` at line | Question | Into | Ends the game | Otherwise |
|---|---|---|---|---|---|
| | 940 | `PRESS RETURN TO START` | `A$` | | goes on whatever is typed |
| 1 | 1060 | `WALK AHEAD` | `A$` | | only `YES` goes on; anything else asks again |
| 2 | 1560 | `PICK UP RING` | `B$` | | `YES` is worth 500 points at the end |
| 3 | 1630 | `JUMP OVER OR JUMP IN` | `C$` | `OVER`: `WRONG WAY!` | goes on |
| 4 | 1960 | `WALK AHEAD` | `C$` | | `NO` goes back to question 3 |
| 5 | 2340 | `CLIMB DOWN OR GO ON` | `D$` | `GO ON`: `WRONG WAY!` | goes on |
| 6 | 2430 | `PICK UP DIAMOND` | `E$` | | `YES` is worth 500 points |
| 7 | 2510 | `WALK AHEAD` | `F$` | `NO`: `NOTHING ELSE TO DO LEFT` | goes on |
| 8 | 2680 | `SWIM AHEAD` | `G$` | `NO`: `NOTHING ELSE TO DO LEFT` | goes on |
| 9 | 2750 | `DODGE OR GO BACK FROM ELECTRIC EEL?` | `H$` | `BACK`: `ZOOM...TOUCH ZAP!` | goes on |
| 10 | 2910 | `GET UP FROM WATER?` | `I$` | `NO`: `NOTHING ELSE TO DO` | goes on |
| 11 | 3090 | `PICK UP MONEY` | `J$` | | `YES` is worth 500 points |
| 12 | 3160 | `JUMP OVER TWO TIMES` | `K$` | `NO`: `NOTHING ELSE TO DO` | goes on |
| 13 | 3300 | `WALK AHEAD` | `L$` | | `NO` goes back to line 2970, before question 11 |
| 14 | 3650 | `JUMP IN OR JUMP OVER` | `M$` | `OVER`: `WRONG WAY!` | goes on |
| 15 | 3830 | `PICK UP KEY` | `N$` | | `YES` is needed at question 16 |
| 16 | 3960 | `OPEN DOORS AND ENTER` | `O$` | anything but `YES`: `NOTHING ELSE TO DO`. `YES` without the key: `YOU HAVE NO KEY` | goes on |
| | 4190 | `WHAT WORD` | `P$` | anything but `DIAMONDS`: `WRONG!` | the walk to the crown, then the score |
| | 1750 | `WANT TO PLAY AGAIN?  TYPE YES OR NO` | `D$` | `NO`: `END` | `YES` goes to line 870; anything else asks again |

Each test is for one exact word, and at questions 3, 5, 7 to 10, 12 and 14 it is the losing word that is tested. `JUMP OVER` at question 3 is not `OVER`, so it goes on (confirmed), and so does `GO BACK` at question 9.

Every losing branch prints its message, counts through an empty loop of 3,000 to 4,500 turns (4 to 10 seconds; a loop on a variable created later runs slower) and goes to line 1680, the play-again screen. There is one life and no way back.

Lines 4690 to 4950 print the score and never add it up: `AVOIDING PITFALLS 2000 POINTS`, `TREASURE CROWN 3000 POINTS`, 500 points each for the ring, the diamond and the money if `B$`, `E$` and `J$` are `YES`, and `PICKING UP KEY 1000 POINTS`, which is always there because the doors don't open without it. The most is 7,500. No number is kept anywhere.

Four scenes scroll: each is a `FOR` loop that prints three frames per turn.

## Variables

| Address | Where | Meaning | Form |
|---|---|---|---|
| `$1223`-`$1224` | line 1090, `FORA=1TO20` | Steps in the jungle walk after question 1 (9.0 s) | two digit characters |
| `$19E7`-`$19E8` | line 1980, `FORD=1TO30` | Steps in the tunnel walk after question 4 (8.0 s) | two digit characters |
| `$25F9`-`$25FA` | line 3320, `FOR I=1TO42` | Steps in the cavern walk after question 13 (9.0 s) | two digit characters |
| `$2EC6`-`$2EC7` | line 4265, `FORX=1TO20` | Steps in the walk to the crown after the puzzle (9.7 s) | two digit characters |
| `$3598`-`$359B` | line 4940, `FORW=1TO8000:NEXTW` | How long the score stays up (20 s; about 2.5 ms a turn) | four digit characters |
| `$39`-`$3A` | BASIC | The line being run. At a question it is the line of that `INPUT`. After a program stops it keeps its last value until a command is typed | word |
| `$9D` | KERNAL | `$00` while a program runs, `$80` at `READY.` | byte |
| `$C6`, `$0277`-`$0280` | KERNAL | Keys waiting, and the keyboard buffer (ten keys) | bytes |
| `$C9`, `$CA` | KERNAL | Cursor row and column when the `INPUT` under way began | bytes |
| `$D6`, `$D3` | KERNAL | Cursor row and column now | bytes |

A walk's limit of `01` gives one turn, less than a second.

## Patches

| Cheat | Address | From → to | What the line did |
|---|---|---|---|
| Wrong answers don't end the game | `$1740` | `31 36 36 30` → `31 38 34 30` | 1640 `IF C$="OVER"THEN GOTO 1660` goes to 1840, where the right answer goes |
| | `$1D8A` | `32 33 34 34` → `32 33 35 30` | 2342 `IF D$="GO ON"THEN GOTO 2344` goes to 2350 |
| | `$1F84` | `32 35 34 30` → `32 35 36 35` | 2520 `IF F$="NO"THEN GOTO 2540` goes to 2565 |
| | `$20D0` | `32 35 34 30` → `32 37 30 30` | 2690 `IF G$="NO"THEN GOTO 2540` goes to 2700 |
| | `$216F` | `32 37 38 30` → `32 38 31 30` | 2760 `IF H$="BACK"THEN GOTO 2780` goes to 2810 |
| | `$22ED` | `32 39 34 30` → `32 39 37 30` | 2920 `IF I$="NO"THEN GOTO 2940` goes to 2970 |
| | `$24EF` | `32 39 34 30` → `33 31 38 30` | 3170 `IF K$="NO"THEN GOTO 2940` goes to 3180 |
| | `$28BE` | `33 36 38 30` → `33 37 31 30` | 3660 `IF M$="OVER"THEN GOTO 3680` goes to 3710 |
| | `$2C0F` | `4F 24 B2 22 59 45 53 22` → `4F 24 B2 4F 24 20 20 20` | 3970 `IF O$="YES"` becomes `IF O$=O$`, which is always true |
| The doors open without the key | `$2C5C` | `4E 24 B2 22 59 45 53 22` → `4E 24 B2 4E 24 20 20 20` | 4000 `IF N$="YES"` becomes `IF N$=N$` |
| Any word solves the puzzle | `$2E7A` | `34 32 33 30` → `34 32 36 30` | 4210 `IF P$<>"DIAMONDS"THEN GOTO 4230` goes to 4260, as the right word does |
| Every treasure counts at the end | `$3482` | `34 38 30 30` → `34 37 37 35` | 4770 `GOTO 4800`, taken when the ring was left, goes to 4775 and prints it |
| | `$34D4` | `34 38 35 30` → `34 38 32 30` | 4810 `GOTO 4850` goes to 4820 (diamond) |
| | `$3529` | `34 39 31 30` → `34 38 37 30` | 4860 `GOTO 4910` goes to 4870 (money) |

Questions 16 and the key have no `GOTO` on the losing side to point elsewhere: the program falls through into the message. There the comparison itself is replaced, with spaces to keep the length. BASIC skips them.

### Evidence

Each pair of runs started from the same snapshot, taken with the game waiting at the question, and was run twice with the same result. `.docs/re/pf/verify.py` repeats all of it.

| Test | Without the patch | With it |
|---|---|---|
| `OVER` at question 3 | play-again screen | question 4 |
| `GO ON` at question 5 | play-again screen | question 6 |
| `NO` at question 7 | play-again screen | question 8 |
| `NO` at question 8 | play-again screen | question 9 |
| `BACK` at question 9 | play-again screen | question 10 |
| `NO` at question 10 | play-again screen | question 11 |
| `NO` at question 12 | play-again screen | question 13 |
| `OVER` at question 14 | play-again screen | question 15 |
| `NO` at question 16 | play-again screen | the puzzle |
| `NO` at question 15, then `YES` at 16 | play-again screen | the puzzle (`door`) |
| `MONDAIDS` at the puzzle | play-again screen, no score | the walk to the crown and all six score lines (`puzzle`) |
| Ring, diamond and money refused, game won | three score lines | all six (`treasures`) |
| Walk limits written as 1, the game's value and twice that | 9.0, 8.0, 9.0 and 9.7 s | 0.4 to 0.9 s at 1; 17.9, 15.7, 17.7 and 18.6 s doubled |
| Score pause written as 1000 and 9999 | 20 s | 2 s and 25 s |
| The trainer's own code against VICE, all four cheats on, then off | | `BACK` at question 9 goes on; 33 bytes changed, and every byte back afterwards |

## Actions

- **Type the right answer** reads the line at `$39`. If a program is running (`$9D` is 0), the line is one of the nineteen `INPUT` lines and the cursor is still where the `INPUT` began, it writes the answer and a RETURN into the keyboard buffer at `$0277` and then their count into `$C6`. `INPUT` reads the screen line and not the keys, so with letters already typed the answer would be joined to them; the button asks for them to be deleted instead. It played a whole game by itself from the start prompt to `WANT TO PLAY AGAIN`.
- **Shorten every walk** writes `01` into the four walk limits. **Restore the walks** writes `20`, `30`, `42` and `20`.

## The game's own loopholes

Tested in VICE for the strategy guide.

- RETURN alone leaves a variable as it was. In a first game that is an empty word, which is none of the losing words, so only questions 1, 15, 16 and the puzzle need typing. The variables survive `GOTO 870`, so after a game won with full answers, RETURN alone at every prompt wins again with all 7,500 points.
- RUN/STOP stops the program during a walk or a pause, but not at a question: `INPUT` doesn't look at it. `CONT` carries on. After a losing message, RUN/STOP and `GOTO` to the line the right answer would have reached undoes the mistake (`GOTO 1840` after `WRONG WAY!` at question 3 reached question 4; `GOTO 4040` after `YOU HAVE NO KEY` reached the puzzle).
- `B$="YES":E$="YES":J$="YES":GOTO 4260` typed after RUN/STOP in the first walk went straight to the crown and printed all six score lines.
- RUN/STOP held while RETURN is pressed does nothing at a question: with both down the keyboard scan sees only RUN/STOP.

## Signatures

| Address | Text |
|---|---|
| `$096C` | `PITFALL ADV 1986`, in line 140 |
| `$1000` | `THIS IS AN ADVEN`, in line 900 |
| `$2DD4` | `UNSCRAMBLE THESE`, in line 4120 |
| `$359C` | The end of the program: `:NEXTW`, line 4950 `GOTO 1680` and the first byte of the end marker |

A BASIC line of a different length anywhere in the program moves the last signature, so a listing someone has edited is not taken for this one.
