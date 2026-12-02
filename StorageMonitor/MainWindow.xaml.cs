using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StorageMonitor;

public partial class MainWindow : Window
{
    const int HistorySeconds = 60;
    const int VolumeRefreshSeconds = 5;

    readonly MainViewModel _vm = new();
    readonly CancellationTokenSource _cts = new();
    readonly DiskSettingsStore _settings = DiskSettingsStore.Load();
    readonly System.Windows.Threading.DispatcherTimer _saveTimer;
    int _intervalMs = 1000;

    int HistoryCapacity => HistorySeconds * 1000 / _intervalMs + 1;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;

        // Debounced save of memos (typing writes once, ~0.8 s after the last key).
        _saveTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(800) };
        _saveTimer.Tick += (_, _) => { _saveTimer.Stop(); _settings.Save(); };
        Closing += (_, _) => { if (_saveTimer.IsEnabled) { _saveTimer.Stop(); _settings.Save(); } };
        Loaded += async (_, _) => await RunAsync(_cts.Token);
        Closed += (_, _) => _cts.Cancel();

        // Diagnostic: StorageMonitor.exe --snapshot out.png [list]  → saves a screenshot after 8 s and exits.
        var args = Environment.GetCommandLineArgs();
        int si = Array.IndexOf(args, "--snapshot");
        if (si >= 0 && si + 1 < args.Length)
        {
            string path = args[si + 1];
            bool list = args.Contains("list");
            Loaded += async (_, _) =>
            {
                if (list) { ListPanel.Visibility = Visibility.Visible; TileScroll.Visibility = Visibility.Collapsed; }
                await Task.Delay(8000);
                if (args.Contains("bottom")) { TileScroll.ScrollToEnd(); await Task.Delay(300); }
                SaveSnapshot(path);
                Close();
            };
        }
    }

    void SaveSnapshot(string path)
    {
        var root = (FrameworkElement)Content;
        var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(this);
        var bmp = new System.Windows.Media.Imaging.RenderTargetBitmap(
            (int)(root.ActualWidth * dpi.DpiScaleX), (int)(root.ActualHeight * dpi.DpiScaleY),
            dpi.PixelsPerInchX, dpi.PixelsPerInchY, System.Windows.Media.PixelFormats.Pbgra32);
        bmp.Render(root);
        var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
        enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));
        using var fs = System.IO.File.Create(path);
        enc.Save(fs);
    }

    async Task RunAsync(CancellationToken ct)
    {
        PdhDiskReader? reader = null;
        var meta = new Dictionary<int, DiskInfo>();
        Dictionary<string, VolumeInfo>? volumes = null;
        var volReader = new VolumeStatsReader();
        string drivesKey = "", instancesKey = "";
        DateTime lastVolumeRefresh = DateTime.MinValue;

        try
        {
            while (!ct.IsCancellationRequested)
            {
                // Recreate the PDH query when drive letters change (USB plugged/unplugged).
                string currentDrives = string.Join(",", Environment.GetLogicalDrives());
                if (reader == null || currentDrives != drivesKey)
                {
                    drivesKey = currentDrives;
                    var old = reader;
                    (reader, meta) = await Task.Run(() =>
                    {
                        old?.Dispose();
                        return (new PdhDiskReader(), DiskMetadata.LoadDisks());
                    });
                    lastVolumeRefresh = DateTime.MinValue;
                    volReader.ResetUnsupported();
                }

                await Task.Delay(_intervalMs, ct);

                var r = reader;
                var (disks, total) = await Task.Run(r.Read, ct);

                string key = string.Join("|", disks.Select(d => d.Instance));
                if (key != instancesKey && instancesKey != "")
                {
                    meta = await Task.Run(DiskMetadata.LoadDisks, ct);
                    lastVolumeRefresh = DateTime.MinValue;
                }
                instancesKey = key;

                // Drives without physical-disk counters (RAM disks, virtual drives).
                var covered = disks.SelectMany(d => d.Letters).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var (volSamples, volInfos) = await Task.Run(() => volReader.Read(covered), ct);
                disks.AddRange(volSamples);
                foreach (var (n, vi) in volInfos) meta[n] = vi;

                bool volumesUpdated = false;
                if ((DateTime.Now - lastVolumeRefresh).TotalSeconds >= VolumeRefreshSeconds)
                {
                    var letters = disks.SelectMany(d => d.Letters).ToList();
                    volumes = await Task.Run(() => DiskMetadata.LoadVolumes(letters), ct);
                    lastVolumeRefresh = DateTime.Now;
                    volumesUpdated = true;
                }

                Apply(disks, total, meta, volumesUpdated ? volumes : null);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            _vm.Status = "エラー: " + ex.Message;
        }
        finally
        {
            reader?.Dispose();
        }
    }

    void Apply(List<DiskSample> disks, DiskSample? total, Dictionary<int, DiskInfo> meta, Dictionary<string, VolumeInfo>? volumes)
    {
        var present = disks.Select(d => d.Number).ToHashSet();
        for (int i = _vm.Disks.Count - 1; i >= 0; i--)
            if (!present.Contains(_vm.Disks[i].Number)) _vm.Disks.RemoveAt(i);

        foreach (var s in disks)
        {
            var vm = _vm.Disks.FirstOrDefault(d => d.Number == s.Number);
            if (vm == null)
            {
                vm = new DiskViewModel(s.Number, HistoryCapacity);
                vm.MemoEdited += OnMemoEdited;
                int idx = 0;
                while (idx < _vm.Disks.Count && _vm.Disks[idx].Number < s.Number) idx++;
                _vm.Disks.Insert(idx, vm);
            }

            var letters = s.Letters;
            vm.Letters = string.Join(" ", letters);
            vm.Title = s.Number >= VolumeStatsReader.NumberBase ? $"ボリューム ({vm.Letters})"
                     : letters.Count > 0 ? $"ディスク {s.Number} ({vm.Letters})" : $"ディスク {s.Number}";

            if (meta.TryGetValue(s.Number, out var info))
            {
                var parts = new[] { info.Model, info.Bus, info.Size > 0 ? Format.Size(info.Size) : "" };
                vm.Subtitle = string.Join(" · ", parts.Where(p => !string.IsNullOrEmpty(p)));

                // A different physical disk may now hold this disk number (USB re-plug) → reload its memo.
                if (vm.Key != info.Key)
                {
                    _settings.Disks.TryGetValue(info.Key, out var note);
                    vm.Attach(info.Key, note?.Memo ?? "");
                    if (note != null && note.LastSeenModel != info.Model) { note.LastSeenModel = info.Model; ScheduleSave(); }
                }
                vm.AutoKind = info.Kind;
                var over = _settings.Disks.GetValueOrDefault(info.Key)?.KindOverride;
                vm.SetKind(over ?? info.Kind, over != null);
            }

            vm.Update(s);

            if (volumes != null)
                vm.SetVolumes(letters.Where(volumes.ContainsKey).Select(l => volumes[l]));
        }

        if (total != null)
        {
            _vm.TotalRead = Format.Rate(total.ReadBytesPerSec);
            _vm.TotalWrite = Format.Rate(total.WriteBytesPerSec);
        }
        var busy = disks.Count(d => d.HasTiming && d.ActivePercent >= 90);
        _vm.Status = $"{disks.Count} 台のディスク" + (busy > 0 ? $" · 高負荷 {busy} 台" : "") +
                     $" · 最終更新 {DateTime.Now:HH:mm:ss}";
    }

    void ScheduleSave()
    {
        _saveTimer.Stop();
        _saveTimer.Start();
    }

    void OnMemoEdited(DiskViewModel vm)
    {
        if (vm.Key == null) return;
        var note = _settings.Get(vm.Key);
        note.Memo = vm.Memo.Trim();
        ScheduleSave();
    }

    /// <summary>Enter / Esc leaves the memo box.</summary>
    void Memo_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key is System.Windows.Input.Key.Enter or System.Windows.Input.Key.Escape)
        {
            System.Windows.Input.Keyboard.ClearFocus();
            FocusManager.SetFocusedElement(this, this);
            e.Handled = true;
        }
    }

    /// <summary>Left-click on the type badge opens the type menu.</summary>
    void Badge_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement { ContextMenu: { } menu, DataContext: DiskViewModel vm } fe)
        {
            BuildKindMenu(menu, vm);
            menu.PlacementTarget = fe;
            menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            menu.IsOpen = true;
            e.Handled = true;
        }
    }

    void Badge_ContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        if (sender is FrameworkElement { ContextMenu: { } menu, DataContext: DiskViewModel vm })
            BuildKindMenu(menu, vm);
    }

    void BuildKindMenu(ContextMenu menu, DiskViewModel vm)
    {
        menu.Items.Clear();
        var auto = new MenuItem { Header = $"自動判定 ({KindStyle.Label(vm.AutoKind)})", IsChecked = !vm.KindOverridden };
        auto.Click += (_, _) => SetKindOverride(vm, null);
        menu.Items.Add(auto);
        menu.Items.Add(new Separator());
        foreach (var k in new[] { DiskKind.NvmeSsd, DiskKind.Ssd, DiskKind.Hdd, DiskKind.SdCard, DiskKind.UsbFlash, DiskKind.RamDisk, DiskKind.Virtual })
        {
            var item = new MenuItem { Header = KindStyle.Label(k), IsChecked = vm.KindOverridden && vm.Kind == k };
            var swatch = new System.Windows.Shapes.Rectangle
            {
                Width = 10, Height = 10, RadiusX = 2, RadiusY = 2, Fill = KindStyle.Brushes(k).fill,
            };
            item.Icon = swatch;
            item.Click += (_, _) => SetKindOverride(vm, k);
            menu.Items.Add(item);
        }
    }

    void SetKindOverride(DiskViewModel vm, DiskKind? kind)
    {
        if (vm.Key == null) return;
        _settings.Get(vm.Key).KindOverride = kind;
        vm.SetKind(kind ?? vm.AutoKind, kind != null);
        _settings.Save();
    }

    void TileScroll_SizeChanged(object sender, SizeChangedEventArgs e) => UpdateTileWidth();

    void UpdateTileWidth()
    {
        if (TileScroll == null) return;
        // ViewportWidth includes the ScrollViewer's padding (6 px each side).
        double avail = (TileScroll.ViewportWidth > 0 ? TileScroll.ViewportWidth : TileScroll.ActualWidth - 18) - 13;
        const double minTile = 340, margin = 12;
        int cols = Math.Max(1, (int)(avail / (minTile + margin)));
        _vm.TileWidth = Math.Max(200, Math.Floor(avail / cols) - margin);
    }

    void TileView_Checked(object sender, RoutedEventArgs e)
    {
        if (ListPanel == null) return;
        ListPanel.Visibility = Visibility.Collapsed;
        TileScroll.Visibility = Visibility.Visible;
        Dispatcher.BeginInvoke(UpdateTileWidth);
    }

    void ListView_Checked(object sender, RoutedEventArgs e)
    {
        ListPanel.Visibility = Visibility.Visible;
        TileScroll.Visibility = Visibility.Collapsed;
    }

    void Interval_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton { Tag: string tag } && int.TryParse(tag, out int ms) && ms != _intervalMs)
        {
            _intervalMs = ms;
            foreach (var d in _vm.Disks) d.ResetHistory(HistoryCapacity);
        }
    }
}
