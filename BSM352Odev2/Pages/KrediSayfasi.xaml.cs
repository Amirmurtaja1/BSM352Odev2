using System.Globalization;
using BSM352Odev2.Models;

namespace BSM352Odev2.Pages;

/// <summary>
/// Kredi Hesaplama sayfası.
/// Kullanıcının seçtiği kredi türü, tutar, aylık faiz oranı ve vadeye göre
/// aylık taksit, toplam ödeme ve toplam faizi hesaplar.
/// </summary>
public partial class KrediSayfasi : ContentPage
{
    // Para birimini Türkçe biçimde göstermek için (örn. 1.098,03)
    private static readonly CultureInfo TurkceKultur = new("tr-TR");

    // Giriş sınırları (validasyon için)
    private const double MinimumTutar = 1_000;
    private const double MaksimumTutar = 10_000_000;
    private const double MaksimumAylikFaiz = 20;

    // Kredi türleri ve vergi oranları (ödevde verilen tabloya göre)
    private static readonly List<KrediTuru> KrediTurleri =
    [
        new("İhtiyaç Kredisi", Kkdf: 0.15, Bsmv: 0.10),
        new("Taşıt Kredisi",   Kkdf: 0.15, Bsmv: 0.05),
        new("Konut Kredisi",   Kkdf: 0.00, Bsmv: 0.00),
        new("Ticari Kredi",    Kkdf: 0.00, Bsmv: 0.05),
    ];

    public KrediSayfasi()
    {
        InitializeComponent();

        // Picker'ı kredi türleri ile doldur
        pickerKrediTuru.ItemsSource = KrediTurleri;

        // Olaylar InitializeComponent'ten SONRA bağlanır;
        // böylece XAML yüklenirken etiketler henüz oluşmamışken olay tetiklenmez.
        sliderVade.ValueChanged += SliderVade_ValueChanged;
        pickerKrediTuru.SelectedIndexChanged += (_, _) => SonucuGizle();
        entryTutar.TextChanged += (_, _) => SonucuGizle();
        entryFaiz.TextChanged += (_, _) => SonucuGizle();

        VadeEtiketiniGuncelle();
    }

    // ------------------------------------------------------------
    //  Olay işleyicileri
    // ------------------------------------------------------------

