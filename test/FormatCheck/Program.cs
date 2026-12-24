using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using BardsTaleTrainer.Game;
using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;
using C64Trainers.Wpf;
using CentauriAllianceTrainer;
using CentauriAllianceTrainer.Game;
using CommandoTrainer.Game;
using GhostbustersTrainer.Game;
using GhostsNGoblinsTrainer.Game;
using JetSetWillyTrainer;
using JetSetWillyTrainer.Game;
using KaneTrainer.Game;
using KarateChampTrainer.Game;
using KaratekaTrainer.Game;
using KilledUntilDeadTrainer.Game;
using KungFuMasterTrainer.Game;
using LastNinjaTrainer.Game;
using MasterOfMagicTrainer.Game;
using MovieMonsterTrainer.Game;
using NineteenFortyThreeTrainer.Game;
using NineteenFortyTwoTrainer.Game;
using PhantomsOfTheAsteroidTrainer;
using PhantomsOfTheAsteroidTrainer.Game;
using PitfallAdvTrainer.Game;
using PitfallIITrainer.Game;
using PitstopIITrainer.Game;
using RaidOverMoscowTrainer.Game;
using RiverRaidTrainer.Game;
using SpyHunterTrainer.Game;
using TransformersTrainer.Game;

namespace FormatCheck;

/// <summary>Headless checks. Needs no emulator; uses memory dumps from .data if they are there.</summary>
internal static class Program
{
    [STAThread]
    private static int Main()
    {
        Group("Number formats", CoreChecks.Codecs);
        Group("Finding the C64's memory", CoreChecks.Locator);
        Group("Session", CoreChecks.Sessions);
        Group("Definitions", GameChecks.Definitions);
        // These wait on timers, so keep them off the WPF thread.
        Group("Ghostbusters", () => Task.Run(GameChecks.Ghostbusters).GetAwaiter().GetResult());
        Group("Raid Over Moscow", () => Task.Run(GameChecks.RaidOverMoscow).GetAwaiter().GetResult());
        Group("Phantoms of the Asteroid", () => Task.Run(GameChecks.Phantoms).GetAwaiter().GetResult());
        Group("Kung-Fu Master", () => Task.Run(GameChecks.KungFuMaster).GetAwaiter().GetResult());
        Group("Master of Magic", () => Task.Run(GameChecks.MasterOfMagic).GetAwaiter().GetResult());
        Group("The Bard's Tale", () => Task.Run(GameChecks.BardsTale).GetAwaiter().GetResult());
        Group("Kane", () => Task.Run(GameChecks.Kane).GetAwaiter().GetResult());
        Group("Karateka", () => Task.Run(GameChecks.Karateka).GetAwaiter().GetResult());
        Group("The Movie Monster Game", () => Task.Run(GameChecks.MovieMonster).GetAwaiter().GetResult());
        Group("Transformers", () => Task.Run(GameChecks.Transformers).GetAwaiter().GetResult());
        Group("Jet Set Willy", () => Task.Run(GameChecks.JetSetWilly).GetAwaiter().GetResult());
        Group("Centauri Alliance", () => Task.Run(GameChecks.CentauriAlliance).GetAwaiter().GetResult());
        Group("Killed Until Dead", () => Task.Run(GameChecks.KilledUntilDead).GetAwaiter().GetResult());
        Group("Ghosts 'n Goblins", () => Task.Run(GameChecks.GhostsNGoblins).GetAwaiter().GetResult());
        Group("Karate Champ", () => Task.Run(GameChecks.KarateChamp).GetAwaiter().GetResult());
        Group("Pitstop II", () => Task.Run(GameChecks.PitstopII).GetAwaiter().GetResult());
        Group("The Last Ninja", () => Task.Run(GameChecks.LastNinja).GetAwaiter().GetResult());
        Group("1942", () => Task.Run(GameChecks.NineteenFortyTwo).GetAwaiter().GetResult());
        Group("1943: One Year After", () => Task.Run(GameChecks.NineteenFortyThree).GetAwaiter().GetResult());
        Group("Commando", () => Task.Run(GameChecks.Commando).GetAwaiter().GetResult());
        Group("Pitfall Adv", () => Task.Run(GameChecks.PitfallAdv).GetAwaiter().GetResult());
        Group("Pitfall II: Lost Caverns", () => Task.Run(GameChecks.PitfallII).GetAwaiter().GetResult());
        Group("River Raid", () => Task.Run(GameChecks.RiverRaid).GetAwaiter().GetResult());
        Group("Spy Hunter", () => Task.Run(GameChecks.SpyHunter).GetAwaiter().GetResult());
        Group("Windows", Windows);
        Group("Memory dumps", Dumps);
        Console.WriteLine($"{Check.Passed} passed, {Check.Failed} failed");
        return Check.Failed == 0 ? 0 : 1;
    }

