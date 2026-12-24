# Repository guidelines

C#/WPF live-memory trainers for Commodore 64 games under VICE. Windows only, x64, `net8.0-windows`. This repository shares no code with the DOS trainers in `GameTrainers`.

## Layout

| Path | Contents |
|---|---|
| `src/C64Trainers.Core/Memory` | `ViceProcess` (process access), `RamLocator` (finds the C64's 64 KB), `IC64Memory`, `ArrayMemory` (tests) |
| `src/C64Trainers.Core/Games` | `GameDefinition` and its parts, `ValueCodec`, `TrainerSession` (the engine) |
| `src/C64Trainers.Wpf` | The one window every trainer uses, its view models and theme |
| `src/<Game>Trainer` | `Game/` holds everything known about the game; `Program.cs` opens the window; `README.md` is for players and `AGENTS.md` for whoever changes that trainer |
| `test/FormatCheck` | Headless checks |
| `docs` | One reverse-engineering document per game, and a strategy guide or clue book (PDF) for playing it |
| `scripts` | Python helpers for VICE binary monitor access, 6502 disassembly, live-memory reading, automated trainer verification, and gameplay recording |

Before you change a trainer, read the `AGENTS.md` in its folder. It lists what is easy to break there and what was never confirmed.

Dot-folders are git-ignored and must stay that way: `.game` (copyrighted disk images), `.data` (memory dumps, which contain game code), `.tools` (a portable VICE), `.docs` (scratch notes).

## How it works

**Finding the C64.** VICE keeps the C64's RAM in one 64 KB array in `x64sc.exe`'s static data. Inside it every byte is at its C64 address, so finding one known piece of code gives the address of everything. `RamLocator` searches module data first, then the heap, and accepts a place only if *all* of the game's signatures line up. Two complete matches are an error, not a choice. VICE's binary monitor is not used: it would need a command-line option, and it pauses emulation for every command.

**Writing.** `TrainerSession` re-reads memory and re-checks the signatures immediately before every write, because the player can reset the machine or load something else at any moment. Keep it that way: never write through `IC64Memory` directly.

**Patches.** A patch site replaces known bytes with known bytes of the same length, and anything unfamiliar is left alone. Sites are re-applied on every poll. The state shown comes from memory, so where a crack's own trainer changes the same instruction, use the same replacement bytes and the two will agree.

**Numbers.** C64 games seldom store plain integers. `ValueCodec` covers the forms met so far: packed decimal and 16-bit words in either byte order, one digit per byte (as a number or as its character), and bytes. A field whose plain number would mislead, such as a time of day, gives a `Format` for showing it.

## Adding a game

1. Start VICE with `-binarymonitor -binarymonitoraddress ip4://127.0.0.1:6502` and take a full RAM dump (`python .\scripts\vice_mon.py dump .data\<game>_play.bin`) while the game is being played. Disk files are nearly always compressed. Look at what the image holds before planning anything: `PITFALLA.T64` is a BASIC adventure and not Pitfall!, and `1943.T64` is not Capcom's game. A file with no `SYS` line may be BASIC from end to end. Detokenise it and the listing is the whole game: a `GOTO` target or a `FOR` limit is digit characters that can be replaced in place, `$39`/`$3A` is the line being run, and the variables have no fixed addresses.
2. Look for the code that draws the status display (`python .\scripts\dis6502.py .data\<game>_play.bin 0x<addr> <count>`; without the `0x` the address is read as decimal). It names the variables it prints. Text with placeholders is the quickest way in.
3. Confirm every variable by writing to it and reading the game's own screen. A byte that code only initialises, or reaches through an index, may not be what it looks like: Master of Magic's "carrying capacity" was one object's place in an object table, and The Bard's Tale packs three attributes into each pair of bytes, not five bits in a row. Read the code that unpacks a value before writing it. Confirm every patch against a control run from the same snapshot, with the same input and no patch. `.\scripts\live_test.py` drives three of the trainers against VICE (Kung-Fu Master, with a control run, Master of Magic and The Bard's Tale); it first closes every VICE that is running. A patch that "works" without a control run has not been tested. A cheat the game has built in may be a flag and not code: 1943's hidden cheat sets bit 7 of `$2D19`, and that byte is the trainer's patch site. A value the game writes back every frame for as long as some condition holds (Pitfall II's cross, while Harry stands on one) won't take a write in one snapshot and will in another. A release's trainer can break the game it cheats: BAM's 1942 leaves the ROLLS row blank, so compare the screen with the variable before trusting either. Before writing a position, look for the game's own routine that moves the player: Pitfall II's trainer points the flight back to a cross at the place wanted.
4. Choose at least three signatures of 12 bytes or more: code the trainer never changes, present in every stage and every version you support. In a game that swaps overlays in and out of upper RAM (such as Killed Until Dead), put all signatures in the resident engine so the trainer stays connected while overlays change. A release's menu can have the game's code in memory already. If the trainer should wait for the game, add a signature on data the game sets up only when it starts, as River Raid's does with its panel text at `$0500`.
5. Add the project to the solution, to `Run.ps1`, to `FormatCheck.csproj` and to `GameChecks.All`, and write its document in `docs` and its `README.md` and `AGENTS.md` in the project folder. `dotnet sln add` rewrites the whole solution file, so add the entries by hand in the existing style.

Driving VICE from a script:

- The monitor's keyboard command feeds the KERNAL's buffer. These games read the keyboard hardware directly, so post `WM_KEYDOWN`/`WM_KEYUP` to the VICE window instead.
- The monitor's joystick command had no effect in VICE 3.10. Use the number pad as the joystick (`JoyDevice1`/`JoyDevice2` = 1) and post keys.
- The `WarpMode` resource no longer exists. `Speed` works (percent), but 0 ran at normal speed; 800 gave about seven times.
- Restoring a snapshot can open a sound error dialog, which blocks input until it is closed. Posted keys then vanish silently: look for windows titled "VICE Error", close them, and post to the window titled "VICE (C64SC)", not just the first window of the process.
- Store checkpoints (monitor command `0x12`) find the code that changes a variable fastest. A hit arrives as a checkpoint event (type `0x11`, request id `0xFFFFFFFF`) followed by a stop event; every other command also produces a stop event, so don't treat any stop as a hit. A checkpoint on something redrawn every frame never goes quiet, so give the wait a time limit.
- Save and restore snapshots with commands `0x41` and `0x42` to repeat a control run from the same moment. Command `0x84` returns the screen as 8-bit palette indexes, which is enough to see where the game is.
- Some loaders don't survive warp mode: Kane hangs at `READY.` if it is autostarted with `-autostart-warp`.
- A posted key can be too short. Jet Set Willy's intro missed Space held for 0.15 s and took it held for 0.6 s. Spy Hunter's F1, F3 and F7 need 0.7 s, and it loses any key pressed while its jingle plays.
- The first key posted after restoring a snapshot is sometimes lost, so run every control pair twice.
- VICE's remote text monitor (`-remotemonitor`, a second port) has `attach "file" 8`, which swaps disks with no hotkey. Wait for the game's load to finish first: a loader reads whatever disk is in the drive.
- A checkpoint on the game's print-a-character routine logs everything it says, which is quicker than reading a bitmap screen. Don't post keys while it is logging: they are lost while the emulation is stopped.
- A game that waits for a key can often be made to act by writing keys into its own key buffer, as Centauri Alliance's trainer does to redraw after moving the party.
- A posted key carries no shift state, so VICE's default symbolic keymap can't be sent shifted characters such as `*`. Set `KeymapIndex` to 1 (positional) and post the key where the C64 has it: `*` is the PC's `]`.
- The Bard's Tale reads its menus through the KERNAL, so the monitor's keyboard command works there, but its name prompt and street commands read the hardware and need posted keys.
- A crack's own cheat menu is a free map. Answer every question both ways, play to the same point, and compare memory: the bytes that differ in code are the crack's patches.
- A checkpoint made with stop set to 0 still counts its hits, and command `0x11` with its number returns the count (four bytes at offset 13 of the reply). Counting how often an instruction runs, with and without a patch, measures what no variable records, such as shots fired or times hit, and doesn't change the timing. A stopping checkpoint on a byte stored every frame slowed River Raid enough to change what the same input did.
- RESTORE is Page Up in VICE. A posted Page Up arrives only with the extended-key bit (bit 24 of `lParam`) set.
- A game can use both joystick ports. Spy Hunter steers from port 1 and takes its second button from port 2: keep the number pad on one port and give the other a keyset joystick through the monitor (`JoyDevice2` = 2, `KeySetEnable` = 1, `KeySet1Fire` = 120, then post `X`). The `JoyDevice` resources can be changed while VICE runs.
- A BASIC program that reads with `INPUT` takes keys written to the KERNAL's buffer at `$0277`, with their count written to `$C6` last. Check first that nothing has been typed: the cursor (`$D6`, `$D3`) is still where the `INPUT` began (`$C9`, `$CA`). RUN/STOP stops such a program between statements, not at the `INPUT`.
- A loader that sits at a cursor may be reading the keyboard through the KERNAL (the PC is at `$E5CD`). Spy Hunter's copy wants Return twice.
- Restoring a snapshot restores the drive too, and after it a game's own saves no longer reach the disk image. Test a release's high-score saver from a fresh start, and on a copy of the image: River Raid's really writes to it.
- A panel drawn in a game's own character set can't be found by searching for screen codes. Read the codes off digits you can see (Commando's `0` is `$21`); the code that writes those cells names the variables.
- To lose a life on demand, set the game's own death flag. The cheapest control run of all is a snapshot in which the player is about to be hit with no input, because no posted key has to arrive.
- Writing through the monitor's default bank (the CPU's view) reaches the VIC registers, so a sprite can be put where a test needs it. The trainer can't do that: it sees only RAM.
- A script that takes a screenshot on every pass of a tight loop can hang with the monitor connection open, and VICE then answers nobody else. Kill the script by its own process id, not VICE.

## Build and test

`.\Run.ps1 -Test` builds everything and runs `FormatCheck`, which exits 0 or 1. It needs no emulator. With the dumps in `.data` it also checks the definitions against real game memory; without them those checks are skipped with a note. It builds the real windows and lays out every tab, so it catches binding errors.

It does not prove that a cheat works. After changing an address or a patch, test it in the running game.

`GameChecks` picks buttons by their position in `Actions`, so update it when you add or reorder them. The tables in each trainer's `README.md` repeat the names, ranges and help texts of its definition and nothing checks them, so change both together.

## Style

Match the surrounding code: file-scoped namespaces, `sealed` classes, XML comments on public members, constants for addresses, warnings as errors. Comments say why. Messages shown to the player say what happened and what to do next, in plain words.
