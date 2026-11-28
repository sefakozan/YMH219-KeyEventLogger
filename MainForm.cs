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

    /// <summary>Ekranda tarih/saat filtresi uygulanmış bir görünüm var mı?</summary>
    private bool _filterActive;

    public MainForm()
    {
        InitializeComponent();
        UpdateStatusUi();
        RefreshStats();

        // Filtre varsayılan olarak bugünün tamamını kapsar.
        dtFrom.Value = DateTime.Today;
        dtTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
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
        KeyEventRecord? record = _logger.Record(DescribeKey(e), eventType);
        if (record is null)
        {
            return; // Kayıt kapalı.
        }

        // Filtreli görünümdeyken yeni kayıtlar listeye eklenmez (arka planda kaydedilmeye devam eder).
        if (!_filterActive)
        {
            logBox.AppendText(record + Environment.NewLine);
        }
        if (eventType == "KeyDown")
        {
            RefreshStats();
        }
    }

    /// <summary>Basılan tuşu değiştirici tuşlarla (Ctrl/Shift/Alt) birlikte okunur hale getirir.</summary>
    private static string DescribeKey(KeyEventArgs e)
    {
        var parts = new List<string>();
        if (e.Control) parts.Add("Ctrl");
        if (e.Shift) parts.Add("Shift");
        if (e.Alt) parts.Add("Alt");

        // Değiştirici tuşların kendisi ayrıca listelenmesin.
        if (e.KeyCode is not (Keys.ControlKey or Keys.ShiftKey or Keys.Menu))
        {
            parts.Add(e.KeyCode.ToString());
        }

        return string.Join(" + ", parts);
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
        _filterActive = false;
        RefreshStats();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (_logger.TotalCount == 0)
        {
            MessageBox.Show("Kaydedilecek bir kayıt bulunmuyor.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _logger.SaveToFile(dialog.FileName);
            MessageBox.Show("Kayıtlar başarıyla kaydedildi.", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            // Dosya yazma hatası uygulamayı kapatmamalı; kullanıcıya bildirilmeli.
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // --- Tarih/saat aralığına göre filtreleme (isteğe bağlı geliştirme) ---

    private void btnFilter_Click(object sender, EventArgs e)
    {
        DateTime from = dtFrom.Value;
        DateTime to = dtTo.Value;
        if (from > to)
        {
            MessageBox.Show("Başlangıç zamanı bitiş zamanından sonra olamaz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        IReadOnlyList<KeyEventRecord> matches = _logger.Filter(from, to);
        _filterActive = true;

        logBox.Clear();
        logBox.AppendText($"--- Filtre: {from:dd.MM.yyyy HH:mm:ss} - {to:dd.MM.yyyy HH:mm:ss} " +
                          $"({matches.Count} kayıt) ---{Environment.NewLine}");
        foreach (KeyEventRecord record in matches)
        {
            logBox.AppendText(record + Environment.NewLine);
        }
    }

    private void btnShowAll_Click(object sender, EventArgs e)
    {
        _filterActive = false;
        logBox.Clear();
        foreach (KeyEventRecord record in _logger.Records)
        {
            logBox.AppendText(record + Environment.NewLine);
        }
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

    private void RefreshStats()
    {
        lblTotal.Text = $"Toplam tuş: {_logger.TotalCount}";

        lstStats.BeginUpdate();
        lstStats.Items.Clear();
        lstStats.Items.Add("En sık tuşlar:");
        foreach (KeyValuePair<string, int> pair in _logger.TopKeys(10))
        {
            lstStats.Items.Add($"{pair.Key,-14}{pair.Value}");
        }
        lstStats.EndUpdate();
    }
}
