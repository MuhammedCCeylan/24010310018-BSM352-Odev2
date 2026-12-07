using Bsm352Odev2.Helpers;

namespace Bsm352Odev2.Views;

public partial class RenkSeciciPage : ContentPage
{
    private readonly bool sayfaYuklendi;
    private bool rastgeleRenkAtaniyor;

    public RenkSeciciPage()
    {
        InitializeComponent();
        sayfaYuklendi = true;

        // Başlangıç rengini ayarla
        RenkGuncelle();
    }

    // Slider'lar değiştikçe rengi dinamik olarak güncelle
    private void RenkSlider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (!sayfaYuklendi || rastgeleRenkAtaniyor)
            return;

        RenkGuncelle();
    }

    // Renk kodunu panoya kopyalama (Ödev PDF'indeki kod örneğine uygun)
    private async void KopyalaButton_Clicked(object? sender, EventArgs e)
    {
        string renk_kodu = RenkKoduLabel.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(renk_kodu) || !renk_kodu.StartsWith('#') || renk_kodu.Length != 7)
        {
            await DisplayAlert("Hata", "Geçerli bir renk kodu oluşturulamadı.", "Tamam");
            return;
        }

        try
        {
            await Clipboard.Default.SetTextAsync(renk_kodu);
            await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Kopyalama başarısız: {ex.Message}", "Tamam");
        }
    }

    // Rastgele renk üret butonu
    private void RastgeleRenkButton_Clicked(object? sender, EventArgs e)
    {
        rastgeleRenkAtaniyor = true;
        try
        {
            Random rastgele = new Random();
            KirmiziSlider.Value = rastgele.Next(0, 256);
            YesilSlider.Value = rastgele.Next(0, 256);
            MaviSlider.Value = rastgele.Next(0, 256);
        }
        finally
        {
            rastgeleRenkAtaniyor = false;
        }

        RenkGuncelle();
    }

    // RGB değerlerine göre etiketi, HEX kodunu ve sayfa arka planını güncelleme
    private void RenkGuncelle()
    {
        int r = (int)KirmiziSlider.Value;
        int g = (int)YesilSlider.Value;
        int b = (int)MaviSlider.Value;

        KirmiziDegerLabel.Text = r.ToString();
        YesilDegerLabel.Text = g.ToString();
        MaviDegerLabel.Text = b.ToString();

        string hexKod = HesaplamaYardimcisi.HexRenkOlustur(r, g, b);
        Color secilenRenk = Color.FromRgb(r, g, b);

        // Arka plan rengini ve önizleme kutusunu güncelle
        BackgroundColor = secilenRenk;
        RenkOrnekKutusu.BackgroundColor = secilenRenk;
        RenkKoduLabel.Text = hexKod;
        RgbDegerLabel.Text = $"RGB({r}, {g}, {b})";

        // Parlaklığa göre metin rengini ayarla (koyu arka planda beyaz, açıkta koyu)
        bool acikRenk = HesaplamaYardimcisi.AcikRenkMi(r, g, b);
        SayfaAltBaslikLabel.TextColor = acikRenk ? Color.FromArgb("#0F172A") : Colors.White;
        ParlaklikBilgiLabel.Text = acikRenk ? "Açık Ton" : "Koyu Ton";
    }
}
