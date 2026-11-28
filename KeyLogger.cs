namespace YMH219_KeyEventLogger;

/// <summary>
/// Klavye olaylarının kaydını ve sayacını tutan nesne tabanlı çekirdek.
/// Arayüzden bağımsızdır; yalnızca form aktifken çağrılır (bkz. MainForm).
/// </summary>
public class KeyLogger
{
    private readonly List<KeyEventRecord> _records = new();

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

        return record;
    }

    /// <summary>Tüm kayıtları ve istatistikleri temizler.</summary>
    public void Clear()
    {
        _records.Clear();
    }
}
