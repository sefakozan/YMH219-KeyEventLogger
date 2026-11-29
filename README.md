# Key Event Logger — Eğitsel Klavye Olay Kaydedici

**YMH219 Nesne Tabanlı Programlama  ·  2. Ödev  ·  C# / .NET 8  ·  Windows Forms**

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi (2. Ödev) kapsamında
geliştirilmiş, Windows Forms tabanlı eğitsel bir klavye olay kaydedicisidir.
Uygulama, **yalnızca kendi penceresi odaktayken** basılan tuşların adını ve zaman
bilgisini gösterir; isteğe bağlı olarak kayıtları `.txt` dosyasına yazar.

## ⚠️ Kapsam ve Güvenlik Sınırı

Bu uygulama **gerçek bir sistem keylogger'ı değildir** ve föydeki güvenlik sınırına
uygun olarak tasarlanmıştır:

- Yalnızca uygulamanın kendi penceresi aktifken (`KeyPreview`) tuş yakalar.
- Global klavye kancası (global hook) **kullanmaz**.
- Gizli/arka planda çalışma, başlangıçta otomatik çalışma **yoktur**.
- Parola/kimlik bilgisi yakalama, başka uygulamalardan veri toplama veya
  kayıtları ağ üzerinden gönderme **yapmaz**. Kayıt yalnızca kullanıcı isterse
  yerel bir `.txt` dosyasına yazılır.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms
- `System.IO` (StreamWriter) dosya işlemleri
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. `YMH219-KeyEventLogger.csproj` dosyasını Visual Studio 2022 ile açın.
2. .NET 8 SDK yüklü olmalıdır.
3. `F5` ile çalıştırın.

```bash
dotnet run --project YMH219-KeyEventLogger.csproj
```

## Temel Özellikler

- Pencere aktifken basılan tuşun adı ve zaman bilgisi `RichTextBox` üzerinde
  `[yyyy-MM-dd HH:mm:ss.fff] KeyDown  A` biçiminde listelenir.
- **Başlat** / **Durdur** butonları ile kayıt durumu kontrol edilir.
- **Temizle** butonu ekrandaki kayıtları siler.
- **.txt Kaydet** butonu ile kayıtlar bir metin dosyasına yazdırılır.
- Üst kısımdaki renkli gösterge kayıt durumunu (AKTİF / DURDURULDU) net gösterir.
- Hatalar (ör. dosya yazılamaması) uygulamayı kapatmadan kullanıcıya bildirilir.

### İsteğe Bağlı Geliştirmeler

- Toplam tuş sayısı gösterilir.
- En sık kullanılan tuşların istatistiği (ilk 10) sağ panelde listelenir.
- Kayıtlar **tarih/saat aralığına göre filtrelenebilir**: Başlangıç ve Bitiş
  alanlarından aralık seçilip **Filtrele** butonuna basılır; **Tümünü Göster**
  ile tüm kayıtlara geri dönülür.

## Sınıf Tasarımı

| Sınıf | Sorumluluk |
|-------|------------|
| `KeyEventRecord` | Tek bir tuş olayının (zaman, tuş adı, olay türü) modeli |
| `KeyLogger` | Kayıtların, sayaçların ve istatistiğin arayüzden bağımsız yönetimi |
| `MainForm` | Klavye olaylarının yakalanması, arayüz ve dosya işlemleri |

## Ekran Görüntüleri

| Kayıt aktif | Kayıtlar (.txt) |
|---|---|
| ![Kayıt aktif](screenshots/kayit-aktif.png) | ![Kayıtlar](screenshots/log.png) |

## Bilinen Sınırlamalar ve Geliştirme Notları

- Yalnızca form odaktayken olay yakalandığı için uygulama arka plandayken
  kayıt yapılmaz (tasarım gereği).
- Filtreli görünümdeyken basılan tuşlar kaydedilmeye devam eder ancak listeye
  **Tümünü Göster** denildiğinde yansır.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Sefa Kozan
- **Öğrenci No:** 250541057
