namespace KeyEventLogger.Models;

/// <summary>
/// Klavye olayının türü.
/// </summary>
public enum KeyEventKind
{
    KeyDown,
    KeyUp,
    KeyPress
}

/// <summary>
/// Uygulama penceresi odaktayken yakalanan tek bir klavye olayını temsil eder.
/// </summary>
public sealed class KeyLogEntry
{
    public const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

    public KeyLogEntry(DateTime timestamp, KeyEventKind kind, string keyName, string modifiers, int code)
    {
        Timestamp = timestamp;
        Kind = kind;
        KeyName = keyName;
        Modifiers = modifiers;
        Code = code;
    }

    /// <summary>Olayın gerçekleştiği yerel tarih-saat.</summary>
    public DateTime Timestamp { get; }

    /// <summary>KeyDown, KeyUp veya KeyPress.</summary>
    public KeyEventKind Kind { get; }

    /// <summary>Tuşun okunabilir adı (ör. "A", "Enter", "Space") ya da KeyPress için karakter.</summary>
    public string KeyName { get; }

    /// <summary>Basılı olan değiştirici tuşlar (Ctrl, Shift, Alt) ya da "-".</summary>
    public string Modifiers { get; }

    /// <summary>KeyDown/KeyUp için sanal tuş kodu, KeyPress için karakter kodu.</summary>
    public int Code { get; }

    /// <summary>
    /// Kayıt satırı formatı: [zaman] | olay | tuş | değiştiriciler | kod
    /// </summary>
    public override string ToString() =>
        $"[{Timestamp.ToString(TimestampFormat)}] | {Kind,-8} | {KeyName,-12} | {Modifiers,-16} | {Code}";
}
