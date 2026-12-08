namespace BSM352Odev2;

/// <summary>
/// Uygulamanın başlangıç noktası: MAUI uygulamasını oluşturur ve yapılandırır.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        return builder.Build();
    }
}
