namespace BSM352Odev2.WinUI;

/// <summary>
/// Windows platformu için uygulama giriş noktası.
/// </summary>
public partial class App : MauiWinUIApplication
{
    public App()
    {
        this.InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
