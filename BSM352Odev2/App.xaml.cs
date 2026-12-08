namespace BSM352Odev2;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Telefon karanlık modda olsa bile tasarımın düzgün görünmesi için açık tema kullanılır
        UserAppTheme = AppTheme.Light;
    }

    /// <summary>
    /// Uygulama penceresini oluşturur. Uygulama, menülü (Flyout) AppShell ile açılır
    /// ve ilk olarak Ana Sayfa gösterilir.
    /// </summary>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell())
        {
            Title = "BSM352 Ödev 2"
        };
    }
}
