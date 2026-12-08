using System.Globalization;

namespace BSM352Odev2.Pages;

/// <summary>
/// Vücut Kitle İndeksi sayfası.
/// Kilo ve boy slider'ları her değiştiğinde VKİ otomatik olarak yeniden hesaplanır.
///
/// Formül: VKİ = Kilo / (Boy * Boy)   (boy metre cinsinden)
/// Örnek : 70 kg, 170 cm → 70 / (1.7 * 1.7) = 24.22
/// </summary>
public partial class VkiSayfasi : ContentPage
{
    private static readonly CultureInfo TurkceKultur = new("tr-TR");

    public VkiSayfasi()
    {
        InitializeComponent();

        // Olaylar InitializeComponent'ten SONRA bağlanır;
        // böylece XAML yüklenirken etiketler henüz oluşmamışken olay tetiklenmez.
        sliderKilo.ValueChanged += Slider_ValueChanged;
        sliderBoy.ValueChanged += Slider_ValueChanged;

        // Sayfa açılır açılmaz başlangıç değerleri (70 kg, 170 cm) için hesapla
        VkiHesaplaVeGoster();
    }

    /// <summary>Kilo veya boy slider'ı değiştiğinde çağrılır (anlık hesaplama).</summary>
    private void Slider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        VkiHesaplaVeGoster();
    }

    /// <summary>Slider değerlerini okur, VKİ'yi hesaplar ve etiketleri günceller.</summary>
    private void VkiHesaplaVeGoster()
    {
        // Değerleri 1 ondalık basamağa yuvarla (örn. 72,4 kg)
        double kilo = Math.Round(sliderKilo.Value, 1);
        double boyCm = Math.Round(sliderBoy.Value, 1);

        lblKilo.Text = $"{kilo.ToString("0.0", TurkceKultur)} kg";
        lblBoy.Text = $"{boyCm.ToString("0.0", TurkceKultur)} cm";

        // Validasyon: slider'lar sınırlı olsa da sıfıra bölme ve geçersiz değerlere karşı korunur
        if (kilo <= 0 || boyCm <= 0)
        {
            lblVkiDegeri.Text = "—";
            lblVkiDurumu.Text = "Geçerli bir kilo ve boy seçiniz";
            lblVkiDurumu.TextColor = Colors.Gray;
            return;
        }

        double boyMetre = boyCm / 100;
        double vki = kilo / (boyMetre * boyMetre);

        var (durum, renk) = VkiKategorisi(vki);

        lblVkiDegeri.Text = vki.ToString("0.00", TurkceKultur);
        lblVkiDegeri.TextColor = renk;
        lblVkiDurumu.Text = durum;
        lblVkiDurumu.TextColor = renk;
    }

    /// <summary>
    /// VKİ değerine göre kategori adını ve gösterim rengini döndürür.
    /// </summary>
    private static (string Durum, Color Renk) VkiKategorisi(double vki) => vki switch
    {
        < 16    => ("İleri Düzeyde Zayıf",              Color.FromArgb("#7C3AED")),
        < 17    => ("Orta Düzeyde Zayıf",               Color.FromArgb("#2563EB")),
        < 18.5  => ("Hafif Düzeyde Zayıf",              Color.FromArgb("#0EA5E9")),
        < 25    => ("Normal Kilolu",                    Color.FromArgb("#16A34A")),
        < 30    => ("Hafif Şişman / Fazla Kilolu",      Color.FromArgb("#CA8A04")),
        < 35    => ("1. Derecede Obez",                 Color.FromArgb("#EA580C")),
        < 40    => ("2. Derecede Obez",                 Color.FromArgb("#DC2626")),
        _       => ("3. Derecede Obez / Morbid Obez",   Color.FromArgb("#991B1B")),
    };
}
