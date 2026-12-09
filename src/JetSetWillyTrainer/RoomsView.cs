using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using C64Trainers.Wpf;
using JetSetWillyTrainer.Game;

namespace JetSetWillyTrainer;

/// <summary>Every room, the items left in each, and a button to go there.</summary>
public sealed class RoomsView : DockPanel
{
    private static readonly Brush Here = Frozen(0x34, 0x37, 0x6A), Done = Frozen(0x8C, 0x8F, 0xB0);

    private readonly TrainerViewModel _trainer;
    private readonly TextBlock _summary = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
    private readonly Grid _table = new();
    private readonly List<Row> _rows = new();
    private string[]? _names;
    private int _shown = -1;

    /// <summary>Creates the tab for a trainer.</summary>
    public RoomsView(TrainerViewModel trainer)
    {
        _trainer = trainer;
        Margin = new Thickness(8);
        _summary.SetResourceReference(TextBlock.ForegroundProperty, "Ink");
        AutomationProperties.SetAutomationId(_summary, "rooms-summary");
        SetDock(_summary, Dock.Top);
        Children.Add(_summary);

        _table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        _table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var scroll = new ScrollViewer { Content = _table, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        AutomationProperties.SetAutomationId(scroll, "rooms");
        AutomationProperties.SetName(scroll, "Rooms of the mansion");
        Children.Add(scroll);

        trainer.Polled += Update;
        // Show Willy's room whenever the tab is opened. It has to be laid out first, so wait until it is.
        IsVisibleChanged += (_, _) =>
        {
            if (IsVisible && _shown >= 0) Dispatcher.BeginInvoke(() => _rows[_shown].Reveal(), DispatcherPriority.Loaded);
        };
        trainer.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(TrainerViewModel.IsBusy) or nameof(TrainerViewModel.IsAttached)) RefreshButtons();
        };
        Update(null);
    }

    private void Update(byte[]? ram)
    {
        if (ram is null)
        {
            _summary.Text = "Start the game and every room will be listed here.";
            foreach (var row in _rows) row.Clear();
            _shown = -1;
            RefreshButtons();
            return;
        }
        // The names are fixed for the whole game, so the table is built once.
        _names ??= Enumerable.Range(0, Mansion.RoomCount).Select(room => Mansion.RoomName(ram, room)).ToArray();
        if (_rows.Count == 0) Build();

        int here = ram[JetSetWillyGame.RoomAddress];
        if (!JetSetWillyGame.InPlay(ram))
        {
            // The title screen: the game's variables hold whatever the last game, or the loader, left there.
            _summary.Text = "Start a game to see where Willy is and what is left to collect.";
            foreach (var row in _rows) row.Clear();
            _shown = -1;
            RefreshButtons();
            return;
        }

        var items = Mansion.ReadItems(ram);
        foreach (var row in _rows)
        {
            int total = items.Count(i => i.Room == row.Room), left = items.Count(i => i.Room == row.Room && !i.Collected);
            row.Show(here == row.Room, left, total);
        }
        // Follow Willy from room to room, but leave the list alone while he stays put, in case it is being scrolled.
        if (here != _shown) _rows[here].Reveal();
        _shown = here;
        int collected = items.Count(i => i.Collected);
        string maria = ram[JetSetWillyGame.MariaGoneAddress] != 0 ? "Maria has gone to bed." : $"Maria is in the Master Bedroom until the {JetSetWillyGame.ItemsForMaria}th item is picked up.";
        _summary.Text = $"Willy is in {_names[here]}. {collected} of {items.Count} items collected. {maria}";
        RefreshButtons();
    }

    private void Build()
    {
        // foreach, not for: each button's lambda needs a room of its own, and a for loop shares one variable.
        foreach (int room in Enumerable.Range(0, Mansion.RoomCount))
        {
            _table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var row = new Row(room, _names![room], () => Go(room));
            row.AddTo(_table, room);
            _rows.Add(row);
        }
    }

    private void Go(int room)
    {
        if (_trainer.IsBusy) return;
        _trainer.Say($"Going to {_names![room]}…");
        _trainer.Run((session, ct) => RoomTeleporter.GoTo(session, room, ct));
    }

    private static Brush Frozen(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }

    private void RefreshButtons()
    {
        bool enabled = _trainer.IsAttached && !_trainer.IsBusy;
        foreach (var row in _rows) row.Button.IsEnabled = enabled;
    }

    /// <summary>The controls of one room.</summary>
    private sealed class Row
    {
        private readonly Border _back = new() { Padding = new Thickness(6, 3, 6, 3) };
        private readonly TextBlock _number, _name, _left = new() { Margin = new Thickness(16, 0, 16, 0), VerticalAlignment = VerticalAlignment.Center };

        public Row(int room, string name, Action go)
        {
            Room = room;
            _number = new TextBlock { Text = room.ToString(), Width = 28, VerticalAlignment = VerticalAlignment.Center };
            _name = new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            foreach (var text in new[] { _number, _name, _left }) text.SetResourceReference(TextBlock.ForegroundProperty, "Ink");
            Button = new Button { Content = "Go", Padding = new Thickness(14, 3, 14, 3), Margin = new Thickness(0, 2, 0, 2), ToolTip = $"Take Willy to {name}." };
            Button.Click += (_, _) => go();
            AutomationProperties.SetAutomationId(Button, $"room-{room}-go");
            AutomationProperties.SetName(Button, $"Go to {name}");
        }

        public int Room { get; }

        public Button Button { get; }

        public void AddTo(Grid grid, int index)
        {
            Grid.SetRow(_back, index);
            Grid.SetColumnSpan(_back, 4);
            grid.Children.Add(_back);
            foreach (var (element, column) in new (FrameworkElement, int)[] { (_number, 0), (_name, 1), (_left, 2), (Button, 3) })
            {
                Grid.SetRow(element, index);
                Grid.SetColumn(element, column);
                element.Margin = column == 0 ? new Thickness(6, 0, 0, 0) : element.Margin;
                grid.Children.Add(element);
            }
        }

        public void Show(bool here, int left, int total)
        {
            _back.Background = here ? Here : Brushes.Transparent;
            _name.FontWeight = here ? FontWeights.Bold : FontWeights.Normal;
            _left.Text = total == 0 ? "no items" : left == 0 ? $"all {total} collected" : $"{left} of {total} left";
            if (left == 0) _left.Foreground = Done;
            else _left.SetResourceReference(TextBlock.ForegroundProperty, "Ink");
        }

        public void Reveal() => _back.BringIntoView();

        public void Clear()
        {
            _back.Background = Brushes.Transparent;
            _name.FontWeight = FontWeights.Normal;
            _left.Text = "";
        }
    }
}
