using System.IO;
using System.Text.Json;
using System.Windows.Media;

namespace StorageMonitor;

/// <summary>Per-disk user data (memo, type override), keyed by DiskInfo.Key.</summary>
public sealed class DiskNote
{
    public string Memo { get; set; } = "";
    public DiskKind? KindOverride { get; set; }
    public string LastSeenModel { get; set; } = "";
}

/// <summary>Saved to %APPDATA%\StorageMonitor\settings.json so it survives moving the exe.</summary>
public sealed class DiskSettingsStore
{
    public static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "StorageMonitor", "settings.json");

    static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public Dictionary<string, DiskNote> Disks { get; set; } = [];

    public static DiskSettingsStore Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<DiskSettingsStore>(File.ReadAllText(FilePath), Json) ?? new();
        }
        catch { }
        return new();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(this, Json));
            File.Move(tmp, FilePath, overwrite: true);
        }
        catch { }
    }

    public DiskNote Get(string key)
    {
        if (!Disks.TryGetValue(key, out var n)) Disks[key] = n = new DiskNote();
        return n;
    }
}

/// <summary>Label and color for each disk type badge.</summary>
public static class KindStyle
{
    public static string Label(DiskKind k) => k switch
    {
        DiskKind.NvmeSsd => "NVMe SSD",
        DiskKind.Ssd => "SSD",
        DiskKind.Hdd => "HDD",
        DiskKind.SdCard => "SDカード",
        DiskKind.UsbFlash => "USBメモリ",
        DiskKind.RamDisk => "RAMディスク",
        DiskKind.Virtual => "仮想ドライブ",
        _ => "不明",
    };

    public static Color Color(DiskKind k) => k switch
    {
        DiskKind.NvmeSsd => System.Windows.Media.Color.FromRgb(0xAB, 0x47, 0xBC), // purple
        DiskKind.Ssd => System.Windows.Media.Color.FromRgb(0x5C, 0x6B, 0xC0),     // indigo
        DiskKind.Hdd => System.Windows.Media.Color.FromRgb(0x8D, 0x6E, 0x63),     // brown
        DiskKind.SdCard => System.Windows.Media.Color.FromRgb(0xEC, 0x40, 0x7A),  // pink
        DiskKind.UsbFlash => System.Windows.Media.Color.FromRgb(0x43, 0xA0, 0x47),// green
        DiskKind.RamDisk => System.Windows.Media.Color.FromRgb(0x00, 0x97, 0xA7), // cyan
        DiskKind.Virtual => System.Windows.Media.Color.FromRgb(0x60, 0x7D, 0x8B), // blue grey
        _ => System.Windows.Media.Color.FromRgb(0x75, 0x75, 0x75),
    };

    static readonly Dictionary<DiskKind, (Brush fill, Brush border)> Cache = [];

    public static (Brush fill, Brush border) Brushes(DiskKind k)
    {
        if (Cache.TryGetValue(k, out var b)) return b;
        var c = Color(k);
        var fill = new SolidColorBrush(c); fill.Freeze();
        var border = new SolidColorBrush(System.Windows.Media.Color.FromArgb(0x90, c.R, c.G, c.B)); border.Freeze();
        return Cache[k] = (fill, border);
    }
}
