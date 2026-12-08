namespace BSM352Odev2.Pages;

/// <summary>
/// Ana Sayfa: öğrencinin adı-soyadı, numarası ve profil resmini gösterir.
/// </summary>
public partial class AnaSayfa : ContentPage
{
    // Öğrenci bilgileri tek bir yerde tutulur, değiştirmek için sadece burayı düzenlemek yeterlidir
    private const string OgrenciAdSoyad = "Amir Murtaja";
    private const string OgrenciNumarasi = "Öğrenci No: 21670310026";

    public AnaSayfa()
    {
        InitializeComponent();

        // Bilgileri ilgili Label kontrollerine yaz
        lblAdSoyad.Text = OgrenciAdSoyad;
        lblOgrenciNo.Text = OgrenciNumarasi;
    }
}
