using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using C64Trainers.Wpf;
using PhantomsOfTheAsteroidTrainer.Game;

namespace PhantomsOfTheAsteroidTrainer;

/// <summary>The asteroid as it is in the running game, with the player and everything left to collect. Click to teleport.</summary>
public sealed class MapView : DockPanel
{
    private readonly TrainerViewModel _trainer;
    private readonly MapCanvas _canvas = new() { Cursor = Cursors.Cross };
    private readonly ScrollViewer _scroll;
    private readonly CheckBox _follow = new() { Content = "Follow the player", IsChecked = true, VerticalAlignment = VerticalAlignment.Center };

    /// <summary>Creates the map for a trainer.</summary>
    public MapView(TrainerViewModel trainer)
    {
        _trainer = trainer;
        Margin = new Thickness(8);
        AutomationProperties.SetAutomationId(_follow, "map-follow");

        var legend = new WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
        legend.Children.Add(_follow);
        foreach (var (kind, brush) in MapCanvas.ItemBrushes) legend.Children.Add(Key(kind.ToString(), brush));
        legend.Children.Add(Key("Exit", MapCanvas.ExitBrush));
        legend.Children.Add(Key("You", MapCanvas.PlayerBrush));
        SetDock(legend, Dock.Top);
        Children.Add(legend);

        _scroll = new ScrollViewer
        {
            Content = _canvas,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        AutomationProperties.SetAutomationId(_scroll, "map");
        AutomationProperties.SetName(_scroll, "Map of the asteroid");
        Children.Add(_scroll);

        _canvas.MouseLeftButtonUp += (_, e) => Teleport(e.GetPosition(_canvas));
        trainer.Polled += Update;
        _follow.Checked += (_, _) => CentreOnPlayer();
        // The map is laid out only when its tab is first opened. Until then the viewport has no size to centre in.
        _scroll.ScrollChanged += (_, e) =>
        {
            if (e.ViewportWidthChange != 0 || e.ViewportHeightChange != 0) CentreOnPlayer();
        };
    }

    private static UIElement Key(string text, Brush brush)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(18, 0, 0, 0) };
        panel.Children.Add(new Border { Width = 11, Height = 11, Background = brush, Margin = new Thickness(0, 1, 6, 0) });
        panel.Children.Add(new TextBlock { Text = text });
        return panel;
    }

    private void Update(byte[]? ram)
    {
        if (_canvas.Update(ram)) CentreOnPlayer();
    }

    private void CentreOnPlayer()
    {
        if (_follow.IsChecked != true || _canvas.Player is not { } player) return;
        _scroll.ScrollToHorizontalOffset(player.X * MapCanvas.Zoom - _scroll.ViewportWidth / 2);
        _scroll.ScrollToVerticalOffset(player.Y * MapCanvas.Zoom - _scroll.ViewportHeight / 2);
    }

    private void Teleport(Point at)
    {
        if (_canvas.Characters is not { } characters || _trainer.IsBusy) return;
        var target = new MapPoint((int)(at.X / MapCanvas.Zoom), (int)(at.Y / MapCanvas.Zoom));
        if (!AsteroidMap.HasRoom(characters, target))
        {
            _trainer.Say("There isn't room for you there. Click an open part of the cave.");
            return;
        }
        _trainer.Say("Teleporting…");
        _trainer.Run(async (session, ct) => await Teleporter.GoTo(session, target, ct) ?? "Teleported.");
    }
}

/// <summary>Draws the map.</summary>
public sealed class MapCanvas : FrameworkElement
{
    /// <summary>Pixels per character.</summary>
    public const double Zoom = 1.5;

    /// <summary>Colour of each kind of object, in the order of <see cref="AsteroidItemKind"/>.</summary>
    public static readonly IReadOnlyList<(AsteroidItemKind Kind, Brush Brush)> ItemBrushes = new (AsteroidItemKind, Brush)[]
    {
        (AsteroidItemKind.Uranium, Brushes.Gold), (AsteroidItemKind.Fuel, Brushes.OrangeRed),
        (AsteroidItemKind.Energy, Brushes.LimeGreen), (AsteroidItemKind.Oxygen, Brushes.DeepSkyBlue),
    };

    /// <summary>Colour of the exit and the player.</summary>
    public static readonly Brush ExitBrush = Brushes.White, PlayerBrush = Brushes.Magenta;

    private static readonly Pen Outline = new(Brushes.Black, 1), PlayerRing = new(PlayerBrush, 2.5);

    private IReadOnlyList<AsteroidItem> _items = Array.Empty<AsteroidItem>();
    private BitmapSource? _image;
    private int _left = -1;

    /// <summary>Character codes of the whole map, or null when there is no game.</summary>
    public byte[]? Characters { get; private set; }

    /// <summary>Where the player is, or null when there is no game.</summary>
    public MapPoint? Player { get; private set; }

    /// <summary>Takes new memory. Returns true if the player has moved.</summary>
    public bool Update(byte[]? ram)
    {
        if (ram is null)
        {
            if (_image is null) return false;
            (_image, Characters, Player, _items, _left) = (null, null, null, Array.Empty<AsteroidItem>(), -1);
            InvalidateVisual();
            return false;
        }
        var items = AsteroidMap.ReadItems(ram);
        int left = items.Count(i => i.Remaining > 0);
        if (_image is null || left > _left)
        {
            // First sight of the game, or a new one has begun and put everything back.
            Characters = AsteroidMap.ReadCharacters(ram);
            _image = Render(Characters);
        }
        var player = AsteroidMap.ReadPlayer(ram);
        bool moved = player != Player;
        if (!moved && left == _left) return false;
        (Player, _items, _left) = (player, items, left);
        InvalidateVisual();
        return moved;
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize) => new(AsteroidMap.Width * Zoom, AsteroidMap.Height * Zoom);

    /// <inheritdoc/>
    protected override void OnRender(DrawingContext dc)
    {
        var area = new Rect(0, 0, AsteroidMap.Width * Zoom, AsteroidMap.Height * Zoom);
        dc.DrawRectangle(Brushes.Black, null, area);
        if (_image is null) return;
        dc.DrawImage(_image, area);
        foreach (var item in _items)
            if (item.Remaining > 0) Mark(dc, new MapPoint(item.X, item.Y), ItemBrushes[(int)item.Kind].Brush, 4);
        Mark(dc, AsteroidMap.Exit, ExitBrush, 6);
        if (Player is { } player)
        {
            var centre = new Point(player.X * Zoom, player.Y * Zoom);
            dc.DrawEllipse(null, PlayerRing, centre, 11, 11);
            dc.DrawEllipse(PlayerBrush, null, centre, 3.5, 3.5);
        }
    }

    private static void Mark(DrawingContext dc, MapPoint at, Brush brush, double radius) =>
        dc.DrawRectangle(brush, Outline, new Rect(at.X * Zoom - radius, at.Y * Zoom - radius, radius * 2, radius * 2));

    private static BitmapSource Render(byte[] characters)
    {
        var pixels = new byte[characters.Length];
        for (int i = 0; i < characters.Length; i++) pixels[i] = (byte)(characters[i] == 0 ? 0 : 1);
        var palette = new BitmapPalette(new[] { Color.FromRgb(0x12, 0x13, 0x22), Color.FromRgb(0x77, 0x7A, 0x94) });
        var image = BitmapSource.Create(AsteroidMap.Width, AsteroidMap.Height, 96, 96, PixelFormats.Indexed8, palette, pixels, AsteroidMap.Width);
        image.Freeze();
        return image;
    }
}
