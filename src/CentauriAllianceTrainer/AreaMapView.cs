using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using C64Trainers.Wpf;
using CentauriAllianceTrainer.Game;

namespace CentauriAllianceTrainer;

/// <summary>The map the party is on, as it is in the running game. Click a square to go there.</summary>
public sealed class AreaMapView : DockPanel
{
    private readonly TrainerViewModel _trainer;
    private readonly AreaMapCanvas _canvas = new() { Cursor = Cursors.Cross, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly TextBlock _title = new() { FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 4) };
    private readonly TextBlock _square = new() { Margin = new Thickness(0, 8, 0, 0), TextWrapping = TextWrapping.Wrap };

    /// <summary>Creates the map for a trainer.</summary>
    public AreaMapView(TrainerViewModel trainer)
    {
        _trainer = trainer;
        Margin = new Thickness(8);
        AutomationProperties.SetAutomationId(_title, "map-title");
        AutomationProperties.SetAutomationId(_square, "map-square");
        AutomationProperties.SetAutomationId(_canvas, "map");
        AutomationProperties.SetName(_canvas, "Map of the party's surroundings");

        SetDock(_title, Dock.Top);
        Children.Add(_title);
        var legend = new WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
        foreach (var (text, brush) in AreaMapCanvas.Legend) legend.Children.Add(Key(text, brush));
        SetDock(legend, Dock.Top);
        Children.Add(legend);
        SetDock(_square, Dock.Bottom);
        Children.Add(_square);
        Children.Add(new ScrollViewer
        {
            Content = _canvas,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        });

        _canvas.MouseMove += (_, e) => Describe(_canvas.SquareAt(e.GetPosition(_canvas)));
        _canvas.MouseLeave += (_, _) => Describe(null);
        _canvas.MouseLeftButtonUp += (_, e) => Teleport(_canvas.SquareAt(e.GetPosition(_canvas)));
        trainer.Polled += Update;
        Update(null);
    }

    private static UIElement Key(string text, Brush brush)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 16, 0) };
        panel.Children.Add(new Border { Width = 11, Height = 11, Background = brush, Margin = new Thickness(0, 1, 6, 0) });
        panel.Children.Add(new TextBlock { Text = text });
        return panel;
    }

    private void Update(byte[]? ram)
    {
        _canvas.Update(ram);
        if (ram is null)
        {
            _title.Text = "Waiting for the game.";
            return;
        }
        var map = World.Identify(ram);
        _title.Text = map is null
            ? "No map is loaded yet. It appears when the party leaves Alliance HQ."
            : $"{map.Name} ({map.Disk} disk). The party stands {ram[World.NorthAddress]} north and {ram[World.EastAddress]} east, facing {World.FacingName(ram[World.FacingAddress]).ToLowerInvariant()}.";
    }

    private void Describe((int North, int East)? at)
    {
        if (at is not { } square || _canvas.Ram is not { } ram || World.Identify(ram) is null)
        {
            _square.Text = "Point at a square to see what is there. Click it to move the party there.";
            return;
        }
        var parts = new List<string> { $"{square.North} north, {square.East} east" };
        var contents = World.Contents(ram, square.North, square.East);
        if (World.EventAt(ram, square.North, square.East) is { } id) parts.Add(World.DescribeEvent(id));
        if (contents.HasFlag(Square.Teleport)) parts.Add("teleports the party");
        if (contents.HasFlag(Square.Hazard)) parts.Add("hazard: hurts the party");
        if (contents.HasFlag(Square.Encounter)) parts.Add("a fight may start here");
        if (!contents.HasFlag(Square.Seen)) parts.Add("not seen yet");
        _square.Text = string.Join("; ", parts) + ".";
    }

    private void Teleport((int North, int East)? at)
    {
        if (at is not { } square || _trainer.IsBusy) return;
        if (!_trainer.IsAttached)
        {
            _trainer.Say(CentauriAllianceGame.Gone);
            return;
        }
        _trainer.Say("Moving the party…");
        _trainer.Run(async (session, ct) => await PartyMover.GoTo(session, square.North, square.East, ct)
            ?? $"The party is at {square.North} north, {square.East} east.");
    }
}

