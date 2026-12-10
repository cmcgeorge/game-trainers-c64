using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using C64Trainers.Core.Games;

namespace C64Trainers.Wpf;

/// <summary>The window every trainer uses. A game may add one tab of its own.</summary>
public partial class TrainerWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(100) };
    private DateTime _nextSearch;

    /// <summary>Creates the window for a game.</summary>
    /// <param name="game">What to train.</param>
    /// <param name="extraTab">Optional extra tab: its header, and a function that builds its content.</param>
    public TrainerWindow(GameDefinition game, (string Header, Func<TrainerViewModel, FrameworkElement> Build)? extraTab = null)
    {
        InitializeComponent();
        ViewModel = new TrainerViewModel(game);
        DataContext = ViewModel;
        Title = $"{game.Name} trainer";
        PortText.Text = game.JoystickPort is { } port ? $"Joystick port {port}" : "Keyboard";
        if (extraTab is { } tab)
            Tabs.Items.Insert(Tabs.Items.IndexOf(HelpTab), new TabItem { Header = tab.Header, Content = tab.Build(ViewModel) });

        _timer.Tick += async (_, _) =>
        {
            // Looking for the game means searching VICE's memory, so do that less often than polling it.
            if (!ViewModel.IsAttached)
            {
                if (DateTime.UtcNow < _nextSearch) return;
                _nextSearch = DateTime.UtcNow.AddSeconds(1.5);
            }
            await ViewModel.PollAsync();
        };
        Loaded += (_, _) => _timer.Start();
        bool closeWhenIdle = false;
        Closing += async (_, e) =>
        {
            if (!ViewModel.IsBusy) return;
            // Let the action finish tidying up, or the game could be left with temporary changes.
            e.Cancel = true;
            // A second click while waiting must not start a second wait, whose Close would find the window closing.
            if (closeWhenIdle) return;
            closeWhenIdle = true;
            ViewModel.Cancel();
            while (ViewModel.IsBusy) await Task.Delay(20);
            Close();
        };
        Closed += (_, _) =>
        {
            _timer.Stop();
            ViewModel.Dispose();
        };
    }

    /// <summary>The trainer behind the window.</summary>
    public TrainerViewModel ViewModel { get; }

    /// <summary>Runs a trainer as a program.</summary>
    public static void RunApplication(Func<TrainerWindow> create)
    {
        var app = new Application();
        app.DispatcherUnhandledException += (_, e) =>
        {
            MessageBox.Show(e.Exception.Message, "Trainer error", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        };
        app.Run(create());
    }
}
