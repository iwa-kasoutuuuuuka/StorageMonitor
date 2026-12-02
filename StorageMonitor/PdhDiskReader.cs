using System.Runtime.InteropServices;

namespace StorageMonitor;

/// <summary>One physical disk's counter values for a single sample.</summary>
public sealed class DiskSample
{
    public int Number { get; init; }
    public string Instance { get; init; } = "";
    public double IdlePercent { get; set; } = 100;
    public double ReadBytesPerSec { get; set; }
    public double WriteBytesPerSec { get; set; }
    public double ReadsPerSec { get; set; }
    public double WritesPerSec { get; set; }
    public double SecPerTransfer { get; set; }
    public double QueueLength { get; set; }

    /// <summary>False for volumes measured via file-system statistics (RAM disks etc.):
    /// active time, response time and queue length are not available.</summary>
    public bool HasTiming { get; init; } = true;

    /// <summary>Same definition Task Manager uses: 100 - % Idle Time.</summary>
    public double ActivePercent => Math.Clamp(100.0 - IdlePercent, 0, 100);

    /// <summary>Drive letters parsed from the instance name, e.g. "2 E: F:" → ["E:", "F:"].</summary>
    public IReadOnlyList<string> Letters =>
        Instance.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).Where(t => t.EndsWith(':')).ToList();
}

/// <summary>
/// Reads \PhysicalDisk(*) counters through PDH using English counter names,
/// so it works on Japanese (or any) Windows locale.
/// </summary>
public sealed class PdhDiskReader : IDisposable
{
    const uint PDH_FMT_DOUBLE = 0x00000200;
    const uint PDH_FMT_NOCAP100 = 0x00008000;
    const uint PDH_MORE_DATA = 0x800007D2;
    const uint PDH_CSTATUS_VALID_DATA = 0x0;
    const uint PDH_CSTATUS_NEW_DATA = 0x1;

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    static extern uint PdhOpenQuery(string? dataSource, IntPtr userData, out IntPtr query);

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    static extern uint PdhAddEnglishCounter(IntPtr query, string fullCounterPath, IntPtr userData, out IntPtr counter);

    [DllImport("pdh.dll")]
    static extern uint PdhCollectQueryData(IntPtr query);

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    static extern uint PdhGetFormattedCounterArray(IntPtr counter, uint format, ref uint bufferSize, out uint itemCount, IntPtr itemBuffer);

    [DllImport("pdh.dll")]
    static extern uint PdhCloseQuery(IntPtr query);

    enum Kind { Idle, ReadBytes, WriteBytes, Reads, Writes, SecPerTransfer, Queue }

    static readonly (Kind kind, string name)[] Counters =
    [
        (Kind.Idle, "% Idle Time"),
        (Kind.ReadBytes, "Disk Read Bytes/sec"),
        (Kind.WriteBytes, "Disk Write Bytes/sec"),
        (Kind.Reads, "Disk Reads/sec"),
        (Kind.Writes, "Disk Writes/sec"),
        (Kind.SecPerTransfer, "Avg. Disk sec/Transfer"),
        (Kind.Queue, "Avg. Disk Queue Length"),
    ];

    IntPtr _query;
    readonly List<(Kind kind, IntPtr handle)> _handles = [];

    public PdhDiskReader()
    {
        uint s = PdhOpenQuery(null, IntPtr.Zero, out _query);
        if (s != 0) throw new InvalidOperationException($"PdhOpenQuery failed: 0x{s:X8}");
        foreach (var (kind, name) in Counters)
        {
            s = PdhAddEnglishCounter(_query, $@"\PhysicalDisk(*)\{name}", IntPtr.Zero, out var h);
            if (s == 0) _handles.Add((kind, h));
        }
        // Rate counters need two collections; prime the first one now.
        PdhCollectQueryData(_query);
    }

    /// <summary>Collects one sample. Returns per-disk samples plus the "_Total" sample (may be null).</summary>
    public (List<DiskSample> disks, DiskSample? total) Read()
    {
        var map = new Dictionary<string, DiskSample>();
        if (PdhCollectQueryData(_query) != 0) return ([], null);

        foreach (var (kind, handle) in _handles)
        {
            foreach (var (instance, value) in ReadArray(handle))
            {
                if (!map.TryGetValue(instance, out var d))
                {
                    int number = -1;
                    var first = instance.Split(' ')[0];
                    if (instance != "_Total" && !int.TryParse(first, out number)) continue;
                    d = new DiskSample { Instance = instance, Number = number };
                    map[instance] = d;
                }
                switch (kind)
                {
                    case Kind.Idle: d.IdlePercent = value; break;
                    case Kind.ReadBytes: d.ReadBytesPerSec = value; break;
                    case Kind.WriteBytes: d.WriteBytesPerSec = value; break;
                    case Kind.Reads: d.ReadsPerSec = value; break;
                    case Kind.Writes: d.WritesPerSec = value; break;
                    case Kind.SecPerTransfer: d.SecPerTransfer = value; break;
                    case Kind.Queue: d.QueueLength = value; break;
                }
            }
        }

        map.TryGetValue("_Total", out var total);
        var disks = map.Values.Where(d => d.Instance != "_Total").OrderBy(d => d.Number).ToList();
        return (disks, total);
    }

    static List<(string instance, double value)> ReadArray(IntPtr counter)
    {
        var result = new List<(string, double)>();
        uint size = 0;
        uint s = PdhGetFormattedCounterArray(counter, PDH_FMT_DOUBLE | PDH_FMT_NOCAP100, ref size, out _, IntPtr.Zero);
        if (s != PDH_MORE_DATA || size == 0) return result;

        IntPtr buf = Marshal.AllocHGlobal((int)size);
        try
        {
            s = PdhGetFormattedCounterArray(counter, PDH_FMT_DOUBLE | PDH_FMT_NOCAP100, ref size, out uint count, buf);
            if (s != 0) return result;
            // PDH_FMT_COUNTERVALUE_ITEM_W (x64): LPWSTR szName @0, DWORD CStatus @8, double @16, size 24
            const int itemSize = 24;
            for (int i = 0; i < count; i++)
            {
                IntPtr item = buf + i * itemSize;
                string name = Marshal.PtrToStringUni(Marshal.ReadIntPtr(item)) ?? "";
                uint status = (uint)Marshal.ReadInt32(item, 8);
                if (status != PDH_CSTATUS_VALID_DATA && status != PDH_CSTATUS_NEW_DATA) continue;
                double value = BitConverter.Int64BitsToDouble(Marshal.ReadInt64(item, 16));
                if (double.IsFinite(value)) result.Add((name, value));
            }
        }
        finally
        {
            Marshal.FreeHGlobal(buf);
        }
        return result;
    }

    public void Dispose()
    {
        if (_query != IntPtr.Zero)
        {
            PdhCloseQuery(_query);
            _query = IntPtr.Zero;
        }
    }
}
