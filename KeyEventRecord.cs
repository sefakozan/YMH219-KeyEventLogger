namespace YMH219_KeyEventLogger;

/// <summary>Tek bir klavye olayının kaydını temsil eder.</summary>
public class KeyEventRecord
{
    public DateTime Time { get; }
    public string KeyName { get; }
    public string EventType { get; }

    public KeyEventRecord(DateTime time, string keyName, string eventType)
    {
        Time = time;
        KeyName = keyName;
        EventType = eventType;
    }

    /// <summary>Kayıt formatı: [yyyy-MM-dd HH:mm:ss.fff] EventType: KeyName</summary>
    public override string ToString() =>
        $"[{Time:yyyy-MM-dd HH:mm:ss.fff}] {EventType,-8} {KeyName}";
}
