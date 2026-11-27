using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Kayıt durumunu (başlat/durdur) ve yakalanan olayları bellekte tutar.
/// Olaylar yalnızca bu uygulamanın formundan gelir; global hook kullanılmaz.
/// </summary>
public sealed class KeyLogSession
{
    private readonly List<KeyLogEntry> _entries = new();

    /// <summary>Kayıt açıkken true.</summary>
    public bool IsRecording { get; private set; }

    /// <summary>Kaydın en son başlatıldığı an.</summary>
    public DateTime? StartedAt { get; private set; }

    public IReadOnlyList<KeyLogEntry> Entries => _entries;

    /// <summary>Kayıt durumu değiştiğinde tetiklenir.</summary>
    public event EventHandler? RecordingStateChanged;

    public void Start()
    {
        if (IsRecording) return;
        IsRecording = true;
        StartedAt = DateTime.Now;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        if (!IsRecording) return;
        IsRecording = false;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Kayıt açıksa olayı ekler ve true döner; kapalıysa hiçbir şey yapmaz.
    /// </summary>
    public bool TryAdd(KeyLogEntry entry)
    {
        if (!IsRecording) return false;
        _entries.Add(entry);
        return true;
    }

    public void Clear() => _entries.Clear();

    /// <summary>Verilen tarih-saat aralığındaki kayıtları döndürür (uçlar dahil).</summary>
    public IEnumerable<KeyLogEntry> Filter(DateTime from, DateTime to) =>
        _entries.Where(e => e.Timestamp >= from && e.Timestamp <= to);

    /// <summary>Toplam tuş basımı sayısı (yalnızca KeyDown olayları sayılır).</summary>
    public int TotalKeyPresses => _entries.Count(e => e.Kind == KeyEventKind.KeyDown);

    /// <summary>En sık basılan tuşlar (KeyDown olaylarına göre).</summary>
    public IEnumerable<(string Key, int Count)> TopKeys(int count) =>
        _entries
            .Where(e => e.Kind == KeyEventKind.KeyDown)
            .GroupBy(e => e.KeyName)
            .Select(g => (Key: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Key)
            .Take(count);
}
