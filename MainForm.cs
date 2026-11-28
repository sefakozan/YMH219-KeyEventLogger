using System.Drawing;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger;

/// <summary>
/// Eğitsel Key Event Logger ana formu.
///
/// GÜVENLİK SINIRI: Bu uygulama gerçek bir sistem keylogger'ı DEĞİLDİR.
/// Yalnızca kendi penceresi odaktayken (KeyPreview) tuş olaylarını yakalar.
/// Global klavye kancası, arka plan/gizli çalışma, otomatik başlatma,
/// parola yakalama veya kayıtları ağ üzerinden gönderme YAPILMAZ.
/// </summary>
public partial class MainForm : Form
{
    private readonly KeyLogger _logger = new();

    public MainForm()
    {
        InitializeComponent();
        UpdateStatusUi();
    }

    // --- Klavye olayları (yalnızca form odaktayken tetiklenir) ---

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        LogKeyEvent(e, "KeyDown");
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        LogKeyEvent(e, "KeyUp");
    }

    private void LogKeyEvent(KeyEventArgs e, string eventType)
    {
        KeyEventRecord? record = _logger.Record(e.KeyCode.ToString(), eventType);
        if (record is null)
        {
            return; // Kayıt kapalı.
        }

        logBox.AppendText(record + Environment.NewLine);
    }

    // --- Buton olayları ---

    private void btnStart_Click(object sender, EventArgs e)
    {
        _logger.Start();
        UpdateStatusUi();
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        _logger.Stop();
        UpdateStatusUi();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        _logger.Clear();
        logBox.Clear();
    }

    // --- Arayüz güncellemeleri ---

    private void UpdateStatusUi()
    {
        if (_logger.IsRecording)
        {
            lblStatus.Text = "● KAYIT: AKTİF";
            lblStatus.BackColor = Color.FromArgb(46, 125, 50);
            lblStatus.ForeColor = Color.White;
        }
        else
        {
            lblStatus.Text = "KAYIT: DURDURULDU";
            lblStatus.BackColor = Color.FromArgb(198, 40, 40);
            lblStatus.ForeColor = Color.White;
        }

        btnStart.Enabled = !_logger.IsRecording;
        btnStop.Enabled = _logger.IsRecording;
    }
}
