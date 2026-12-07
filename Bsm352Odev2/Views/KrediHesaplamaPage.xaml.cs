using System.Globalization;
using Bsm352Odev2.Helpers;

namespace Bsm352Odev2.Views;

public partial class KrediHesaplamaPage : ContentPage
{
    private static readonly CultureInfo TurkceKultur = CultureInfo.GetCultureInfo("tr-TR");
    private int seciliVade = 12;

    public KrediHesaplamaPage()
    {
        InitializeComponent();

        // Kredi türlerini Picker kontrolüne yüklüyoruz
        KrediTuruPicker.ItemsSource = HesaplamaYardimcisi.KrediTurleri;
        VadeDegerLabel.Text = $"{seciliVade} Ay";

        // Ekran boyutu değiştiğinde düzeni güncelle
        SizeChanged += Sayfa_SizeChanged;
    }

    // Ekran genişliğine göre masaüstünde 2 sütun, mobilde tek sütun yapıyoruz
    private void Sayfa_SizeChanged(object? sender, EventArgs e)
    {
        if (Width <= 0) return;

        IcerikGrid.ColumnDefinitions.Clear();

        if (Width >= 800)
        {
            IcerikGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.1, GridUnitType.Star) });
            IcerikGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.9, GridUnitType.Star) });

            Grid.SetColumn(GirdiKartiBorder, 0);
            Grid.SetRow(GirdiKartiBorder, 0);
            Grid.SetColumn(SonucKartiBorder, 1);
            Grid.SetRow(SonucKartiBorder, 0);
        }
        else
        {
            IcerikGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

            Grid.SetColumn(GirdiKartiBorder, 0);
            Grid.SetRow(GirdiKartiBorder, 0);
            Grid.SetColumn(SonucKartiBorder, 0);
            Grid.SetRow(SonucKartiBorder, 1);
        }
    }

    // Kredi türü seçildiğinde vergi oranlarını göster
    private void KrediTuruPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        HataGizle();

        if (KrediTuruPicker.SelectedItem is KrediTuruBilgisi secilen)
        {
            string kkdf = $"%{(secilen.KkdfOrani * 100):0}";
            string bsmv = $"%{(secilen.BsmvOrani * 100):0}";
            VergiBilgiLabel.Text = $"Seçili Vergiler — KKDF: {kkdf}  •  BSMV: {bsmv}";
            KkdfDetayLabel.Text = kkdf;
            BsmvDetayLabel.Text = bsmv;
        }
        else
        {
            VergiBilgiLabel.Text = "KKDF ve BSMV oranları seçilen kredi türüne göre uygulanır.";
            KkdfDetayLabel.Text = "—";
            BsmvDetayLabel.Text = "—";
        }
    }

    // Kullanıcı giriş yaparken eski hata mesajını gizle
    private void Girdi_TextChanged(object? sender, TextChangedEventArgs e)
    {
        HataGizle();
    }

    // Slider hareket ettikçe vade ayını güncelle
    private void VadeSlider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        seciliVade = (int)Math.Round(e.NewValue);
        VadeDegerLabel.Text = $"{seciliVade} Ay";
        HataGizle();
    }

    // Vade - butonu
    private void VadeAzalt_Clicked(object? sender, EventArgs e)
    {
        if (VadeSlider.Value > VadeSlider.Minimum)
            VadeSlider.Value = Math.Max(VadeSlider.Minimum, seciliVade - 1);
    }

    // Vade + butonu
    private void VadeArtir_Clicked(object? sender, EventArgs e)
    {
        if (VadeSlider.Value < VadeSlider.Maximum)
            VadeSlider.Value = Math.Min(VadeSlider.Maximum, seciliVade + 1);
    }

    // Hesapla butonuna tıklandığında validasyon ve hesaplama
    private async void HesaplaButton_Clicked(object? sender, EventArgs e)
    {
        var seciliKredi = KrediTuruPicker.SelectedItem as KrediTuruBilgisi;

        KrediHesapSonucu sonuc = HesaplamaYardimcisi.KrediHesapla(
            seciliKredi,
            KrediTutariEntry.Text,
            FaizOraniEntry.Text,
            seciliVade);

        // Hatalı giriş kontrolü
        if (!sonuc.Basarili)
        {
            HataGoster(sonuc.HataMesaji);
            await DisplayAlert("Geçersiz Giriş", sonuc.HataMesaji, "Tamam");
            return;
        }

        HataGizle();

        // Sonuçları ekrana yazdırma
        AylikTaksitLabel.Text = $"{sonuc.AylikTaksit.ToString("N2", TurkceKultur)} ₺";
        ToplamOdemeLabel.Text = $"{sonuc.ToplamOdeme.ToString("N2", TurkceKultur)} ₺";
        ToplamFaizLabel.Text = $"{sonuc.ToplamFaiz.ToString("N2", TurkceKultur)} ₺";
        string krediAdi = seciliKredi != null ? seciliKredi.Ad : "Kredi";
        OzetBilgiLabel.Text = $"{krediAdi} - {seciliVade} Ay";
        BrutOranDetayLabel.Text = $"%{sonuc.BrutFaizYuzde.ToString("N4", TurkceKultur)}";
    }

    // Temizle butonu ile tüm alanları sıfırlama
    private void TemizleButton_Clicked(object? sender, EventArgs e)
    {
        KrediTuruPicker.SelectedIndex = -1;
        KrediTutariEntry.Text = string.Empty;
        FaizOraniEntry.Text = string.Empty;
        VadeSlider.Value = 12;
        seciliVade = 12;
        VadeDegerLabel.Text = "12 Ay";

        AylikTaksitLabel.Text = "— ₺";
        ToplamOdemeLabel.Text = "— ₺";
        ToplamFaizLabel.Text = "— ₺";
        OzetBilgiLabel.Text = "Hesaplama bekleniyor";
        KkdfDetayLabel.Text = "—";
        BsmvDetayLabel.Text = "—";
        BrutOranDetayLabel.Text = "—";
        HataGizle();
    }

    private void HataGoster(string mesaj)
    {
        HataLabel.Text = mesaj;
        HataBorder.IsVisible = true;
    }

    private void HataGizle()
    {
        if (HataBorder.IsVisible)
        {
            HataBorder.IsVisible = false;
            HataLabel.Text = string.Empty;
        }
    }
}