    private static void Group(string name, Action checks)
    {
        int before = Check.Passed + Check.Failed;
        Console.WriteLine(name);
        try { checks(); }
        catch (Exception ex) { Check.That(false, $"{name} stopped: {ex}"); }
        Console.WriteLine($"  {Check.Passed + Check.Failed - before} checks");
    }

    /// <summary>Builds the real windows, lays out every tab, and drives them through their view models.</summary>
    private static void Windows()
    {
        foreach (var game in GameChecks.All)
        {
            var extra = ExtraTab(game);
            var window = extra is { } tab ? new TrainerWindow(game, tab) : new TrainerWindow(game);
            var trainer = window.ViewModel;
            var tabs = (TabControl)window.FindName("Tabs");
            Check.Equal(extra is null ? 3 : 4, tabs.Items.Count, game.Name + ": tabs");

            var content = (FrameworkElement)window.Content;
            var memory = new ArrayMemory(Fake.Image(game));
            foreach (bool attached in new[] { false, true })
            {
                if (attached) Check.That(trainer.Attach(memory), game.Name + ": window attaches");
                for (int i = 0; i < tabs.Items.Count; i++)
                {
                    tabs.SelectedIndex = i;
                    content.Measure(new Size(860, 640));
                    content.Arrange(new Rect(0, 0, 860, 640));
                    content.UpdateLayout();
                    window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                }
                Check.That(content.ActualWidth > 0, $"{game.Name}: lays out {(attached ? "connected" : "waiting")}");
                Check.Equal(attached, trainer.Actions[0].Command.CanExecute(null), $"{game.Name}: buttons follow the connection");
            }

            if (game == JetSetWillyGame.Definition) RoomsTab(window, memory);

            var onTop = FindAll<CheckBox>(content).Single(c => AutomationProperties.GetAutomationId(c) == "keep-on-top");
            onTop.IsChecked = true;
            bool raised = window.Topmost;
            onTop.IsChecked = false;
            Check.That(raised && !window.Topmost, game.Name + ": Keep on top follows its check box");

            var row = trainer.Fields.First(f => f.IsEditable);
            row.Input = "abc";
            row.SetCommand.Execute(null);
            Check.That(trainer.Message.Contains("whole number"), game.Name + ": text is refused");
            row.MaxCommand.Execute(null);
            Check.Equal(row.Field.Maximum, trainer.Session.Read(row.Field), game.Name + ": Max");
            row.Input = "5";
            trainer.PollAsync().GetAwaiter().GetResult();
            Check.Equal("5", row.Input, game.Name + ": polling leaves what is being typed alone");
            row.IsFrozen = true;
            trainer.PollAsync().GetAwaiter().GetResult();
            Check.Equal(row.Field.Clamp(5), trainer.Session.Read(row.Field), game.Name + ": Freeze uses the typed value");
            row.IsFrozen = false;

            var patch = trainer.Patches[0];
            patch.IsOn = true;
            Check.Equal(PatchState.On, patch.Patch.GetState(memory.Ram), game.Name + ": check box turns a cheat on");
            memory.Writes.Clear();
            var other = trainer.Patches[1];
            foreach (var site in other.Patch.Sites) site.Patched.CopyTo(memory.Ram, site.Address);
            trainer.PollAsync().GetAwaiter().GetResult();
            Check.That(other.IsOn && memory.Writes.Count == 0, game.Name + ": a cheat the disk turned on is shown, not undone");

            memory.Broken = true;
            trainer.PollAsync().GetAwaiter().GetResult();
            Check.That(!trainer.IsAttached && row.Current == "–" && trainer.Status.Contains("stopped"), game.Name + ": shows that the game has stopped");
            trainer.Dispose();
        }
    }

