# BSM352 Görsel Programlama – Ödev 2

.NET MAUI ile geliştirilmiş, menülü (Flyout) 4 sayfalı mobil uygulama.

| Sayfa | Kullanılan kontroller |
|---|---|
| Ana Sayfa | Image, Label, Border |
| Kredi Hesaplama | Picker, Entry, Slider, Button, Label |
| Vücut Kitle İndeksi | Slider, Label (anlık hesaplama) |
| Renk Seçici | Slider, Label, Button (Kopyala / Rastgele Renk) |

## Çalıştırma
1. `BSM352Odev2.sln` dosyasını Visual Studio 2022/2026 ile açın (.NET MAUI iş yükü kurulu olmalı).
2. Hedef olarak bir Android Emülatörü seçin ve ▶ ile çalıştırın.

## Proje yapısı
- `AppShell.xaml` – menü ve sayfa geçişleri
- `Pages/` – 4 sayfanın XAML tasarımları ve C# kodları
- `Models/KrediTuru.cs` – kredi türü ve KKDF/BSMV oranları
- `Resources/Styles/` – ortak renkler ve stiller
