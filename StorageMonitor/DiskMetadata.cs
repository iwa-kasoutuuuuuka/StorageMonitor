using System.IO;
using System.Management;

namespace StorageMonitor;

public enum DiskKind { Unknown, NvmeSsd, Ssd, Hdd, SdCard, UsbFlash, RamDisk, Virtual }

/// <param name="Key">Stable identity of the physical disk (survives disk-number changes), used for memos.</param>
public sealed record DiskInfo(int Number, string Key, string Model, string Bus, DiskKind Kind, ulong Size);

public sealed record VolumeInfo(string Letter, string Label, string Format, long Total, long Free)
{
    public long Used => Total - Free;
    public double UsedFraction => Total > 0 ? (double)Used / Total : 0;
}

public static class DiskMetadata
{
    const string StorageNs = @"root\Microsoft\Windows\Storage";

    /// <summary>Model / bus / kind per disk number, from the Storage WMI namespace and Win32_DiskDrive.</summary>
    public static Dictionary<int, DiskInfo> LoadDisks()
    {
        var media = new Dictionary<int, int>();
        var w32Media = new Dictionary<int, string>();
        var result = new Dictionary<int, DiskInfo>();

        Query(StorageNs, "SELECT DeviceId, MediaType FROM MSFT_PhysicalDisk", o =>
        {
            if (int.TryParse(o["DeviceId"]?.ToString(), out int id))
                media[id] = Convert.ToInt32(o["MediaType"] ?? 0);
        });

        Query(@"root\cimv2", "SELECT Index, MediaType FROM Win32_DiskDrive", o =>
            w32Media[Convert.ToInt32(o["Index"])] = o["MediaType"]?.ToString() ?? "");

        Query(StorageNs, "SELECT Number, FriendlyName, BusType, Size, UniqueId, SerialNumber FROM MSFT_Disk", o =>
        {
            int n = Convert.ToInt32(o["Number"]);
            string model = (o["FriendlyName"]?.ToString() ?? "").Trim();
            int bus = Convert.ToInt32(o["BusType"] ?? 0);
            ulong size = Convert.ToUInt64(o["Size"] ?? 0UL);
            string key = $"{o["UniqueId"]}|{o["SerialNumber"]?.ToString()?.Trim()}|{size}";
            var kind = Classify(bus, media.GetValueOrDefault(n), model, w32Media.GetValueOrDefault(n, ""));
            result[n] = new DiskInfo(n, key, model, BusName(bus), kind, size);
        });
        return result;
    }

    static void Query(string ns, string wql, Action<ManagementObject> each)
    {
        try
        {
            using var s = new ManagementObjectSearcher(ns, wql);
            foreach (ManagementObject o in s.Get())
                using (o) each(o);
        }
        catch { /* optional info */ }
    }

    /// <summary>Best-effort guess. The user can override it per disk from the badge menu.</summary>
    public static DiskKind Classify(int bus, int mediaType, string model, string win32MediaType)
    {
        string m = model.ToUpperInvariant();
        bool removable = win32MediaType.Contains("Removable", StringComparison.OrdinalIgnoreCase);

        if (bus is 12 or 13) return DiskKind.SdCard;                       // SD / MMC bus
        string[] sdWords = ["SD/MMC", "SDXC", "SDHC", "MICROSD", "SD CARD", "CARD READER", "CARDREADER", "MULTI-CARD", "MULTICARD"];
        if (sdWords.Any(m.Contains)) return DiskKind.SdCard;

        if (bus == 17) return DiskKind.NvmeSsd;
        if (mediaType == 3) return DiskKind.Hdd;

        string[] flashWords = ["FLASH DRIVE", "FLASH DISK", "USB DISK", "USB FLASH", "THUMB", "JUMPDRIVE", "DATATRAVELER", "CRUZER"];
        if (removable || flashWords.Any(m.Contains)) return DiskKind.UsbFlash;

        if (mediaType is 4 or 5) return DiskKind.Ssd;
        if (m.Contains("SSD")) return DiskKind.Ssd;
        if (m.Contains("HDD")) return DiskKind.Hdd;
        return DiskKind.Unknown;
    }

    /// <summary>Capacity / free space for the given drive letters. Skips drives that are not ready.</summary>
    public static Dictionary<string, VolumeInfo> LoadVolumes(IEnumerable<string> letters)
    {
        var result = new Dictionary<string, VolumeInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (var l in letters.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                var d = new DriveInfo(l);
                if (!d.IsReady) continue;
                result[l] = new VolumeInfo(l, d.VolumeLabel, d.DriveFormat, d.TotalSize, d.AvailableFreeSpace);
            }
            catch { }
        }
        return result;
    }

    static string BusName(int b) => b switch
    {
        1 => "SCSI", 2 => "ATAPI", 3 => "ATA", 4 => "IEEE 1394", 5 => "SSA", 6 => "Fibre Channel",
        7 => "USB", 8 => "RAID", 9 => "iSCSI", 10 => "SAS", 11 => "SATA", 12 => "SD", 13 => "MMC",
        15 => "仮想ファイル", 16 => "記憶域スペース", 17 => "NVMe", 18 => "SCM", 19 => "UFS",
        _ => "",
    };
}
