using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Kayıtları kullanıcının seçtiği yerel bir .txt dosyasına yazar.
/// Ağ üzerinden hiçbir veri gönderilmez.
/// </summary>
public static class LogFileWriter
{
    /// <summary>
    /// Kayıtları UTF-8 olarak dosyaya yazar. Hatalar çağırana iletilir
    /// (IOException, UnauthorizedAccessException vb.) ve formda yönetilir.
    /// </summary>
    public static void Save(string path, IEnumerable<KeyLogEntry> entries)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        using var writer = new StreamWriter(path, append: false, Encoding.UTF8);
        writer.WriteLine("# Key Event Logger - Eğitsel kayıt dosyası");
        writer.WriteLine($"# Oluşturulma: {DateTime.Now.ToString(KeyLogEntry.TimestampFormat)}");
        writer.WriteLine("# Format: [zaman] | olay | tuş | değiştiriciler | kod");
        writer.WriteLine();

        int count = 0;
        foreach (var entry in entries)
        {
            writer.WriteLine(entry.ToString());
            count++;
        }

        writer.WriteLine();
        writer.WriteLine($"# Toplam kayıt: {count}");
    }
}
