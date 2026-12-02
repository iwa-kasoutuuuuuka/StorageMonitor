namespace StorageMonitor;

public static class Format
{
    public static string Rate(double bytesPerSec)
    {
        if (bytesPerSec < 1024) return "0 KB/s";
        double kb = bytesPerSec / 1024;
        if (kb < 1024) return $"{kb:0} KB/s";
        double mb = kb / 1024;
        if (mb < 100) return $"{mb:0.0} MB/s";
        if (mb < 1024) return $"{mb:0} MB/s";
        return $"{mb / 1024:0.00} GB/s";
    }

    public static string RateShort(double bytesPerSec)
    {
        double mb = bytesPerSec / 1024 / 1024;
        if (mb >= 1024) return $"{mb / 1024:0.#} GB/s";
        if (mb >= 1) return $"{mb:0.#} MB/s";
        return $"{bytesPerSec / 1024:0} KB/s";
    }

    public static string Size(double bytes)
    {
        double gb = bytes / 1024 / 1024 / 1024;
        if (gb >= 1024) return $"{gb / 1024:0.00} TB";
        if (gb >= 100) return $"{gb:0} GB";
        return $"{gb:0.0} GB";
    }

    public static string Ms(double seconds)
    {
        double ms = seconds * 1000;
        return ms < 10 ? $"{ms:0.0} ms" : $"{ms:0} ms";
    }
}
