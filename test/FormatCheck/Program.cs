using System.IO;
using System.Windows;
using System.Windows.Controls;
using BardsTaleTrainer.Game;
using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;
using C64Trainers.Wpf;
using GhostbustersTrainer.Game;
using KungFuMasterTrainer.Game;
using MasterOfMagicTrainer.Game;
using PhantomsOfTheAsteroidTrainer;
using PhantomsOfTheAsteroidTrainer.Game;
using RaidOverMoscowTrainer.Game;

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
            var window = game == PhantomsGame.Definition ? new TrainerWindow(game, ("Map", vm => new MapView(vm))) : new TrainerWindow(game);
            var trainer = window.ViewModel;
            var tabs = (TabControl)window.FindName("Tabs");
            Check.Equal(game == PhantomsGame.Definition ? 4 : 3, tabs.Items.Count, game.Name + ": tabs");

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

    /// <summary>Real memory, saved from the games. The dumps contain copyrighted code, so they aren't in the repository.</summary>
    private static void Dumps()
    {
        string? folder = null;
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null && folder is null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, ".data"))) folder = Path.Combine(d.FullName, ".data");

        foreach (var (file, game, values) in new (string, GameDefinition, (string, long)[])[]
        {
            ("gb_title.bin", GhostbustersGame.Definition, Array.Empty<(string, long)>()),
            ("gb_map.bin", GhostbustersGame.Definition, new[] { ("money", 975_799L), ("start", 10_000), ("men", 3), ("backpack", 99), ("empty", 2), ("owned", 2) }),
            ("ph_play.bin", PhantomsGame.Definition, new[] { ("fuel", 90L), ("uranium", 36) }),
            ("rr_map.bin", RaidOverMoscowGame.Definition, new[] { ("score", 0L), ("aircraft", 9), ("time", 657) }),
            ("rt_title.bin", RaidOverMoscowGame.Definition, Array.Empty<(string, long)>()),
            ("kfm_title.bin", KungFuMasterGame.Definition, Array.Empty<(string, long)>()),
            ("kfm_play.bin", KungFuMasterGame.Definition, new[] { ("energy", 15L), ("lives", 2), ("floor", 1) }),
            ("mom_title.bin", MasterOfMagicGame.Definition, Array.Empty<(string, long)>()),
            ("mom_play.bin", MasterOfMagicGame.Definition, new[] { ("body", 30L), ("mind", 30), ("attack", 18), ("defense", 40), ("dexterity", 25), ("capacity", 1), ("x", 123), ("y", 148) }),
            ("bt_title.bin", BardsTaleGame.Definition, Array.Empty<(string, long)>()),
            ("bt_play.bin", BardsTaleGame.Definition, new[] { ("s1_hp", 7L), ("s1_sp", 0), ("s1_gold", 187), ("s2_hp", 14), ("s6_xp", 1_503_295), ("east", 15), ("north", 24) }),
        })
        {
            string path = folder is null ? file : Path.Combine(folder, file);
            if (!File.Exists(path)) { Console.WriteLine($"  skipped {file}: not found"); continue; }
            var ram = File.ReadAllBytes(path);
            Check.That(game.Matches(ram), file + " is recognised");
            Check.Equal(1, GameChecks.All.Count(g => g.Matches(ram)), file + " is recognised by one trainer only");
            foreach (var patch in game.Patches) Check.Equal(PatchState.Off, patch.GetState(ram), $"{file}: original code for '{patch.Name}'");
            foreach (var (key, value) in values) Check.Equal(value, game.Field(key).Read(ram), $"{file}: {key}");
            if (game == RaidOverMoscowGame.Definition)
                Check.That(ram.AsSpan(RaidOverMoscowGame.ShortcutAddress, 5).SequenceEqual(RaidOverMoscowGame.ShortcutCode) && ram[RaidOverMoscowGame.MarkerAddress] == 0, file + ": stage shortcuts");
            if (game != PhantomsGame.Definition) continue;

            Check.That(ram.AsSpan(Teleporter.RoutineAddress, 46).IndexOfAnyExcept((byte)0) < 0 && ram.AsSpan(Teleporter.HookAddress, 3).SequenceEqual(Teleporter.OriginalHook), file + ": room for the teleporter");
            var characters = AsteroidMap.ReadCharacters(ram);
            foreach (var item in AsteroidMap.ReadItems(ram).Where(i => i.Kind == AsteroidItemKind.Uranium))
                Check.That(characters[item.Y * AsteroidMap.Width + item.X] is >= 0x60 and <= 0x65, $"{file}: uranium piece {item.Index + 1} is where the map shows it");
            Check.Equal((byte)0x97, ram[0x4D27 + characters[AsteroidMap.Exit.Y * AsteroidMap.Width + AsteroidMap.Exit.X]], file + ": the exit pad is where the map shows it");
        }
    }
}
