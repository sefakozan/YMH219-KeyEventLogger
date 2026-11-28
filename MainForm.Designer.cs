namespace YMH219_KeyEventLogger;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.RichTextBox logBox;
    private System.Windows.Forms.GroupBox groupStats;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.ListBox lstStats;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Label lblFrom;
    private System.Windows.Forms.DateTimePicker dtFrom;
    private System.Windows.Forms.Label lblTo;
    private System.Windows.Forms.DateTimePicker dtTo;
    private System.Windows.Forms.Button btnFilter;
    private System.Windows.Forms.Button btnShowAll;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblStatus = new System.Windows.Forms.Label();
        this.logBox = new System.Windows.Forms.RichTextBox();
        this.groupStats = new System.Windows.Forms.GroupBox();
        this.lblTotal = new System.Windows.Forms.Label();
        this.lstStats = new System.Windows.Forms.ListBox();
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.btnClear = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        this.lblFrom = new System.Windows.Forms.Label();
        this.dtFrom = new System.Windows.Forms.DateTimePicker();
        this.lblTo = new System.Windows.Forms.Label();
        this.dtTo = new System.Windows.Forms.DateTimePicker();
        this.btnFilter = new System.Windows.Forms.Button();
        this.btnShowAll = new System.Windows.Forms.Button();
        this.groupStats.SuspendLayout();
        this.SuspendLayout();
        //
        // lblStatus
        //
        this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;
        this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblStatus.Location = new System.Drawing.Point(12, 10);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(736, 30);
        this.lblStatus.TabIndex = 0;
        this.lblStatus.Text = "KAYIT: DURDURULDU";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // logBox
        //
        this.logBox.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;
        this.logBox.Font = new System.Drawing.Font("Consolas", 10F);
        this.logBox.Location = new System.Drawing.Point(12, 48);
        this.logBox.Name = "logBox";
        this.logBox.ReadOnly = true;
        this.logBox.Size = new System.Drawing.Size(520, 440);
        this.logBox.TabIndex = 1;
        this.logBox.TabStop = false;
        this.logBox.Text = "";
        //
        // groupStats
        //
        this.groupStats.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Right;
        this.groupStats.Controls.Add(this.lblTotal);
        this.groupStats.Controls.Add(this.lstStats);
        this.groupStats.Location = new System.Drawing.Point(544, 48);
        this.groupStats.Name = "groupStats";
        this.groupStats.Size = new System.Drawing.Size(204, 440);
        this.groupStats.TabIndex = 2;
        this.groupStats.TabStop = false;
        this.groupStats.Text = "İstatistik";
        //
        // lblTotal
        //
        this.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblTotal.Location = new System.Drawing.Point(12, 24);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Size = new System.Drawing.Size(180, 22);
        this.lblTotal.TabIndex = 0;
        this.lblTotal.Text = "Toplam tuş: 0";
        //
        // lstStats
        //
        this.lstStats.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;
        this.lstStats.Font = new System.Drawing.Font("Consolas", 9.75F);
        this.lstStats.FormattingEnabled = true;
        this.lstStats.IntegralHeight = false;
        this.lstStats.ItemHeight = 16;
        this.lstStats.Location = new System.Drawing.Point(12, 52);
        this.lstStats.Name = "lstStats";
        this.lstStats.Size = new System.Drawing.Size(180, 376);
        this.lstStats.TabIndex = 1;
        this.lstStats.TabStop = false;
        //
        // btnStart
        //
        this.btnStart.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.btnStart.Location = new System.Drawing.Point(12, 538);
        this.btnStart.Name = "btnStart";
        this.btnStart.Size = new System.Drawing.Size(110, 30);
        this.btnStart.TabIndex = 3;
        this.btnStart.Text = "Başlat";
        this.btnStart.UseVisualStyleBackColor = true;
        this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
        //
        // btnStop
        //
        this.btnStop.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.btnStop.Enabled = false;
        this.btnStop.Location = new System.Drawing.Point(128, 538);
        this.btnStop.Name = "btnStop";
        this.btnStop.Size = new System.Drawing.Size(110, 30);
        this.btnStop.TabIndex = 4;
        this.btnStop.Text = "Durdur";
        this.btnStop.UseVisualStyleBackColor = true;
        this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
        //
        // btnClear
        //
        this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.btnClear.Location = new System.Drawing.Point(244, 538);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(110, 30);
        this.btnClear.TabIndex = 5;
        this.btnClear.Text = "Temizle";
        this.btnClear.UseVisualStyleBackColor = true;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        //
        // btnSave
        //
        this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Right;
        this.btnSave.Location = new System.Drawing.Point(638, 538);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(110, 30);
        this.btnSave.TabIndex = 6;
        this.btnSave.Text = ".txt Kaydet";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        //
        // lblFrom
        //
        this.lblFrom.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.lblFrom.Location = new System.Drawing.Point(12, 504);
        this.lblFrom.Name = "lblFrom";
        this.lblFrom.Size = new System.Drawing.Size(62, 20);
        this.lblFrom.TabIndex = 7;
        this.lblFrom.Text = "Başlangıç:";
        //
        // dtFrom
        //
        this.dtFrom.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.dtFrom.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtFrom.Location = new System.Drawing.Point(76, 500);
        this.dtFrom.Name = "dtFrom";
        this.dtFrom.ShowUpDown = true;
        this.dtFrom.Size = new System.Drawing.Size(160, 23);
        this.dtFrom.TabIndex = 8;
        //
        // lblTo
        //
        this.lblTo.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.lblTo.Location = new System.Drawing.Point(246, 504);
        this.lblTo.Name = "lblTo";
        this.lblTo.Size = new System.Drawing.Size(40, 20);
        this.lblTo.TabIndex = 9;
        this.lblTo.Text = "Bitiş:";
        //
        // dtTo
        //
        this.dtTo.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.dtTo.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtTo.Location = new System.Drawing.Point(288, 500);
        this.dtTo.Name = "dtTo";
        this.dtTo.ShowUpDown = true;
        this.dtTo.Size = new System.Drawing.Size(160, 23);
        this.dtTo.TabIndex = 10;
        //
        // btnFilter
        //
        this.btnFilter.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.btnFilter.Location = new System.Drawing.Point(458, 498);
        this.btnFilter.Name = "btnFilter";
        this.btnFilter.Size = new System.Drawing.Size(80, 27);
        this.btnFilter.TabIndex = 11;
        this.btnFilter.Text = "Filtrele";
        this.btnFilter.UseVisualStyleBackColor = true;
        this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
        //
        // btnShowAll
        //
        this.btnShowAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.btnShowAll.Location = new System.Drawing.Point(544, 498);
        this.btnShowAll.Name = "btnShowAll";
        this.btnShowAll.Size = new System.Drawing.Size(110, 27);
        this.btnShowAll.TabIndex = 12;
        this.btnShowAll.Text = "Tümünü Göster";
        this.btnShowAll.UseVisualStyleBackColor = true;
        this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(760, 580);
        this.Controls.Add(this.btnShowAll);
        this.Controls.Add(this.btnFilter);
        this.Controls.Add(this.dtTo);
        this.Controls.Add(this.lblTo);
        this.Controls.Add(this.dtFrom);
        this.Controls.Add(this.lblFrom);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnClear);
        this.Controls.Add(this.btnStop);
        this.Controls.Add(this.btnStart);
        this.Controls.Add(this.groupStats);
        this.Controls.Add(this.logBox);
        this.Controls.Add(this.lblStatus);
        this.KeyPreview = true;
        this.MinimumSize = new System.Drawing.Size(680, 440);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · Key Event Logger";
        this.groupStats.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