    /// <summary>Jet Set Willy's rooms and items, and the room on screen drawn cell by cell from them.</summary>
    private static void JetSetWillyDump(string file, byte[] ram)
    {
        Check.That(ram.AsSpan(RoomTeleporter.RoutineAddress, RoomTeleporter.OriginalCode.Length).SequenceEqual(RoomTeleporter.OriginalCode), file + ": room for the teleporter");
        Check.That(Mansion.RoomName(ram, 33) == "The Bathroom" && Mansion.RoomName(ram, 3) == "At the Foot of the Megatree" && Mansion.RoomName(ram, 22) == "To the Kitchens Main Stairway", file + ": room names");
        var items = Mansion.ReadItems(ram);
        Check.That(items.Count == Mansion.ItemCount && items.All(i => i.Room < Mansion.RoomCount && i.X < Mansion.Width && i.Y < Mansion.Height), file + ": the item table");
        Check.That(Enumerable.Range(0, Mansion.RoomCount).All(r => Mansion.LandingSpot(ram, r, new RoomPoint(15, 7)) is not null), file + ": somewhere to stand in every room");

        Check.Equal(file != "jsw_title.bin", JetSetWillyGame.InPlay(ram), file + ": whether a game is under way");
        if (!JetSetWillyGame.InPlay(ram)) return;
        int room = ram[JetSetWillyGame.RoomAddress];
        // The screen is at $7C00, with four columns of border either side of the room. Each character's low five
        // bits say what the cell is: the four kinds of map cell, then stairs, conveyor and item.
        var stairs = Mansion.StairCells(ram, room).ToHashSet();
        var conveyor = Mansion.ConveyorCells(ram, room).ToHashSet();
        int wrong = 0;
        for (int y = 0; y < Mansion.Height; y++)
            for (int x = 0; x < Mansion.Width; x++)
            {
                var at = new RoomPoint(x, y);
                int expected = items.Any(i => i.Room == room && !i.Collected && i.X == x && i.Y == y) ? 6
                    : conveyor.Contains(at) ? 5 : stairs.Contains(at) ? (room == Mansion.MovingStairsRoom ? 5 : 4) : (int)Mansion.CellAt(ram, room, x, y);
                if ((ram[0x7C00 + y * 40 + x + 4] & 0x1F) != expected) wrong++;
            }
        Check.Equal(0, wrong, $"{file}: {Mansion.RoomName(ram, room)} is drawn as its record describes");
    }