/// <summary>Draws the 16 x 16 map: walls, doors, special squares and the party.</summary>
public sealed class AreaMapCanvas : FrameworkElement
{
    /// <summary>Pixels per square.</summary>
    public const double Cell = 30;

    /// <summary>Room for the coordinates along the left and bottom.</summary>
    private const double Gutter = 24;

    private static readonly Brush Unseen = Frozen(Color.FromRgb(0x1C, 0x1E, 0x30)), SeenFloor = Frozen(Color.FromRgb(0x33, 0x37, 0x58));
    private static readonly Brush EventBrush = Brushes.Gold, TeleportBrush = Brushes.DeepSkyBlue, HazardBrush = Frozen(Color.FromArgb(0x90, 0xE0, 0x30, 0x30));
    private static readonly Brush EncounterBrush = Brushes.OrangeRed, PartyBrush = Brushes.Magenta, LabelBrush = Brushes.Gray;
    private static readonly Pen TeleportPen = FrozenPen(Brushes.DeepSkyBlue, 2.5), WallPen = FrozenPen(Brushes.White, 2.5), DoorPen = FrozenPen(Brushes.LimeGreen, 2.5), GridPen = FrozenPen(Frozen(Color.FromRgb(0x26, 0x29, 0x40)), 1);

    /// <summary>The colours used, with what they mean.</summary>
    public static readonly IReadOnlyList<(string Text, Brush Brush)> Legend = new (string, Brush)[]
    {
        ("Wall", Brushes.White), ("Door (K)", Brushes.LimeGreen), ("Event", EventBrush), ("Teleport", TeleportBrush),
        ("Hazard", Brushes.Firebrick), ("Possible fight", EncounterBrush), ("Party", PartyBrush),
    };

    /// <summary>The memory last drawn, or null when there is no game.</summary>
    public byte[]? Ram { get; private set; }

    /// <summary>Takes new memory and redraws if the map or the party has changed.</summary>
    public void Update(byte[]? ram)
    {
        if (ram is not null && Ram is not null
            && ram.AsSpan(World.NorthWalls, World.Size * World.Size * 4).SequenceEqual(Ram.AsSpan(World.NorthWalls, World.Size * World.Size * 4))
            && ram.AsSpan(World.EventSquares, 0x60).SequenceEqual(Ram.AsSpan(World.EventSquares, 0x60))
            && ram.AsSpan(World.NorthAddress, 5).SequenceEqual(Ram.AsSpan(World.NorthAddress, 5)))
        {
            Ram = ram;
            return;
        }
        Ram = ram;
        InvalidateVisual();
    }

    /// <summary>The square under a point, or null outside the map.</summary>
    public (int North, int East)? SquareAt(Point p)
    {
        int east = (int)Math.Floor((p.X - Gutter) / Cell), row = (int)Math.Floor(p.Y / Cell);
        if (east is < 0 or >= World.Size || row is < 0 or >= World.Size) return null;
        return (World.Size - 1 - row, east);
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize) => new(Gutter + World.Size * Cell + 2, World.Size * Cell + Gutter);

    /// <inheritdoc/>
    protected override void OnRender(DrawingContext dc) => Draw(dc);

