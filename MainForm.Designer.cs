namespace YMH219_KeyEventLogger;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.RichTextBox logBox;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnSave;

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
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.btnClear = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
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
        this.logBox.Size = new System.Drawing.Size(736, 440);
        this.logBox.TabIndex = 1;
        this.logBox.TabStop = false;
        this.logBox.Text = "";
        //
        // btnStart
        //
        this.btnStart.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left;
        this.btnStart.Location = new System.Drawing.Point(12, 500);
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
        this.btnStop.Location = new System.Drawing.Point(128, 500);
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
        this.btnClear.Location = new System.Drawing.Point(244, 500);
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
        this.btnSave.Location = new System.Drawing.Point(638, 500);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(110, 30);
        this.btnSave.TabIndex = 6;
        this.btnSave.Text = ".txt Kaydet";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(760, 542);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnClear);
        this.Controls.Add(this.btnStop);
        this.Controls.Add(this.btnStart);
        this.Controls.Add(this.logBox);
        this.Controls.Add(this.lblStatus);
        this.KeyPreview = true;
        this.MinimumSize = new System.Drawing.Size(640, 400);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · Key Event Logger";
        this.ResumeLayout(false);
    }
}
