using Microsoft.Maui.Storage;

namespace Bsm352Odev2;

public partial class AppShell : Shell
{
    private bool _temaYukleniyor;

    public AppShell()
    {
        InitializeComponent();

        // Başlangıçta mevcut tema durumunu switch'e yansıt
        _temaYukleniyor = true;
        var mevcutTema = Application.Current?.RequestedTheme ?? AppTheme.Light;
        KaranlikTemaSwitch.IsToggled = mevcutTema == AppTheme.Dark;
        _temaYukleniyor = false;
    }

    // Flyout menüsünden Açık / Koyu tema geçişi yapıldığında çalışır
    private void KaranlikTemaSwitch_Toggled(object? sender, ToggledEventArgs e)
    {
        if (_temaYukleniyor || Application.Current is null)
            return;

        if (e.Value)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
            Preferences.Default.Set("AppTheme", "Dark");
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
            Preferences.Default.Set("AppTheme", "Light");
        }
    }
}