    /// <summary>Draws the map as it was at the last <see cref="Update"/>.</summary>
    public void Draw(DrawingContext dc)
    {
        var area = new Rect(Gutter, 0, World.Size * Cell, World.Size * Cell);
        dc.DrawRectangle(Unseen, null, area);
        var typeface = new Typeface("Segoe UI");
        double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        for (int i = 0; i < World.Size; i++)
        {
            var label = new FormattedText(i.ToString(CultureInfo.CurrentCulture), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, 11, LabelBrush, dpi);
            dc.DrawText(label, new Point(Gutter - 6 - label.Width, Top(i) + (Cell - label.Height) / 2));
            dc.DrawText(label, new Point(Left(i) + (Cell - label.Width) / 2, World.Size * Cell + 4));
        }
        if (Ram is not { } ram || World.Identify(ram) is null) return;

        for (int north = 0; north < World.Size; north++)
            for (int east = 0; east < World.Size; east++)
            {
                var square = new Rect(Left(east), Top(north), Cell, Cell);
                var contents = World.Contents(ram, north, east);
                dc.DrawRectangle(contents.HasFlag(Square.Seen) ? SeenFloor : Unseen, GridPen, square);
                if (contents.HasFlag(Square.Hazard)) dc.DrawRectangle(HazardBrush, null, square);
                var centre = new Point(square.X + Cell / 2, square.Y + Cell / 2);
                if (contents.HasFlag(Square.Event)) dc.DrawRectangle(EventBrush, null, new Rect(centre.X - 5, centre.Y - 5, 10, 10));
                if (contents.HasFlag(Square.Teleport)) dc.DrawEllipse(null, TeleportPen, centre, 8, 8);
                if (contents.HasFlag(Square.Encounter)) dc.DrawEllipse(EncounterBrush, null, new Point(square.Right - 6, square.Top + 6), 3, 3);
            }

        // Each wall is stored twice, once for the square on either side; drawing both is harmless.
        for (int north = 0; north < World.Size; north++)
            for (int east = 0; east < World.Size; east++)
            {
                var walls = World.Walls(ram, north, east);
                double x = Left(east), y = Top(north);
                DrawWall(dc, walls[0], new Point(x, y), new Point(x + Cell, y));
                DrawWall(dc, walls[1], new Point(x + Cell, y), new Point(x + Cell, y + Cell));
                DrawWall(dc, walls[2], new Point(x, y + Cell), new Point(x + Cell, y + Cell));
                DrawWall(dc, walls[3], new Point(x, y), new Point(x, y + Cell));
            }

        int n = ram[World.NorthAddress] & 0x0F, e = ram[World.EastAddress] & 0x0F, facing = ram[World.FacingAddress] & 3;
        var middle = new Point(Left(e) + Cell / 2, Top(n) + Cell / 2);
        var arrow = new StreamGeometry();
        using (var g = arrow.Open())
        {
            g.BeginFigure(new Point(0, -10), true, true);
            g.LineTo(new Point(8, 8), true, false);
            g.LineTo(new Point(0, 3), true, false);
            g.LineTo(new Point(-8, 8), true, false);
        }
        arrow.Transform = new TransformGroup { Children = { new RotateTransform(90 * facing), new TranslateTransform(middle.X, middle.Y) } };
        dc.DrawGeometry(PartyBrush, new Pen(Brushes.Black, 1), arrow);
    }

    private static void DrawWall(DrawingContext dc, byte wall, Point from, Point to)
    {
        if ((wall & World.Wall) == 0) return;
        if (!World.IsDoor(wall))
        {
            dc.DrawLine(WallPen, from, to);
            return;
        }
        // A door: wall at either end, an opening in the middle.
        var third = new Vector((to.X - from.X) / 3, (to.Y - from.Y) / 3);
        dc.DrawLine(WallPen, from, from + third);
        dc.DrawLine(DoorPen, from + third, to - third);
        dc.DrawLine(WallPen, to - third, to);
    }

    private static double Left(int east) => Gutter + east * Cell;

    private static double Top(int north) => (World.Size - 1 - north) * Cell;

    private static Brush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static Pen FrozenPen(Brush brush, double thickness)
    {
        var pen = new Pen(brush, thickness);
        pen.Freeze();
        return pen;
    }
}
