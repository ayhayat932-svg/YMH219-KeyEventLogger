# YMH219 – Key Event Logger (Eğitsel Keylogger)

Nesne Tabanlı Programlama dersi **4. Ödev** kapsamında hazırlanmış bir Windows Forms uygulaması.
Amaç, klavye olaylarının (KeyDown, KeyUp, KeyPress) nasıl yakalandığını ve olay bilgilerinin
uygulama içinde nasıl işlendiğini göstermektir.

> ⚠️ **Bu bir sistem keylogger'ı değildir.** Uygulama yalnızca **kendi penceresi odaktayken**
> olay yakalar. Global keyboard hook, gizli/arka plan çalışması, başlangıçta otomatik çalışma,
> parola/kimlik bilgisi yakalama, başka uygulamalardan veri toplama veya kayıtları ağ üzerinden
> gönderme **yoktur**. Kayıtlar yalnızca kullanıcı isterse, kullanıcının seçtiği yerel bir `.txt`
> dosyasına yazılır.

## Ekran Görüntüleri

**Kayıt açıkken** – tuş adı, olay türü, değiştiriciler ve milisaniyeli zaman bilgisi listeleniyor:

![Kayıt açık](docs/screenshots/01-kayit-acik.png)

**Kayıt durdurulmuş, tarih/saat filtresi uygulanmış** – durdurulduktan sonra basılan tuşlar listeye eklenmez:

![Kayıt durduruldu](docs/screenshots/02-kayit-durduruldu.png)

## Özellikler

### Asgari gereksinimler
- Pencere aktifken basılan **tuş adı ve zaman bilgisi** `ListView` üzerinde gösterilir.
- **Başlat / Durdur** butonları ile kayıt durumu kontrol edilir.
- **Temizle** butonu ile ekrandaki kayıtlar silinir (onay sorulur).
- **Kaydet (.txt)** ile kayıtlar `StreamWriter` kullanılarak yerel bir metin dosyasına yazılır.
- Üst kısımdaki renkli gösterge (**● KAYIT AÇIK** / **■ KAYIT KAPALI**) ve pencere başlığı kayıt durumunu açıkça belirtir.

### İsteğe bağlı geliştirmeler
- **İstatistik:** toplam tuş sayısı ve en sık kullanılan 5 tuş.
- **Tarih/saat filtresi:** kayıtları başlangıç–bitiş aralığına göre filtreleme; filtre açıkken
  *Kaydet* yalnızca görünen kayıtları yazar.
- KeyDown / KeyUp / KeyPress olaylarını ayrı ayrı açıp kapatma.
- Tab ve ok tuşları gibi WinForms'un "dialog key" olarak tükettiği tuşlar da `ProcessDialogKey`
  üzerinden yakalanır.

## Kullanılan Teknolojiler ve Ders Kavramları

| Kavram | Uygulamadaki karşılığı |
| --- | --- |
| C# / .NET 10, Windows Forms | Tüm uygulama |
| `KeyDown`, `KeyUp`, `KeyPress` olayları | `MainForm` (`KeyPreview = true`) |
| Dosya işlemleri (`StreamWriter`) | `Services/LogFileWriter.cs` |
| Tarih-saat bilgisi ve kayıt formatı | `Models/KeyLogEntry.cs` (`yyyy-MM-dd HH:mm:ss.fff`) |
| Form kontrolleri, listeleme | `ListView`, `ListBox`, `DateTimePicker`, `CheckBox`, `StatusStrip` |
| Hata yönetimi | Kaydetme sırasında `try/catch` (`UnauthorizedAccessException`, `IOException`) ve giriş doğrulama |
| Sınıflar, kapsülleme, olaylar (event) | `KeyLogSession` (kayıt durumu + `RecordingStateChanged` olayı) |

### Proje yapısı

```
KeyEventLogger/
├── Program.cs                 # Giriş noktası
├── MainForm.cs                # Olay yakalama, butonlar, filtre, istatistik
├── MainForm.Designer.cs       # Form tasarımı
├── Models/
│   └── KeyLogEntry.cs         # Tek bir klavye olayı + satır formatı
└── Services/
    ├── KeyLogSession.cs       # Başlat/Durdur durumu, kayıt listesi, filtre, istatistik
    ├── KeyNameFormatter.cs    # Tuş kodlarını okunabilir metne çevirir
    └── LogFileWriter.cs       # .txt dosyasına StreamWriter ile yazma
```

### Kayıt dosyası formatı

```
# Key Event Logger - Eğitsel kayıt dosyası
# Oluşturulma: 2026-11-27 18:05:12.345
# Format: [zaman] | olay | tuş | değiştiriciler | kod

[2026-11-27 18:04:58.153] | KeyDown  | N            | -                | 78
[2026-11-27 18:04:58.169] | KeyUp    | N            | -                | 78
[2026-11-27 18:04:58.289] | KeyDown  | Ctrl         | Ctrl             | 17

# Toplam kayıt: 3
```

## Çalıştırma Adımları

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download)
(veya .NET masaüstü iş yüküyle Visual Studio 2022/2026).

### Visual Studio ile
1. `KeyEventLogger.slnx` dosyasını açın.
2. `F5` ile çalıştırın.

### Komut satırı ile
```powershell
git clone https://github.com/ayhayat932-svg/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

### Kullanım
1. **▶ Başlat**'a basın; gösterge yeşil **● KAYIT AÇIK** olur.
2. Uygulama penceresi odaktayken tuşlara basın; her olay zaman bilgisiyle listeye eklenir.
3. **■ Durdur** ile kaydı durdurun. **Temizle** ile listeyi silin.
4. **Kaydet (.txt)** ile kayıtları istediğiniz klasöre metin dosyası olarak kaydedin.
5. Sağdaki panelden istatistikleri inceleyin veya tarih/saat aralığına göre filtreleyin.
