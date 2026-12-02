using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace StorageMonitor;

/// <summary>Fixed-size ring buffer of recent samples for one disk.</summary>
public sealed class DiskHistory
{
    public int Capacity { get; private set; }
    public int Count { get; private set; }
    double[] _active, _read, _write;
    int _head; // next write position

    public DiskHistory(int capacity)
    {
        Capacity = capacity;
        _active = new double[capacity];
        _read = new double[capacity];
        _write = new double[capacity];
    }

    public void Reset(int capacity)
    {
        Capacity = capacity;
        _active = new double[capacity];
        _read = new double[capacity];
        _write = new double[capacity];
        _head = 0;
        Count = 0;
    }

    public void Add(double active, double read, double write)
    {
        _active[_head] = active;
        _read[_head] = read;
        _write[_head] = write;
        _head = (_head + 1) % Capacity;
        if (Count < Capacity) Count++;
    }

    /// <summary>i = 0 is the oldest of the stored samples.</summary>
    int Index(int i) => (_head - Count + i + Capacity * 2) % Capacity;
    public double Active(int i) => _active[Index(i)];
    public double Read(int i) => _read[Index(i)];
    public double Write(int i) => _write[Index(i)];

    public double MaxThroughput()
    {
        double m = 0;
        for (int i = 0; i < Count; i++) m = Math.Max(m, Math.Max(Read(i), Write(i)));
        return m;
    }
}

public enum GraphKind { Active, Throughput }

/// <summary>Lightweight history chart drawn directly in OnRender.</summary>
public sealed class HistoryGraph : FrameworkElement
{
    public static readonly DependencyProperty HistoryProperty = DependencyProperty.Register(
        nameof(History), typeof(DiskHistory), typeof(HistoryGraph),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty RevisionProperty = DependencyProperty.Register(
        nameof(Revision), typeof(int), typeof(HistoryGraph),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty KindProperty = DependencyProperty.Register(
        nameof(Kind), typeof(GraphKind), typeof(HistoryGraph),
        new FrameworkPropertyMetadata(GraphKind.Active, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty AccentProperty = DependencyProperty.Register(
        nameof(Accent), typeof(Brush), typeof(HistoryGraph),
        new FrameworkPropertyMetadata(Brushes.Teal, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ShowLabelsProperty = DependencyProperty.Register(
        nameof(ShowLabels), typeof(bool), typeof(HistoryGraph),
        new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

    public DiskHistory? History { get => (DiskHistory?)GetValue(HistoryProperty); set => SetValue(HistoryProperty, value); }
    public int Revision { get => (int)GetValue(RevisionProperty); set => SetValue(RevisionProperty, value); }
    public GraphKind Kind { get => (GraphKind)GetValue(KindProperty); set => SetValue(KindProperty, value); }
    public Brush Accent { get => (Brush)GetValue(AccentProperty); set => SetValue(AccentProperty, value); }
    public bool ShowLabels { get => (bool)GetValue(ShowLabelsProperty); set => SetValue(ShowLabelsProperty, value); }

    static readonly Brush Background = Freeze(new SolidColorBrush(Color.FromRgb(0x1C, 0x1F, 0x24)));
    static readonly Pen GridPen = Freeze(new Pen(Freeze(new SolidColorBrush(Color.FromRgb(0x2E, 0x33, 0x3B))), 1));
    static readonly Pen BorderPen = Freeze(new Pen(Freeze(new SolidColorBrush(Color.FromRgb(0x3A, 0x40, 0x4A))), 1));
    public static readonly Color ReadColor = Color.FromRgb(0x4F, 0xC3, 0xF7);
    public static readonly Color WriteColor = Color.FromRgb(0xFF, 0xA7, 0x26);
    static readonly Brush LabelBrush = Freeze(new SolidColorBrush(Color.FromRgb(0x8A, 0x91, 0x9C)));
    static readonly Typeface LabelFace = new("Segoe UI");

    static T Freeze<T>(T f) where T : Freezable { f.Freeze(); return f; }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight;
        if (w < 4 || h < 4) return;
        var rect = new Rect(0.5, 0.5, w - 1, h - 1);
        dc.DrawRectangle(Background, BorderPen, rect);

        // grid: 4 horizontal, 6 vertical
        for (int i = 1; i < 4; i++)
        {
            double y = Math.Round(h * i / 4) + 0.5;
            dc.DrawLine(GridPen, new Point(1, y), new Point(w - 1, y));
        }
        for (int i = 1; i < 6; i++)
        {
            double x = Math.Round(w * i / 6) + 0.5;
            dc.DrawLine(GridPen, new Point(x, 1), new Point(x, h - 1));
        }

        var hist = History;
        if (hist == null || hist.Count < 2) return;

        dc.PushClip(new RectangleGeometry(new Rect(1, 1, w - 2, h - 2)));
        if (Kind == GraphKind.Active)
        {
            DrawSeries(dc, hist, i => hist.Active(i) / 100.0, ((SolidColorBrush)Accent).Color, w, h);
        }
        else
        {
            double max = NiceMax(hist.MaxThroughput());
            DrawSeries(dc, hist, i => hist.Read(i) / max, ReadColor, w, h);
            DrawSeries(dc, hist, i => hist.Write(i) / max, WriteColor, w, h);
            if (ShowLabels) DrawLabel(dc, Format.RateShort(max), 4, 2);
        }
        dc.Pop();
    }

    void DrawSeries(DrawingContext dc, DiskHistory hist, Func<int, double> norm, Color color, double w, double h)
    {
        int n = hist.Count;
        int cap = hist.Capacity;
        double step = (w - 2) / (cap - 1);
        double x0 = (w - 1) - (n - 1) * step; // right-aligned: newest at right edge

        var line = new StreamGeometry();
        var fill = new StreamGeometry();
        using (var lc = line.Open())
        using (var fc = fill.Open())
        {
            fc.BeginFigure(new Point(x0, h), true, true);
            for (int i = 0; i < n; i++)
            {
                double v = Math.Clamp(norm(i), 0, 1);
                var p = new Point(x0 + i * step, (h - 1) - v * (h - 3));
                if (i == 0) lc.BeginFigure(p, false, false); else lc.LineTo(p, true, true);
                fc.LineTo(p, true, true);
            }
            fc.LineTo(new Point(x0 + (n - 1) * step, h), true, true);
        }
        line.Freeze();
        fill.Freeze();

        var fillBrush = new SolidColorBrush(Color.FromArgb(0x40, color.R, color.G, color.B));
        fillBrush.Freeze();
        var pen = new Pen(new SolidColorBrush(color), 1.4) { LineJoin = PenLineJoin.Round };
        pen.Freeze();
        dc.DrawGeometry(fillBrush, null, fill);
        dc.DrawGeometry(null, pen, line);
    }

    void DrawLabel(DrawingContext dc, string text, double x, double y)
    {
        var ft = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            LabelFace, 10, LabelBrush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        dc.DrawText(ft, new Point(x, y));
    }

    /// <summary>Rounds a max throughput up to a 1/2/5 step, min 1 MB/s.</summary>
    public static double NiceMax(double bytes)
    {
        double min = 1024 * 1024;
        if (bytes <= min) return min;
        double exp = Math.Pow(10, Math.Floor(Math.Log10(bytes)));
        foreach (var m in new[] { 1.0, 2.0, 5.0, 10.0 })
            if (bytes <= m * exp) return m * exp;
        return 10 * exp;
    }
}