    /// <summary>Centauri Alliance's party, the map recognised, and whether the party is walking around.</summary>
    private static void CentauriAllianceDump(string file, byte[] ram)
    {
        Check.That(Party.Name(ram, 0) == "Ransom" && Party.Name(ram, 6) == "Myriel" && !Party.IsPresent(ram, 7), file + ": the ALLIES party");
        Check.Equal("Lunabase", World.Identify(ram)?.Name, file + ": the map is recognised");
        Check.Equal(file == "ca_luna.bin", World.IsExploring(ram), file + ": whether the party is walking around");
        Check.Equal(World.EventNames[0x04], World.DescribeEvent(World.EventAt(ram, 10, 6) ?? 0), file + ": Alliance HQ is where the party came out");
        var walls = World.Walls(ram, 9, 6);
        Check.That(World.IsDoor(walls[0]) && walls[2] == 0, file + ": a door into HQ to the north, open street to the south");
        if (file != "ca_luna.bin") return;
        // Draw the real map without a screen: a wall or door on every edge of the map, and the party's arrow on top.
        var canvas = new AreaMapCanvas();
        canvas.Update(ram);
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen()) canvas.Draw(dc);
        var drawing = visual.Drawing;
        Check.That(drawing.Children.Count > 600 && drawing.Children[^1] is GeometryDrawing { Brush: SolidColorBrush { Color: var c } } && c == Colors.Magenta
            && drawing.Bounds.Width >= AreaMapCanvas.Cell * World.Size, file + ": the map draws, with the party last: " + drawing.Children.Count);
        var copy = (byte[])ram.Clone();
        var memory = new ArrayMemory(copy);
        var session = new TrainerSession(CentauriAllianceGame.Definition);
        Check.That(session.Attach(memory), file + ": attaches");
        Check.That(CentauriAllianceGame.Definition.Actions[3].Run(session, default).GetAwaiter().GetResult().Contains("Lunabase")
            && Enumerable.Range(0, 256).All(k => World.Contents(copy, 15 - k / 16, k % 16).HasFlag(Square.Seen))
            && Enumerable.Range(0, 256).All(k => (copy[World.NorthWalls + k] & 0xBF) == (ram[World.NorthWalls + k] & 0xBF)), file + ": reveal marks every square seen and changes nothing else");
    }

    /// <summary>Clicks a Go button on Jet Set Willy's Rooms tab and checks that it asks for its own room.</summary>
    private static void RoomsTab(TrainerWindow window, ArrayMemory memory)
    {
        var trainer = window.ViewModel;
        "  THE WINE  CELLAR  "u8.CopyTo(memory.Ram.AsSpan(Mansion.RecordAddress(48)));
        trainer.PollAsync().GetAwaiter().GetResult();
        var view = (RoomsView)((TabItem)((TabControl)window.FindName("Tabs")).Items.Cast<TabItem>().First(t => "Rooms".Equals(t.Header))).Content;
        var go = FindAll<Button>(view).Single(b => AutomationProperties.GetAutomationId(b) == "room-48-go");
        Check.That(go.IsEnabled, "Jet Set Willy: Go is available while the game is running");
        go.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        for (int i = 0; i < 100 && trainer.IsBusy; i++) window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Background);
        // The fake image has no teleporter code, so the trainer refuses; what matters is that it was this room it tried.
        Check.That(!trainer.IsBusy && trainer.Message.Contains("different code"), "Jet Set Willy: Go asks for its own room: " + trainer.Message);
    }

    private static IEnumerable<T> FindAll<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T found) yield return found;
            foreach (var deeper in FindAll<T>(child)) yield return deeper;
        }
    }

    /// <summary>The tab a game adds to the window, as its Program does.</summary>
    private static (string, Func<TrainerViewModel, FrameworkElement>)? ExtraTab(GameDefinition game) =>
        game == PhantomsGame.Definition ? ("Map", vm => new MapView(vm))
        : game == JetSetWillyGame.Definition ? ("Rooms", vm => new RoomsView(vm))
        : game == CentauriAllianceGame.Definition ? ("Map", vm => new AreaMapView(vm))
        : null;

    /// <summary>Real memory, saved from the games. The dumps contain copyrighted code, so they aren't in the repository.</summary>
    private static void Dumps()
    {
        string? folder = null;
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null && folder is null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, ".data"))) folder = Path.Combine(d.FullName, ".data");

        var none = Array.Empty<(string, PatchState)>();
        foreach (var (file, game, values, states) in new (string, GameDefinition, (string, long)[], (string, PatchState)[])[]
        {
            ("gb_title.bin", GhostbustersGame.Definition, Array.Empty<(string, long)>(), none),
            ("gb_map.bin", GhostbustersGame.Definition, new[] { ("money", 975_799L), ("start", 10_000), ("men", 3), ("backpack", 99), ("empty", 2), ("owned", 2) }, none),
            ("ph_play.bin", PhantomsGame.Definition, new[] { ("fuel", 90L), ("uranium", 36) }, none),
            ("rr_map.bin", RaidOverMoscowGame.Definition, new[] { ("score", 0L), ("aircraft", 9), ("time", 657) }, none),
            ("rt_title.bin", RaidOverMoscowGame.Definition, Array.Empty<(string, long)>(), none),
            ("kfm_title.bin", KungFuMasterGame.Definition, Array.Empty<(string, long)>(), none),
            ("kfm_play.bin", KungFuMasterGame.Definition, new[] { ("energy", 15L), ("lives", 2), ("floor", 1) }, none),
            ("mom_title.bin", MasterOfMagicGame.Definition, Array.Empty<(string, long)>(), none),
            ("mom_play.bin", MasterOfMagicGame.Definition, new[] { ("body", 30L), ("mind", 30), ("attack", 18), ("defense", 40), ("dexterity", 25), ("x", 123), ("y", 148) }, none),
            ("bt_title.bin", BardsTaleGame.Definition, Array.Empty<(string, long)>(), none),
            ("bt_play.bin", BardsTaleGame.Definition, new[] { ("hits1", 7L), ("sp1", 0), ("gold", 187), ("hits2", 9_998), ("hits6", 199), ("sp6", 269), ("xp6", 1_503_295), ("east", 15), ("north", 24) }, none),
            ("kane_title.bin", KaneGame.Definition, Array.Empty<(string, long)>(), none),
            ("kane_birds.bin", KaneGame.Definition, new[] { ("score", 10L), ("lives", 0), ("ammo", 10), ("birds", 0), ("round", 0) }, none),
            ("kane_ride.bin", KaneGame.Definition, new[] { ("score", 1063L), ("lives", 3), ("birds", 9), ("clock", 140) }, none),
            ("kane_town.bin", KaneGame.Definition, new[] { ("score", 3290L), ("lives", 3), ("ammo", 6) }, none),
            ("kane_train.bin", KaneGame.Definition, new[] { ("score", 3391L), ("lives", 2) }, none),
            ("kara_title.bin", KaratekaGame.Definition, Array.Empty<(string, long)>(), new[] { ("gate", PatchState.Unknown) }),
            ("kara_start.bin", KaratekaGame.Definition, new[] { ("energy", 14L), ("max", 14), ("foe", 14), ("foemax", 14) }, new[] { ("gate", PatchState.Unknown) }),
            ("kara_palace.bin", KaratekaGame.Definition, new[] { ("energy", 11L), ("max", 11), ("foe", 17), ("foemax", 17) }, none),
            ("kara_start_yyy.bin", KaratekaGame.Definition, new[] { ("energy", 14L) }, new[] { ("energy", PatchState.On), ("recover", PatchState.On), ("gate", PatchState.Unknown) }),
            ("mm_play.bin", MovieMonsterGame.Definition, new[] { ("score", 200L), ("endurance", 87), ("hunger", 0), ("scream", 100), ("weapon", 100), ("atomize", 100) }, none),
            ("mm_play2.bin", MovieMonsterGame.Definition, new[] { ("score", 50L), ("endurance", 203) }, none),
            ("mm_lunch.bin", MovieMonsterGame.Definition, new[] { ("score", 0L), ("endurance", 255), ("hunger", 255) }, none),
            ("mm_play_yy.bin", MovieMonsterGame.Definition, new[] { ("score", 100L) }, new[] { ("endurance", PatchState.Partial), ("actions", PatchState.On) }),
            ("tf_title.bin", TransformersGame.Definition, new[] { ("score", 0L) }, none),
            ("tf_play.bin", TransformersGame.Definition, new[] { ("score", 0L), ("shields", 37), ("firepower", 64), ("strength", 64), ("clock", 120) }, none),
            ("tf_over.bin", TransformersGame.Definition, new[] { ("clock", 0L) }, none),
            ("jsw_title.bin", JetSetWillyGame.Definition, Array.Empty<(string, long)>(), none),
            ("jsw_play0.bin", JetSetWillyGame.Definition, new[] { ("lives", 8L), ("items", 0), ("clock", 7_00_10) }, none),
            ("jsw_play1.bin", JetSetWillyGame.Definition, new[] { ("lives", 8L), ("items", 1), ("clock", 7_00_24) }, none),
            ("jsw_play_yyy.bin", JetSetWillyGame.Definition, new[] { ("lives", 8L), ("items", 0) }, new[] { ("lives", PatchState.On), ("guardians", PatchState.On), ("clock", PatchState.On) }),
            ("ca_hq.bin", CentauriAllianceGame.Definition, new[] { ("life1", 22L), ("psi7", 22), ("life8", 0), ("credits", 4000), ("north", 10), ("east", 6), ("facing", 0), ("port", 0) }, new[] { ("onehit", PatchState.Unknown) }),
            ("ca_luna.bin", CentauriAllianceGame.Definition, new[] { ("life2", 26L), ("psi3", 17), ("credits", 4000), ("north", 9), ("east", 6), ("facing", 2), ("port", 0) }, new[] { ("onehit", PatchState.Unknown) }),
            ("ca_combat.bin", CentauriAllianceGame.Definition, new[] { ("life4", 24L), ("psi6", 19), ("north", 6), ("east", 11), ("facing", 1) }, new[] { ("encounters", PatchState.Unknown) }),
            ("killeduntildead_play.bin", KilledUntilDeadGame.Definition, new[] { ("halfhour", 0L), ("cooperation", 0), ("killer1", 3), ("victim1", 0), ("weapon1", 4), ("room1", 4), ("killer2", 3), ("victim2", 0) }, none),
            ("gng_title.bin", GhostsNGoblinsGame.Definition, new[] { ("high", 5_000L) }, none),
            ("gng_play.bin", GhostsNGoblinsGame.Definition, new[] { ("score", 0L), ("high", 5_000), ("lives", 5), ("clock", 258), ("weapon", 1), ("stage", 0) }, none),
            ("gng_play_yyy.bin", GhostsNGoblinsGame.Definition, new[] { ("lives", 5L), ("weapon", 1) }, new[] { ("lives", PatchState.On), ("invincible", PatchState.On), ("clock", PatchState.On), ("weapon", PatchState.On) }),
            ("kc_title.bin", KarateChampGame.Definition, Array.Empty<(string, long)>(), none),
            ("kc_play.bin", KarateChampGame.Definition, new[] { ("score", 1400L), ("foescore", 0), ("clock", 26), ("points", 3), ("foepoints", 0), ("wins", 0), ("dan", 9) }, none),
            ("kc_play_yyy.bin", KarateChampGame.Definition, new[] { ("clock", 30L) }, new[] { ("clock", PatchState.On) }),
            ("pit_title.bin", PitstopIIGame.Definition, Array.Empty<(string, long)>(), none),
            ("pit_play.bin", PitstopIIGame.Definition, new[] { ("fuel", 72L), ("foefuel", 72), ("tyrefl", 0), ("tyrerl", 0), ("tyrefr", 0), ("tyrerr", 0), ("lap", 0), ("foelap", 0), ("laps", 3) }, none),
            ("pit_play_yyy.bin", PitstopIIGame.Definition, new[] { ("fuel", 72L) }, new[] { ("fuel", PatchState.On), ("tyres", PatchState.On), ("tank", PatchState.On), ("collisions", PatchState.On) }),
            ("ln_play.bin", LastNinjaGame.Definition, new[] { ("lives", 3L), ("energy", 32), ("foedamage", 0), ("room", 1), ("smoke", 0), ("stars", 0) }, none),
            ("ln_level2.bin", LastNinjaGame.Definition, new[] { ("lives", 3L), ("energy", 31), ("room", 1) }, none),
            ("g42_title.bin", NineteenFortyTwoGame.Definition, Array.Empty<(string, long)>(), none),
            ("g42_play.bin", NineteenFortyTwoGame.Definition, new[] { ("score", 0L), ("lives", 3), ("rolls", 3), ("stage", 24), ("triple", 0) }, none),
            ("g42_play_yyy.bin", NineteenFortyTwoGame.Definition, new[] { ("score", 0L), ("lives", 9), ("rolls", 3), ("stage", 20), ("triple", 0) }, none),
            ("g43_title.bin", NineteenFortyThreeGame.Definition, new[] { ("score", 0L), ("top", 1_943), ("pace", 140) }, none),
            ("g43_play.bin", NineteenFortyThreeGame.Definition, new[] { ("score", 0L), ("top", 1_943), ("lives", 3), ("loops", 3), ("stage", 1), ("pace", 140) }, none),
            ("g43_bomber.bin", NineteenFortyThreeGame.Definition, new[] { ("score", 0L), ("lives", 3), ("loops", 3), ("stage", 2), ("pace", 140) }, none),
            ("g43_over.bin", NineteenFortyThreeGame.Definition, new[] { ("score", 300L), ("top", 1_943), ("lives", 0), ("stage", 1) }, none),
            ("cmd_title.bin", CommandoGame.Definition, new[] { ("high", 9_000L) }, none),
            ("cmd_play.bin", CommandoGame.Definition, new[] { ("score", 0L), ("high", 9_000), ("men", 5), ("grenades", 5), ("rows", 175), ("gate", 20), ("area", 0) }, none),
            ("cmd_area2.bin", CommandoGame.Definition, new[] { ("men", 5L), ("grenades", 5), ("rows", 166), ("gate", 20), ("area", 1) }, none),
            ("cmd_area3.bin", CommandoGame.Definition, new[] { ("men", 5L), ("grenades", 5), ("rows", 166), ("gate", 20), ("area", 3) }, none),
            ("pf_title.bin", PitfallAdvGame.Definition, new[] { ("walk1", 20L), ("walk2", 30), ("walk3", 42), ("walk4", 20), ("pause", 8000), ("line", 940) }, none),
            ("pf_play.bin", PitfallAdvGame.Definition, new[] { ("walk1", 20L), ("walk2", 30), ("walk3", 42), ("walk4", 20), ("pause", 8000), ("line", 2750) }, none),
            ("pf2_title.bin", PitfallIIGame.Definition, Array.Empty<(string, long)>(), none),
            ("pf2_play.bin", PitfallIIGame.Definition, new[] { ("score", 4_000L), ("crossscreen", 1), ("crosslevel", 1), ("screen", 1), ("level", 1) }, none),
            ("pf2_play_yyy.bin", PitfallIIGame.Definition, new[] { ("score", 4_000L), ("level", 1) }, new[] { ("harmless", PatchState.On) }),
            ("river_title.bin", RiverRaidGame.Definition, new[] { ("jets", 4L), ("score", 0), ("bridge", 1), ("section", 1) }, none),
            ("river_play.bin", RiverRaidGame.Definition, new[] { ("jets", 3L), ("fuel", 250), ("score", 0), ("bridge", 1), ("section", 1), ("otherjets", 4), ("otherscore", 0) }, none),
            ("river_play_yyy.bin", RiverRaidGame.Definition, new[] { ("jets", 4L), ("fuel", 255), ("bridge", 1) }, new[] { ("planes", PatchState.On), ("fuel", PatchState.On), ("enemies", PatchState.On), ("bridges", PatchState.On), ("everything", PatchState.On) }),
            ("spy_title.bin", SpyHunterGame.Definition, new[] { ("score", 25L), ("high", 25), ("timer", 994), ("cars", 1) }, none),
            ("spy_play.bin", SpyHunterGame.Definition, new[] { ("score", 150L), ("high", 900), ("timer", 931), ("cars", 1), ("missiles", 0), ("smoke", 0), ("oil", 0) }, none),
            ("spy_boat.bin", SpyHunterGame.Definition, new[] { ("score", 11_900L), ("high", 11_900), ("timer", 288), ("cars", 1) }, none),
        })
        {
            string path = folder is null ? file : Path.Combine(folder, file);
            if (!File.Exists(path)) { Console.WriteLine($"  skipped {file}: not found"); continue; }
            var ram = File.ReadAllBytes(path);
            Check.That(game.Matches(ram), file + " is recognised");
            Check.Equal(1, GameChecks.All.Count(g => g.Matches(ram)), file + " is recognised by one trainer only");
            // A patch whose code belongs to another part of the game is unknown here; a cracked copy's own cheats show as on.
            foreach (var patch in game.Patches)
            {
                var expected = states.Where(x => x.Item1 == patch.Key).Select(x => x.Item2).DefaultIfEmpty(PatchState.Off).First();
                Check.Equal(expected, patch.GetState(ram), $"{file}: state of '{patch.Name}'");
            }
            foreach (var (key, value) in values) Check.Equal(value, game.Field(key).Read(ram), $"{file}: {key}");
            if (game == RaidOverMoscowGame.Definition)
                Check.That(ram.AsSpan(RaidOverMoscowGame.ShortcutAddress, 5).SequenceEqual(RaidOverMoscowGame.ShortcutCode) && ram[RaidOverMoscowGame.MarkerAddress] == 0, file + ": stage shortcuts");
            if (game == JetSetWillyGame.Definition) JetSetWillyDump(file, ram);
            if (game == CentauriAllianceGame.Definition) CentauriAllianceDump(file, ram);
            if (game == NineteenFortyThreeGame.Definition)
                Check.Equal(file is "g43_play.bin" or "g43_bomber.bin", NineteenFortyThreeGame.InFlight(ram), file + ": whether a game is being flown");
            if (game == CommandoGame.Definition) Check.Equal(file != "cmd_title.bin", CommandoGame.InPlay(ram), file + ": whether a game is under way");
            if (game == RiverRaidGame.Definition) Check.Equal(file != "river_title.bin", RiverRaidGame.InPlay(ram), file + ": whether a game is under way");
            if (game == MasterOfMagicGame.Definition && file == "mom_play.bin")
                // $1B86: LDA $3F70 / CMP #x / BNE / LDA $3FB0 / CMP #y / BNE / LDA #$7B / STA $03C7, after the Amulet is put down.
                Check.That(Convert.ToHexString(ram, 0x1B86, 19) == $"AD703FC9{MasterOfMagicGame.PedestalX:X2}D00CADB03FC9{MasterOfMagicGame.PedestalY:X2}D005A9{MasterOfMagicGame.QuestDone:X2}8DC703",
                    file + ": the pedestal and the ending are where the game looks for them");
            if (game == BardsTaleGame.Definition && file == "bt_play.bin")
                Check.That(Enumerable.Range(0, BardsTaleGame.PartySize).All(m => ram[BardsTaleGame.Record(m)] == 0
                    || GameChecks.BardsTaleAttributes(ram, BardsTaleGame.Record(m) + BardsTaleGame.Attributes).Take(5).All(a => a is >= 3 and <= BardsTaleGame.AttributeMaximum)),
                    file + ": every member's attributes unpack to 3-18");
            if (game != PhantomsGame.Definition) continue;

            Check.That(ram.AsSpan(Teleporter.RoutineAddress, 46).IndexOfAnyExcept((byte)0) < 0 && ram.AsSpan(Teleporter.HookAddress, 3).SequenceEqual(Teleporter.OriginalHook), file + ": room for the teleporter");
            var characters = AsteroidMap.ReadCharacters(ram);
            foreach (var item in AsteroidMap.ReadItems(ram).Where(i => i.Kind == AsteroidItemKind.Uranium))
                Check.That(characters[item.Y * AsteroidMap.Width + item.X] is >= 0x60 and <= 0x65, $"{file}: uranium piece {item.Index + 1} is where the map shows it");
            Check.Equal((byte)0x97, ram[0x4D27 + characters[AsteroidMap.Exit.Y * AsteroidMap.Width + AsteroidMap.Exit.X]], file + ": the exit pad is where the map shows it");
        }

        // Remember's cheat menu has River Raid's code in memory already. The trainer must wait for the game itself.
        string menu = folder is null ? "river_menu.bin" : Path.Combine(folder, "river_menu.bin");
        if (File.Exists(menu)) Check.That(!RiverRaidGame.Definition.Matches(File.ReadAllBytes(menu)), "river_menu.bin: the trainer waits for the game, not Remember's menu");
    }
}
