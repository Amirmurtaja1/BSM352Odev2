namespace BSM352Odev2.Models;

/// <summary>
/// Bir kredi türünü ve o türe uygulanan vergi oranlarını temsil eder.
/// KKDF: Kaynak Kullanımını Destekleme Fonu, BSMV: Banka ve Sigorta Muameleleri Vergisi.
/// Oranlar ondalık olarak tutulur (örn. %15 = 0.15).
/// </summary>
/// <param name="Ad">Picker'da görünecek kredi türü adı</param>
/// <param name="Kkdf">KKDF oranı (0.15 = %15)</param>
/// <param name="Bsmv">BSMV oranı (0.10 = %10)</param>
public record KrediTuru(string Ad, double Kkdf, double Bsmv)
{
    // Picker, listedeki nesneleri ekranda gösterirken ToString() metodunu kullanır
    public override string ToString() => Ad;
}
