namespace KeyEventLogger.Services;

/// <summary>
/// Tuş kodlarını ve karakterleri okunabilir metne çevirir.
/// </summary>
public static class KeyNameFormatter
{
    public static string FromKeyCode(Keys keyCode) => keyCode switch
    {
        >= Keys.D0 and <= Keys.D9 => ((char)('0' + (keyCode - Keys.D0))).ToString(),
        >= Keys.NumPad0 and <= Keys.NumPad9 => $"Num {(int)(keyCode - Keys.NumPad0)}",
        Keys.Return => "Enter",
        Keys.Back => "Backspace",
        Keys.Escape => "Esc",
        Keys.Space => "Space",
        Keys.ControlKey => "Ctrl",
        Keys.ShiftKey => "Shift",
        Keys.Menu => "Alt",
        Keys.Capital => "CapsLock",
        Keys.Prior => "PageUp",
        Keys.Next => "PageDown",
        Keys.LWin or Keys.RWin => "Win",
        _ => keyCode.ToString()
    };

    public static string FromChar(char c) =>
        char.IsControl(c) ? $"(0x{(int)c:X2})"
        : c == ' ' ? "' '"
        : $"'{c}'";

    public static string FormatModifiers(Keys modifiers)
    {
        var parts = new List<string>(3);
        if (modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        if (modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        return parts.Count == 0 ? "-" : string.Join("+", parts);
    }
}
