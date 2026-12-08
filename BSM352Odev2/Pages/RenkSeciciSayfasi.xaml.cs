namespace BSM352Odev2.Pages;

/// <summary>
/// Renk Seçici sayfası.
/// Üç slider ile RGB değerleri seçilir; renk kodu #RRGGBB formatında gösterilir
/// ve sayfanın arka planı anlık olarak bu renge boyanır.
/// </summary>
public partial class RenkSeciciSayfasi : ContentPage
{
    // O an seçili olan renk kodu (#RRGGBB)
    private string _renkKodu = string.Empty;

    public RenkSeciciSayfasi()
    {
        InitializeComponent();

        // Olaylar InitializeComponent'ten SONRA bağlanır;
        // böylece XAML yüklenirken etiketler henüz oluşmamışken olay tetiklenmez.
        sliderKirmizi.ValueChanged += Slider_ValueChanged;
        sliderYesil.ValueChanged += Slider_ValueChanged;
        sliderMavi.ValueChanged += Slider_ValueChanged;

        // Başlangıç rengini uygula
        RengiGuncelle();
    }

    // ------------------------------------------------------------
    //  Olay işleyicileri
    // ------------------------------------------------------------

    /// <summary>Herhangi bir slider değiştiğinde rengi yeniden oluşturur.</summary>
    private void Slider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    /// <summary>Renk kodunu panoya kopyalar ve kullanıcıya bilgi verir.</summary>
    private async void BtnKopyala_Clicked(object? sender, EventArgs e)
    {
        // Validasyon: kopyalanacak geçerli bir renk kodu var mı?
        if (string.IsNullOrWhiteSpace(_renkKodu))
        {
            await DisplayAlert("Hata", "Kopyalanacak bir renk kodu bulunamadı.", "Tamam");
            return;
        }

        try
        {
            string renk_kodu = _renkKodu;
            await Clipboard.SetTextAsync(renk_kodu);
            await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
        }
        catch (Exception ex)
        {
            // Pano erişimi bazı cihazlarda başarısız olabilir; uygulama çökmesin
            await DisplayAlert("Hata", $"Renk kodu kopyalanamadı.\n{ex.Message}", "Tamam");
        }
    }

    /// <summary>Slider'lara 0-255 arasında rastgele değerler atayarak rastgele renk oluşturur.</summary>
    private void BtnRastgele_Clicked(object? sender, EventArgs e)
    {
        sliderKirmizi.Value = Random.Shared.Next(0, 256);
        sliderYesil.Value = Random.Shared.Next(0, 256);
        sliderMavi.Value = Random.Shared.Next(0, 256);

        // Slider değeri aynı çıkarsa ValueChanged tetiklenmeyebilir, bu yüzden elle de güncelle
        RengiGuncelle();
    }

    // ------------------------------------------------------------
    //  Yardımcı metotlar
    // ------------------------------------------------------------

    /// <summary>
    /// Slider değerlerini okur; etiketleri, renk kodunu ve arka plan rengini günceller.
    /// </summary>
    private void RengiGuncelle()
    {
        int kirmizi = BilesenDegeri(sliderKirmizi.Value);
        int yesil = BilesenDegeri(sliderYesil.Value);
        int mavi = BilesenDegeri(sliderMavi.Value);

        // Slider yanındaki etiketler
        lblKirmizi.Text = kirmizi.ToString();
        lblYesil.Text = yesil.ToString();
        lblMavi.Text = mavi.ToString();

        // #RRGGBB formatı: her bileşen 2 haneli onaltılık (hex) sayı
        _renkKodu = $"#{kirmizi:X2}{yesil:X2}{mavi:X2}";
        lblRenkKodu.Text = _renkKodu;

        // Seçilen rengi sayfa arka planına ve önizleme kutusuna uygula
        Color secilenRenk = Color.FromRgb(kirmizi, yesil, mavi);
        BackgroundColor = secilenRenk;
        boxOnizleme.Color = secilenRenk;

        // Arka plan koyuysa alttaki bilgi yazısı beyaz, açıksa koyu olsun (okunabilirlik)
        lblBilgi.TextColor = secilenRenk.GetLuminosity() < 0.5 ? Colors.White : Colors.Black;
    }

    /// <summary>Slider değerini 0-255 aralığında tam sayıya çevirir.</summary>
    private static int BilesenDegeri(double deger) => Math.Clamp((int)Math.Round(deger), 0, 255);
}
