using System.Text;

namespace YMH219_KeyEventLogger;

/// <summary>
/// Klavye olaylarının kaydını, sayaçlarını ve istatistiğini tutan nesne tabanlı çekirdek.
/// Arayüzden bağımsızdır; yalnızca form aktifken çağrılır (bkz. MainForm).
/// </summary>
public class KeyLogger
{
    private readonly List<KeyEventRecord> _records = new();
    private readonly Dictionary<string, int> _frequency = new();

    /// <summary>Kayıt aktif mi?</summary>
    public bool IsRecording { get; private set; }

    /// <summary>Şimdiye kadar kaydedilen toplam olay sayısı.</summary>
    public int TotalCount => _records.Count;

    /// <summary>Kayıtların salt-okunur görünümü.</summary>
    public IReadOnlyList<KeyEventRecord> Records => _records;

    public void Start() => IsRecording = true;
    public void Stop() => IsRecording = false;

    /// <summary>
    /// Bir klavye olayını kaydeder. Kayıt kapalıysa hiçbir şey yapmaz
    /// ve <c>null</c> döner.
    /// </summary>
    public KeyEventRecord? Record(string keyName, string eventType)
    {
        if (!IsRecording)
        {
            return null;
        }

        var record = new KeyEventRecord(DateTime.Now, keyName, eventType);
        _records.Add(record);

        // İstatistik yalnızca tuşa basma (KeyDown) olaylarından üretilir.
        if (eventType == "KeyDown")
        {
            _frequency[keyName] = _frequency.GetValueOrDefault(keyName) + 1;
        }
        return record;
    }

    /// <summary>En sık basılan ilk <paramref name="count"/> tuşu döndürür.</summary>
    public IEnumerable<KeyValuePair<string, int>> TopKeys(int count) =>
        _frequency.OrderByDescending(p => p.Value).Take(count);

    /// <summary>
    /// Belirtilen tarih/saat aralığındaki (uçlar dahil) kayıtları döndürür
    /// (isteğe bağlı geliştirme).
    /// </summary>
    public IReadOnlyList<KeyEventRecord> Filter(DateTime from, DateTime to) =>
        _records.Where(r => r.Time >= from && r.Time <= to).ToList();

    /// <summary>Tüm kayıtları ve istatistikleri temizler.</summary>
    public void Clear()
    {
        _records.Clear();
        _frequency.Clear();
    }

    /// <summary>
    /// Kayıtları belirtilen .txt dosyasına yazar. Dosya işlemi hataları
    /// çağırana <see cref="IOException"/> olarak iletilir.
    /// </summary>
    public void SaveToFile(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("YMH219 - Key Event Logger kayıtları");
        sb.AppendLine($"Oluşturulma: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"Toplam olay: {TotalCount}");
        sb.AppendLine(new string('-', 50));

        foreach (KeyEventRecord record in _records)
        {
            sb.AppendLine(record.ToString());
        }

        // using ile StreamWriter kaynağı güvenli şekilde serbest bırakılır.
        using var writer = new StreamWriter(path, append: false, Encoding.UTF8);
        writer.Write(sb.ToString());
    }
}
