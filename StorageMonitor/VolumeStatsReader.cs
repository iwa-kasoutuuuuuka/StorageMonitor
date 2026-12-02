using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace StorageMonitor;

/// <summary>
/// Measures drives that have no \PhysicalDisk performance counters (RAM disks such as ImDisk,
/// virtual file-system drives) using FSCTL_FILESYSTEM_GET_STATISTICS. Works without admin rights.
/// Gives read/write bytes and operation counts only — there is no active time, latency or queue.
/// Counts file-system I/O that reaches the device (cache hits are not counted, like disk counters).
/// </summary>
public sealed class VolumeStatsReader
{
    /// <summary>Volumes are given disk numbers starting here so they sort after physical disks.</summary>
    public const int NumberBase = 1000;

    const uint FSCTL_FILESYSTEM_GET_STATISTICS = 0x00090060;
    const uint FILE_SHARE_ALL = 7;
    const uint OPEN_EXISTING = 3;
    const uint FILE_FLAG_BACKUP_SEMANTICS = 0x02000000;
    const int ERROR_MORE_DATA = 234;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr sa, uint disposition, uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool DeviceIoControl(SafeFileHandle h, uint code, IntPtr inBuf, int inSize, IntPtr outBuf, int outSize, out int returned, IntPtr overlapped);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern int QueryDosDevice(string device, StringBuilder target, int max);

    /// <summary>Raw per-processor counters: [reads, readBytes, writes, writeBytes] per processor.</summary>
    sealed class Snapshot
    {
        public required uint[] Values { get; init; }
        public long Ticks { get; init; }
    }

    readonly Dictionary<string, Snapshot> _last = new(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<string> _unsupported = new(StringComparer.OrdinalIgnoreCase);
    int _bufferSize = 64 * 1024;

    public static int NumberFor(string letter) => NumberBase + (char.ToUpperInvariant(letter[0]) - 'A');

    /// <summary>
    /// Samples every local drive letter that is not already covered by a physical disk.
    /// The first call for a drive only primes it (no sample returned).
    /// </summary>
    public (List<DiskSample> samples, Dictionary<int, DiskInfo> infos) Read(ISet<string> coveredLetters)
    {
        var samples = new List<DiskSample>();
        var infos = new Dictionary<int, DiskInfo>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var root in Environment.GetLogicalDrives())
        {
            string letter = root[..2]; // "R:"
            if (coveredLetters.Contains(letter) || _unsupported.Contains(letter)) continue;

            DriveType type;
            try { type = new DriveInfo(letter).DriveType; } catch { continue; }
            if (type is not (DriveType.Fixed or DriveType.Removable or DriveType.Ram)) continue;

            var now = Capture(letter);
            if (now == null) { _unsupported.Add(letter); continue; }
            seen.Add(letter);

            int number = NumberFor(letter);
            string device = DosDevice(letter);
            infos[number] = Describe(number, letter, device, type);

            if (_last.TryGetValue(letter, out var prev) && prev.Values.Length == now.Values.Length)
            {
                double sec = (now.Ticks - prev.Ticks) / (double)TimeSpan.TicksPerSecond;
                if (sec > 0)
                {
                    // Counters are 32-bit and wrap around; unsigned subtraction per processor handles that.
                    var d = new double[4];
                    for (int i = 0; i < now.Values.Length; i++) d[i % 4] += unchecked(now.Values[i] - prev.Values[i]);
                    samples.Add(new DiskSample
                    {
                        Number = number,
                        Instance = $"{number} {letter}",
                        HasTiming = false,
                        IdlePercent = 100,
                        ReadsPerSec = d[0] / sec,
                        ReadBytesPerSec = d[1] / sec,
                        WritesPerSec = d[2] / sec,
                        WriteBytesPerSec = d[3] / sec,
                    });
                }
            }
            _last[letter] = now;
        }

        foreach (var gone in _last.Keys.Where(k => !seen.Contains(k)).ToList()) _last.Remove(gone);
        return (samples, infos);
    }

    /// <summary>Forget drives that failed before (e.g. after drive letters change).</summary>
    public void ResetUnsupported() => _unsupported.Clear();

    Snapshot? Capture(string letter)
    {
        // A handle to the root directory routes the FSCTL to the mounted file system.
        // (Opening the volume device itself sends it to the storage driver, which rejects it.)
        using var h = CreateFile(letter + @"\", 0, FILE_SHARE_ALL, IntPtr.Zero, OPEN_EXISTING, FILE_FLAG_BACKUP_SEMANTICS, IntPtr.Zero);
        if (h.IsInvalid) return null;

        for (int attempt = 0; attempt < 3; attempt++)
        {
            IntPtr buf = Marshal.AllocHGlobal(_bufferSize);
            try
            {
                if (!DeviceIoControl(h, FSCTL_FILESYSTEM_GET_STATISTICS, IntPtr.Zero, 0, buf, _bufferSize, out int ret, IntPtr.Zero))
                {
                    if (Marshal.GetLastWin32Error() == ERROR_MORE_DATA) { _bufferSize *= 4; continue; }
                    return null;
                }
                // FILESYSTEM_STATISTICS (one per processor, each SizeOfCompleteStructure bytes):
                //   WORD FileSystemType @0, WORD Version @2, DWORD SizeOfCompleteStructure @4,
                //   DWORD UserFileReads @8, UserFileReadBytes @12, UserDiskReads @16,
                //   DWORD UserFileWrites @20, UserFileWriteBytes @24, UserDiskWrites @28
                int each = Marshal.ReadInt32(buf, 4);
                if (each <= 0) return null;
                int n = ret / each;
                var values = new uint[n * 4];
                for (int p = 0; p < n; p++)
                {
                    IntPtr b = buf + p * each;
                    values[p * 4 + 0] = (uint)Marshal.ReadInt32(b, 8);
                    values[p * 4 + 1] = (uint)Marshal.ReadInt32(b, 12);
                    values[p * 4 + 2] = (uint)Marshal.ReadInt32(b, 20);
                    values[p * 4 + 3] = (uint)Marshal.ReadInt32(b, 24);
                }
                return new Snapshot { Values = values, Ticks = DateTime.UtcNow.Ticks };
            }
            finally
            {
                Marshal.FreeHGlobal(buf);
            }
        }
        return null;
    }

    static string DosDevice(string letter)
    {
        var sb = new StringBuilder(1024);
        return QueryDosDevice(letter, sb, sb.Capacity) > 0 ? sb.ToString() : "";
    }

    static DiskInfo Describe(int number, string letter, string device, DriveType type)
    {
        bool ram = type == DriveType.Ram
                   || device.Contains("ImDisk", StringComparison.OrdinalIgnoreCase)
                   || device.Contains("Ram", StringComparison.OrdinalIgnoreCase);
        string driver = device.StartsWith(@"\Device\", StringComparison.OrdinalIgnoreCase)
            ? device[@"\Device\".Length..].TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9')
            : device;
        if (driver.StartsWith("Volume{", StringComparison.OrdinalIgnoreCase)) driver = "仮想ボリューム";

        ulong size = 0;
        string format = "";
        try
        {
            var di = new DriveInfo(letter);
            if (di.IsReady) { size = (ulong)di.TotalSize; format = di.DriveFormat; }
        }
        catch { }

        return new DiskInfo(number, $"vol|{letter}|{device}", driver, format, ram ? DiskKind.RamDisk : DiskKind.Virtual, size);
    }
}