    /// <summary>Vade slider'ı hareket ettikçe değeri tam sayıya yuvarlar ve etiketi günceller.</summary>
    private void SliderVade_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        VadeEtiketiniGuncelle();
        SonucuGizle();
    }

    /// <summary>Hesapla butonuna basıldığında girişleri doğrular ve krediyi hesaplar.</summary>
    private async void BtnHesapla_Clicked(object? sender, EventArgs e)
    {
        // 1) Kredi türü seçilmiş mi?
        if (pickerKrediTuru.SelectedItem is not KrediTuru krediTuru)
        {
            await HataGoster("Lütfen bir kredi türü seçiniz.");
            return;
        }

        // 2) Kredi tutarı kontrolü
        if (string.IsNullOrWhiteSpace(entryTutar.Text))
        {
            await HataGoster("Kredi tutarı boş bırakılamaz.");
            entryTutar.Focus();
            return;
        }
        if (!SayiyaCevir(entryTutar.Text, out double tutar))
        {
            await HataGoster("Kredi tutarı geçerli bir sayı olmalıdır.\n(Örn: 100000 — binlik ayırıcı nokta kullanmayınız)");
            entryTutar.Focus();
            return;
        }
        if (tutar < MinimumTutar || tutar > MaksimumTutar)
        {
            await HataGoster($"Kredi tutarı {MinimumTutar.ToString("N0", TurkceKultur)} ₺ ile " +
                             $"{MaksimumTutar.ToString("N0", TurkceKultur)} ₺ arasında olmalıdır.");
            entryTutar.Focus();
            return;
        }

        // 3) Faiz oranı kontrolü
        if (string.IsNullOrWhiteSpace(entryFaiz.Text))
        {
            await HataGoster("Faiz oranı boş bırakılamaz.");
            entryFaiz.Focus();
            return;
        }
        if (!SayiyaCevir(entryFaiz.Text, out double aylikFaiz))
        {
            await HataGoster("Faiz oranı geçerli bir sayı olmalıdır. (Örn: 1,39)");
            entryFaiz.Focus();
            return;
        }
        if (aylikFaiz <= 0 || aylikFaiz > MaksimumAylikFaiz)
        {
            await HataGoster($"Aylık faiz oranı 0'dan büyük ve en fazla %{MaksimumAylikFaiz} olmalıdır.");
            entryFaiz.Focus();
            return;
        }

        // 4) Vade (slider zaten 1-120 arasıyla sınırlı)
        int vade = SeciliVade();

        // Tüm girişler geçerli → hesapla ve göster
        var (taksit, toplamOdeme, toplamFaiz) = KrediHesapla(tutar, aylikFaiz, vade, krediTuru);
        SonucuGoster(krediTuru, vade, taksit, toplamOdeme, toplamFaiz);
    }

    // ------------------------------------------------------------
    //  Hesaplama
    // ------------------------------------------------------------

    /// <summary>
    /// Ödevde verilen formüle göre kredi hesabı yapar.
    ///   brutFaiz = (Oran + Oran*BSMV + Oran*KKDF) / 100
    ///   taksit   = ((1+brutFaiz)^Vade * brutFaiz) / ((1+brutFaiz)^Vade - 1) * Tutar
    ///   toplam   = taksit * Vade
    /// </summary>
    /// <param name="tutar">Anapara (₺)</param>
    /// <param name="oran">Aylık faiz oranı (yüzde olarak, örn. 1.39)</param>
    /// <param name="vade">Ay sayısı</param>
    /// <param name="tur">Kredi türü (KKDF ve BSMV oranları için)</param>
    private static (double Taksit, double ToplamOdeme, double ToplamFaiz) KrediHesapla(
        double tutar, double oran, int vade, KrediTuru tur)
    {
        // Vergiler eklenmiş aylık brüt faiz (ondalık)
        double brutFaiz = (oran + (oran * tur.Bsmv) + (oran * tur.Kkdf)) / 100;

        // (1 + brutFaiz) ^ vade
        double carpan = Math.Pow(1 + brutFaiz, vade);

        double taksit = (carpan * brutFaiz) / (carpan - 1) * tutar;
        double toplamOdeme = taksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        return (taksit, toplamOdeme, toplamFaiz);
    }

    // ------------------------------------------------------------
    //  Yardımcı metotlar
    // ------------------------------------------------------------

    /// <summary>Slider değerini tam sayı ay olarak döndürür.</summary>
    private int SeciliVade() => (int)Math.Round(sliderVade.Value);

    private void VadeEtiketiniGuncelle() => lblVade.Text = $"{SeciliVade()} Ay";

    /// <summary>Sonuçları ekrandaki etiketlere yazar ve sonuç kartını görünür yapar.</summary>
    private void SonucuGoster(KrediTuru tur, int vade, double taksit, double toplamOdeme, double toplamFaiz)
    {
        lblSonucBaslik.Text = $"{tur.Ad} · {vade} ay vade\n" +
                              $"KKDF %{tur.Kkdf * 100:0} · BSMV %{tur.Bsmv * 100:0}";
        lblAylikTaksit.Text = ParaFormatla(taksit);
        lblToplamOdeme.Text = ParaFormatla(toplamOdeme);
        lblToplamFaiz.Text = ParaFormatla(toplamFaiz);
        kartSonuc.IsVisible = true;
    }

    /// <summary>Girişler değişince eski sonuç yanıltıcı olmasın diye sonuç kartı gizlenir.</summary>
    private void SonucuGizle() => kartSonuc.IsVisible = false;

    private static string ParaFormatla(double deger) => deger.ToString("N2", TurkceKultur) + " ₺";

    /// <summary>
    /// Metni sayıya çevirir. Hem "1,39" hem "1.39" yazımını kabul eder.
    /// Boş, harf içeren veya geçersiz bir değerde false döner.
    /// </summary>
    private static bool SayiyaCevir(string? metin, out double sayi)
    {
        sayi = 0;
        if (string.IsNullOrWhiteSpace(metin))
            return false;

        string temiz = metin.Trim().Replace(" ", "").Replace(',', '.');
        return double.TryParse(temiz, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out sayi)
               && double.IsFinite(sayi);
    }

    /// <summary>Kullanıcıya hata mesajı gösterir.</summary>
    private Task HataGoster(string mesaj) => DisplayAlert("Hatalı Giriş", mesaj, "Tamam");
}
