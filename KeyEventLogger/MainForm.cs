using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger;

/// <summary>
/// Ana form. Klavye olaylarını yalnızca bu form odaktayken (KeyPreview ile) yakalar.
/// </summary>
public partial class MainForm : Form
{
    private const int TopKeyCount = 5;

    private readonly KeyLogSession _session = new();

    // Tarih/saat filtresi açıkken gösterilen aralık
    private bool _filterActive;
    private DateTime _filterFrom;
    private DateTime _filterTo;

    public MainForm()
    {
        InitializeComponent();
        _session.RecordingStateChanged += (_, _) => UpdateRecordingIndicator();

        var now = DateTime.Now;
        dtpFrom.Value = now.Date;
        dtpTo.Value = now.Date.AddDays(1).AddSeconds(-1);

        UpdateRecordingIndicator();
        UpdateStatistics();
        UpdateCountLabel();
    }

    private void MainForm_Shown(object? sender, EventArgs e) => lvLog.Focus();

    #region Klavye olayları

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (chkKeyDown.Checked)
            Record(KeyEventKind.KeyDown, KeyNameFormatter.FromKeyCode(e.KeyCode),
                   KeyNameFormatter.FormatModifiers(e.Modifiers), (int)e.KeyCode);
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (chkKeyUp.Checked)
            Record(KeyEventKind.KeyUp, KeyNameFormatter.FromKeyCode(e.KeyCode),
                   KeyNameFormatter.FormatModifiers(e.Modifiers), (int)e.KeyCode);
    }

    private void MainForm_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (chkKeyPress.Checked)
            Record(KeyEventKind.KeyPress, KeyNameFormatter.FromChar(e.KeyChar),
                   KeyNameFormatter.FormatModifiers(ModifierKeys), e.KeyChar);
    }

    /// <summary>
    /// Tab ve ok tuşları gibi gezinme tuşları WinForms tarafından "dialog key" olarak
    /// işlenir ve KeyDown olayı hiç oluşmaz. Bu tuşları da listeye düşürmek için burada
    /// yakalıyoruz. base true dönerse KeyDown tetiklenmeyeceği için çift kayıt olmaz.
    /// </summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        bool handled = base.ProcessDialogKey(keyData);
        if (handled && chkKeyDown.Checked)
        {
            Keys keyCode = keyData & Keys.KeyCode;
            Keys modifiers = keyData & Keys.Modifiers;
            Record(KeyEventKind.KeyDown, KeyNameFormatter.FromKeyCode(keyCode),
                   KeyNameFormatter.FormatModifiers(modifiers), (int)keyCode);
        }
        return handled;
    }

    private void Record(KeyEventKind kind, string keyName, string modifiers, int code)
    {
        var entry = new KeyLogEntry(DateTime.Now, kind, keyName, modifiers, code);
        if (!_session.TryAdd(entry))
            return; // Kayıt kapalı: olay yok sayılır.

        if (!_filterActive || IsInFilterRange(entry))
        {
            var item = CreateListItem(entry);
            lvLog.Items.Add(item);
            item.EnsureVisible();
        }

        UpdateStatistics();
        UpdateCountLabel();
    }

    #endregion

    #region Butonlar

    private void btnStart_Click(object? sender, EventArgs e)
    {
        _session.Start();
        lvLog.Focus();
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        _session.Stop();
        lvLog.Focus();
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        if (_session.Entries.Count > 0)
        {
            var answer = MessageBox.Show(this,
                $"Ekrandaki {_session.Entries.Count} kayıt silinsin mi?",
                "Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                lvLog.Focus();
                return;
            }
        }

        _session.Clear();
        lvLog.Items.Clear();
        UpdateStatistics();
        UpdateCountLabel();
        lvLog.Focus();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var entries = GetVisibleEntries().ToList();
        if (entries.Count == 0)
        {
            MessageBox.Show(this, "Kaydedilecek kayıt bulunmuyor.", "Kaydet",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            lvLog.Focus();
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Kayıtları .txt olarak kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            AddExtension = true,
            FileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            lvLog.Focus();
            return;
        }

        try
        {
            LogFileWriter.Save(dialog.FileName, entries);
            MessageBox.Show(this,
                $"{entries.Count} kayıt kaydedildi:\n{dialog.FileName}",
                "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (UnauthorizedAccessException)
        {
            ShowError("Bu konuma yazma izniniz yok. Lütfen başka bir klasör seçin.");
        }
        catch (IOException ex)
        {
            ShowError($"Dosya yazılırken bir G/Ç hatası oluştu:\n{ex.Message}");
        }
        catch (Exception ex)
        {
            ShowError($"Beklenmeyen bir hata oluştu:\n{ex.Message}");
        }

        lvLog.Focus();
    }

    private void btnFilter_Click(object? sender, EventArgs e)
    {
        if (dtpFrom.Value > dtpTo.Value)
        {
            ShowError("Başlangıç zamanı bitiş zamanından sonra olamaz.");
            return;
        }

        _filterActive = true;
        // DateTimePicker saniye hassasiyetinde; bitiş saniyesinin tamamını dahil et.
        _filterFrom = TruncateToSecond(dtpFrom.Value);
        _filterTo = TruncateToSecond(dtpTo.Value).AddSeconds(1).AddTicks(-1);
        lblFilterState.Text = $"Filtre açık: {_filterFrom:dd.MM HH:mm:ss} – {_filterTo:dd.MM HH:mm:ss}";
        lblFilterState.ForeColor = Color.DarkGreen;
        RebuildList();
        lvLog.Focus();
    }

    private void btnResetFilter_Click(object? sender, EventArgs e)
    {
        _filterActive = false;
        lblFilterState.Text = "Filtre kapalı: tüm kayıtlar gösteriliyor.";
        lblFilterState.ForeColor = Color.DimGray;
        RebuildList();
        lvLog.Focus();
    }

    private void EventFilter_CheckedChanged(object? sender, EventArgs e) => lvLog.Focus();

    #endregion

    #region Yardımcılar

    private IEnumerable<KeyLogEntry> GetVisibleEntries() =>
        _filterActive ? _session.Filter(_filterFrom, _filterTo) : _session.Entries;

    private bool IsInFilterRange(KeyLogEntry entry) =>
        entry.Timestamp >= _filterFrom && entry.Timestamp <= _filterTo;

    private static DateTime TruncateToSecond(DateTime value) =>
        new(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second, value.Kind);

    private void RebuildList()
    {
        lvLog.BeginUpdate();
        try
        {
            lvLog.Items.Clear();
            foreach (var entry in GetVisibleEntries())
                lvLog.Items.Add(CreateListItem(entry));
        }
        finally
        {
            lvLog.EndUpdate();
        }

        if (lvLog.Items.Count > 0)
            lvLog.Items[^1].EnsureVisible();
        UpdateCountLabel();
    }

    private static ListViewItem CreateListItem(KeyLogEntry entry)
    {
        var item = new ListViewItem(entry.Timestamp.ToString(KeyLogEntry.TimestampFormat));
        item.SubItems.Add(entry.Kind.ToString());
        item.SubItems.Add(entry.KeyName);
        item.SubItems.Add(entry.Modifiers);
        item.SubItems.Add(entry.Code.ToString());
        item.ForeColor = entry.Kind switch
        {
            KeyEventKind.KeyDown => Color.DarkBlue,
            KeyEventKind.KeyUp => Color.DarkSlateGray,
            _ => Color.DarkGreen
        };
        return item;
    }

    private void UpdateRecordingIndicator()
    {
        bool recording = _session.IsRecording;
        lblStatus.Text = recording ? "● KAYIT AÇIK" : "■ KAYIT KAPALI";
        lblStatus.BackColor = recording ? Color.ForestGreen : Color.DimGray;
        btnStart.Enabled = !recording;
        btnStop.Enabled = recording;
        Text = recording
            ? "Key Event Logger (Eğitsel) — Kayıt açık"
            : "Key Event Logger (Eğitsel) — Kayıt kapalı";
    }

    private void UpdateStatistics()
    {
        lblTotal.Text = $"Toplam tuş sayısı: {_session.TotalKeyPresses}";
        lstTopKeys.BeginUpdate();
        lstTopKeys.Items.Clear();
        int rank = 1;
        foreach (var (key, count) in _session.TopKeys(TopKeyCount))
            lstTopKeys.Items.Add($"{rank++}. {key,-12} {count,5}");
        lstTopKeys.EndUpdate();
    }

    private void UpdateCountLabel() =>
        lblCount.Text = $"Gösterilen: {lvLog.Items.Count} / {_session.Entries.Count}";

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

    #endregion
}
