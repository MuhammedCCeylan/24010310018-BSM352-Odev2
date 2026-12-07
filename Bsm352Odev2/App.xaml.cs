using Microsoft.Maui.Storage;

namespace Bsm352Odev2;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Kullanıcının daha önce seçtiği tema tercihini yükle
        string kayitliTema = Preferences.Default.Get("AppTheme", "System");
        UserAppTheme = kayitliTema switch
        {
            "Light" => AppTheme.Light,
            "Dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
