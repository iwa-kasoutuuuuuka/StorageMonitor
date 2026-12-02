using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace StorageMonitor;

public abstract class Observable : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        return true;
    }

    protected void Raise(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public sealed class VolumeViewModel
{
    public required string Letter { get; init; }
    public required string Text { get; init; }
    public double UsedPercent { get; init; }
    public Brush BarBrush { get; init; } = Brushes.SteelBlue;
}

public sealed class DiskViewModel : Observable
{
    static readonly Brush Low = Frozen(0x26, 0xA6, 0x9A);   // teal
    static readonly Brush Mid = Frozen(0xFF, 0xB3, 0x00);   // amber
    static readonly Brush High = Frozen(0xEF, 0x53, 0x50);  // red
    static readonly Brush VolOk = Frozen(0x42, 0x8B, 0xCA);
    static readonly Brush VolFull = Frozen(0xEF, 0x53, 0x50);

    static Brush Frozen(byte r, byte g, byte b) { var x = new SolidColorBrush(Color.FromRgb(r, g, b)); x.Freeze(); return x; }

    public int Number { get; }
    public DiskHistory History { get; }

    public DiskViewModel(int number, int historyCapacity)
    {
        Number = number;
        History = new DiskHistory(historyCapacity);
    }

    /// <summary>Raised when the user edits the memo (not when it is loaded from settings).</summary>
    public event Action<DiskViewModel>? MemoEdited;

    public string? Key { get; private set; }

    string _memo = "";
    bool _loadingMemo;
    public string Memo
    {
        get => _memo;
        set { if (Set(ref _memo, value ?? "") && !_loadingMemo) MemoEdited?.Invoke(this); }
    }

    /// <summary>Binds this view model to a physical disk identity and loads its saved memo.</summary>
    public void Attach(string key, string memo)
    {
        Key = key;
        _loadingMemo = true;
        Memo = memo;
        _loadingMemo = false;
    }

    DiskKind _kind = DiskKind.Unknown;
    public DiskKind AutoKind { get; set; }
    public bool KindOverridden { get; private set; }
    public DiskKind Kind => _kind;
    public string KindLabel => KindStyle.Label(_kind);
    public Brush KindBrush => KindStyle.Brushes(_kind).fill;
    public Brush KindBorderBrush => KindStyle.Brushes(_kind).border;

    public void SetKind(DiskKind kind, bool overridden)
    {
        KindOverridden = overridden;
        if (_kind == kind) return;
        _kind = kind;
        Raise(nameof(Kind));
        Raise(nameof(KindLabel));
        Raise(nameof(KindBrush));
        Raise(nameof(KindBorderBrush));
    }

    string _title = "", _subtitle = "", _letters = "";
    public string Title { get => _title; set => Set(ref _title, value); }
    public string Subtitle { get => _subtitle; set => Set(ref _subtitle, value); }
    public string Letters { get => _letters; set => Set(ref _letters, value); }

    double _active;
    public double Active { get => _active; private set => Set(ref _active, value); }
    public string ActiveText => _hasTiming ? $"{Active:0}%" : "—";
    public Brush ActiveBrush => !_hasTiming ? NoTiming : Active >= 90 ? High : Active >= 50 ? Mid : Low;
    static readonly Brush NoTiming = Frozen(0x6B, 0x72, 0x7C);

    string _read = "", _write = "", _iops = "", _response = "", _queue = "";
    public string ReadText { get => _read; private set => Set(ref _read, value); }
    public string WriteText { get => _write; private set => Set(ref _write, value); }
    public string IopsText { get => _iops; private set => Set(ref _iops, value); }
    public string ResponseText { get => _response; private set => Set(ref _response, value); }
    public string QueueText { get => _queue; private set => Set(ref _queue, value); }

    int _revision;
    public int Revision { get => _revision; private set => Set(ref _revision, value); }

    IReadOnlyList<VolumeViewModel> _volumes = [];
    public IReadOnlyList<VolumeViewModel> Volumes { get => _volumes; private set => Set(ref _volumes, value); }

    bool _hasTiming = true;
    /// <summary>False for RAM disks etc.: active time / response / queue are not measurable.</summary>
    public bool HasTiming { get => _hasTiming; private set => Set(ref _hasTiming, value); }

    public void Update(DiskSample s)
    {
        HasTiming = s.HasTiming;
        var oldBrush = ActiveBrush;
        Active = s.ActivePercent;
        Raise(nameof(ActiveText));
        if (!ReferenceEquals(oldBrush, ActiveBrush)) Raise(nameof(ActiveBrush));

        ReadText = Format.Rate(s.ReadBytesPerSec);
        WriteText = Format.Rate(s.WriteBytesPerSec);
        IopsText = $"{s.ReadsPerSec + s.WritesPerSec:0}";
        ResponseText = s.HasTiming ? Format.Ms(s.SecPerTransfer) : "—";
        QueueText = s.HasTiming ? $"{s.QueueLength:0.00}" : "—";

        History.Add(s.ActivePercent, s.ReadBytesPerSec, s.WriteBytesPerSec);
        Revision++;
    }

    public void SetVolumes(IEnumerable<VolumeInfo> vols)
    {
        Volumes = vols.Select(v => new VolumeViewModel
        {
            Letter = v.Letter,
            Text = $"{v.Letter} {(string.IsNullOrEmpty(v.Label) ? "" : v.Label + " ")}" +
                   $"空き {Format.Size(v.Free)} / {Format.Size(v.Total)}",
            UsedPercent = v.UsedFraction * 100,
            BarBrush = v.UsedFraction >= 0.9 ? VolFull : VolOk,
        }).ToList();
    }

    public void ResetHistory(int capacity)
    {
        History.Reset(capacity);
        Revision++;
    }
}

public sealed class MainViewModel : Observable
{
    public ObservableCollection<DiskViewModel> Disks { get; } = [];

    string _totalRead = "", _totalWrite = "", _status = "起動中…";
    public string TotalRead { get => _totalRead; set => Set(ref _totalRead, value); }
    public string TotalWrite { get => _totalWrite; set => Set(ref _totalWrite, value); }
    public string Status { get => _status; set => Set(ref _status, value); }

    double _tileWidth = 360;
    public double TileWidth { get => _tileWidth; set => Set(ref _tileWidth, value); }

    bool _listMode;
    public bool ListMode { get => _listMode; set => Set(ref _listMode, value); }
}
