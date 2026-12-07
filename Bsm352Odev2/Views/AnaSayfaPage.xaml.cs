namespace Bsm352Odev2.Views;

public partial class AnaSayfaPage : ContentPage
{
    public AnaSayfaPage()
    {
        InitializeComponent();
    }

    // Kredi Hesaplama sayfasına git
    private async void KrediModul_Clicked(object? sender, EventArgs e)
    {
        await SayfayaGitAsync("//KrediHesaplama");
    }

    // VKİ sayfasına git
    private async void VkiModul_Clicked(object? sender, EventArgs e)
    {
        await SayfayaGitAsync("//VkiHesaplama");
    }

    // Renk Seçici sayfasına git
    private async void RenkModul_Clicked(object? sender, EventArgs e)
    {
        await SayfayaGitAsync("//RenkSecici");
    }

    // Güvenli sayfa yönlendirmesi
    private async Task SayfayaGitAsync(string rota)
    {
        if (string.IsNullOrWhiteSpace(rota) || Shell.Current == null)
            return;

        try
        {
            await Shell.Current.GoToAsync(rota);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Sayfa açılamadı: {ex.Message}", "Tamam");
        }
    }
}
