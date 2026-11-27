namespace KeyEventLogger;

partial class MainForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        chkKeyPress = new CheckBox();
        chkKeyUp = new CheckBox();
        chkKeyDown = new CheckBox();
        lblStatus = new Label();
        btnSave = new Button();
        btnClear = new Button();
        btnStop = new Button();
        btnStart = new Button();
        pnlRight = new Panel();
        grpFilter = new GroupBox();
        lblFilterState = new Label();
        btnResetFilter = new Button();
        btnFilter = new Button();
        dtpTo = new DateTimePicker();
        lblTo = new Label();
        dtpFrom = new DateTimePicker();
        lblFrom = new Label();
        grpStats = new GroupBox();
        lstTopKeys = new ListBox();
        lblTopKeys = new Label();
        lblTotal = new Label();
        lvLog = new ListView();
        colTime = new ColumnHeader();
        colKind = new ColumnHeader();
        colKey = new ColumnHeader();
        colModifiers = new ColumnHeader();
        colCode = new ColumnHeader();
        statusStrip = new StatusStrip();
        lblInfo = new ToolStripStatusLabel();
        lblCount = new ToolStripStatusLabel();
        pnlTop.SuspendLayout();
        pnlRight.SuspendLayout();
        grpFilter.SuspendLayout();
        grpStats.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlTop
        //
        pnlTop.Controls.Add(chkKeyPress);
        pnlTop.Controls.Add(chkKeyUp);
        pnlTop.Controls.Add(chkKeyDown);
        pnlTop.Controls.Add(lblStatus);
        pnlTop.Controls.Add(btnSave);
        pnlTop.Controls.Add(btnClear);
        pnlTop.Controls.Add(btnStop);
        pnlTop.Controls.Add(btnStart);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(8);
        pnlTop.Size = new Size(984, 64);
        pnlTop.TabIndex = 0;
        //
        // btnStart
        //
        btnStart.Location = new Point(12, 14);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(96, 36);
        btnStart.TabStop = false;
        btnStart.Text = "▶ Başlat";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;
        //
        // btnStop
        //
        btnStop.Enabled = false;
        btnStop.Location = new Point(114, 14);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(96, 36);
        btnStop.TabStop = false;
        btnStop.Text = "■ Durdur";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(216, 14);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(96, 36);
        btnClear.TabStop = false;
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // btnSave
        //
        btnSave.Location = new Point(318, 14);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 36);
        btnSave.TabStop = false;
        btnSave.Text = "Kaydet (.txt)";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        //
        // lblStatus
        //
        lblStatus.BackColor = Color.DimGray;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.White;
        lblStatus.Location = new Point(446, 14);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(190, 36);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "■ KAYIT KAPALI";
        lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        //
        // chkKeyDown
        //
        chkKeyDown.AutoSize = true;
        chkKeyDown.Checked = true;
        chkKeyDown.CheckState = CheckState.Checked;
        chkKeyDown.Location = new Point(656, 22);
        chkKeyDown.Name = "chkKeyDown";
        chkKeyDown.Size = new Size(80, 19);
        chkKeyDown.TabStop = false;
        chkKeyDown.Text = "KeyDown";
        chkKeyDown.UseVisualStyleBackColor = true;
        chkKeyDown.CheckedChanged += EventFilter_CheckedChanged;
        //
        // chkKeyUp
        //
        chkKeyUp.AutoSize = true;
        chkKeyUp.Checked = true;
        chkKeyUp.CheckState = CheckState.Checked;
        chkKeyUp.Location = new Point(746, 22);
        chkKeyUp.Name = "chkKeyUp";
        chkKeyUp.Size = new Size(64, 19);
        chkKeyUp.TabStop = false;
        chkKeyUp.Text = "KeyUp";
        chkKeyUp.UseVisualStyleBackColor = true;
        chkKeyUp.CheckedChanged += EventFilter_CheckedChanged;
        //
        // chkKeyPress
        //
        chkKeyPress.AutoSize = true;
        chkKeyPress.Location = new Point(820, 22);
        chkKeyPress.Name = "chkKeyPress";
        chkKeyPress.Size = new Size(74, 19);
        chkKeyPress.TabStop = false;
        chkKeyPress.Text = "KeyPress";
        chkKeyPress.UseVisualStyleBackColor = true;
        chkKeyPress.CheckedChanged += EventFilter_CheckedChanged;
        //
        // pnlRight
        //
        pnlRight.Controls.Add(grpFilter);
        pnlRight.Controls.Add(grpStats);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Location = new Point(714, 64);
        pnlRight.Name = "pnlRight";
        pnlRight.Padding = new Padding(6);
        pnlRight.Size = new Size(270, 475);
        pnlRight.TabIndex = 2;
        //
        // grpStats
        //
        grpStats.Controls.Add(lstTopKeys);
        grpStats.Controls.Add(lblTopKeys);
        grpStats.Controls.Add(lblTotal);
        grpStats.Dock = DockStyle.Fill;
        grpStats.Location = new Point(6, 6);
        grpStats.Name = "grpStats";
        grpStats.Size = new Size(258, 263);
        grpStats.TabIndex = 0;
        grpStats.TabStop = false;
        grpStats.Text = "İstatistik";
        //
        // lblTotal
        //
        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblTotal.Location = new Point(10, 24);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(126, 17);
        lblTotal.TabIndex = 0;
        lblTotal.Text = "Toplam tuş sayısı: 0";
        //
        // lblTopKeys
        //
        lblTopKeys.AutoSize = true;
        lblTopKeys.Location = new Point(10, 50);
        lblTopKeys.Name = "lblTopKeys";
        lblTopKeys.Size = new Size(150, 15);
        lblTopKeys.TabIndex = 1;
        lblTopKeys.Text = "En sık kullanılan tuşlar (5):";
        //
        // lstTopKeys
        //
        lstTopKeys.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstTopKeys.Font = new Font("Consolas", 9.75F);
        lstTopKeys.IntegralHeight = false;
        lstTopKeys.Location = new Point(10, 70);
        lstTopKeys.Name = "lstTopKeys";
        lstTopKeys.Size = new Size(238, 183);
        lstTopKeys.TabIndex = 2;
        //
        // grpFilter
        //
        grpFilter.Controls.Add(lblFilterState);
        grpFilter.Controls.Add(btnResetFilter);
        grpFilter.Controls.Add(btnFilter);
        grpFilter.Controls.Add(dtpTo);
        grpFilter.Controls.Add(lblTo);
        grpFilter.Controls.Add(dtpFrom);
        grpFilter.Controls.Add(lblFrom);
        grpFilter.Dock = DockStyle.Bottom;
        grpFilter.Location = new Point(6, 269);
        grpFilter.Name = "grpFilter";
        grpFilter.Size = new Size(258, 200);
        grpFilter.TabIndex = 1;
        grpFilter.TabStop = false;
        grpFilter.Text = "Tarih/Saat Filtresi";
        //
        // lblFrom
        //
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(10, 26);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(64, 15);
        lblFrom.TabIndex = 0;
        lblFrom.Text = "Başlangıç:";
        //
        // dtpFrom
        //
        dtpFrom.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpFrom.Format = DateTimePickerFormat.Custom;
        dtpFrom.Location = new Point(10, 44);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.ShowUpDown = true;
        dtpFrom.Size = new Size(238, 23);
        dtpFrom.TabIndex = 1;
        //
        // lblTo
        //
        lblTo.AutoSize = true;
        lblTo.Location = new Point(10, 74);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(30, 15);
        lblTo.TabIndex = 2;
        lblTo.Text = "Bitiş:";
        //
        // dtpTo
        //
        dtpTo.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpTo.Format = DateTimePickerFormat.Custom;
        dtpTo.Location = new Point(10, 92);
        dtpTo.Name = "dtpTo";
        dtpTo.ShowUpDown = true;
        dtpTo.Size = new Size(238, 23);
        dtpTo.TabIndex = 3;
        //
        // btnFilter
        //
        btnFilter.Location = new Point(10, 126);
        btnFilter.Name = "btnFilter";
        btnFilter.Size = new Size(116, 30);
        btnFilter.TabStop = false;
        btnFilter.Text = "Filtrele";
        btnFilter.UseVisualStyleBackColor = true;
        btnFilter.Click += btnFilter_Click;
        //
        // btnResetFilter
        //
        btnResetFilter.Location = new Point(132, 126);
        btnResetFilter.Name = "btnResetFilter";
        btnResetFilter.Size = new Size(116, 30);
        btnResetFilter.TabStop = false;
        btnResetFilter.Text = "Tümünü Göster";
        btnResetFilter.UseVisualStyleBackColor = true;
        btnResetFilter.Click += btnResetFilter_Click;
        //
        // lblFilterState
        //
        lblFilterState.ForeColor = Color.DimGray;
        lblFilterState.Location = new Point(10, 162);
        lblFilterState.Name = "lblFilterState";
        lblFilterState.Size = new Size(238, 30);
        lblFilterState.TabIndex = 6;
        lblFilterState.Text = "Filtre kapalı: tüm kayıtlar gösteriliyor.";
        //
        // lvLog
        //
        lvLog.Columns.AddRange(new ColumnHeader[] { colTime, colKind, colKey, colModifiers, colCode });
        lvLog.Dock = DockStyle.Fill;
        lvLog.Font = new Font("Consolas", 9.75F);
        lvLog.FullRowSelect = true;
        lvLog.GridLines = true;
        lvLog.Location = new Point(0, 64);
        lvLog.Name = "lvLog";
        lvLog.Size = new Size(714, 475);
        lvLog.TabIndex = 1;
        lvLog.UseCompatibleStateImageBehavior = false;
        lvLog.View = View.Details;
        //
        // colTime
        //
        colTime.Text = "Zaman";
        colTime.Width = 240;
        //
        // colKind
        //
        colKind.Text = "Olay";
        colKind.Width = 90;
        //
        // colKey
        //
        colKey.Text = "Tuş";
        colKey.Width = 140;
        //
        // colModifiers
        //
        colModifiers.Text = "Değiştiriciler";
        colModifiers.Width = 140;
        //
        // colCode
        //
        colCode.Text = "Kod";
        colCode.Width = 80;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblInfo, lblCount });
        statusStrip.Location = new Point(0, 539);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(984, 22);
        statusStrip.TabIndex = 3;
        //
        // lblInfo
        //
        lblInfo.Name = "lblInfo";
        lblInfo.Size = new Size(869, 17);
        lblInfo.Spring = true;
        lblInfo.Text = "Olaylar yalnızca bu pencere odaktayken yakalanır. Global hook, arka plan çalışması veya ağ gönderimi yoktur.";
        lblInfo.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblCount
        //
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(100, 17);
        lblCount.Text = "Gösterilen: 0 / 0";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 561);
        Controls.Add(lvLog);
        Controls.Add(pnlRight);
        Controls.Add(pnlTop);
        Controls.Add(statusStrip);
        KeyPreview = true;
        MinimumSize = new Size(900, 500);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Key Event Logger (Eğitsel)";
        Shown += MainForm_Shown;
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        KeyPress += MainForm_KeyPress;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlRight.ResumeLayout(false);
        grpFilter.ResumeLayout(false);
        grpFilter.PerformLayout();
        grpStats.ResumeLayout(false);
        grpStats.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlTop;
    private Button btnStart;
    private Button btnStop;
    private Button btnClear;
    private Button btnSave;
    private Label lblStatus;
    private CheckBox chkKeyDown;
    private CheckBox chkKeyUp;
    private CheckBox chkKeyPress;
    private Panel pnlRight;
    private GroupBox grpStats;
    private Label lblTotal;
    private Label lblTopKeys;
    private ListBox lstTopKeys;
    private GroupBox grpFilter;
    private Label lblFrom;
    private DateTimePicker dtpFrom;
    private Label lblTo;
    private DateTimePicker dtpTo;
    private Button btnFilter;
    private Button btnResetFilter;
    private Label lblFilterState;
    private ListView lvLog;
    private ColumnHeader colTime;
    private ColumnHeader colKind;
    private ColumnHeader colKey;
    private ColumnHeader colModifiers;
    private ColumnHeader colCode;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblInfo;
    private ToolStripStatusLabel lblCount;
}
