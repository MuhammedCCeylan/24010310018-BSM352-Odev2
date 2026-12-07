using System.Globalization;
using Bsm352Odev2.Helpers;

namespace Bsm352Odev2.Views;

public partial class VkiHesaplamaPage : ContentPage
{
    private static readonly CultureInfo TurkceKultur = CultureInfo.GetCultureInfo("tr-TR");
    private readonly bool sayfaYuklendi;
    private readonly Border[] aralikSatirlari;

    public VkiHesaplamaPage()
    {
        InitializeComponent();

        aralikSatirlari = new Border[]
        {
            AralikSatir0, AralikSatir1, AralikSatir2, AralikSatir3,
            AralikSatir4, AralikSatir5, AralikSatir6, AralikSatir7
        };

        sayfaYuklendi = true;

        // Ekran boyutu değiştikçe düzeni ayarla
        SizeChanged += Sayfa_SizeChanged;

        // Varsayılan değerlerle (70 kg, 170 cm) ilk hesaplamayı yap
        VkiHesaplaVeGuncelle();
    }

    private void Sayfa_SizeChanged(object? sender, EventArgs e)
    {
        if (Width <= 0) return;

        IcerikGrid.ColumnDefinitions.Clear();

        if (Width >= 800)
        {
            IcerikGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.05, GridUnitType.Star) });
            IcerikGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.95, GridUnitType.Star) });

            Grid.SetColumn(SolSutunStack, 0);
            Grid.SetRow(SolSutunStack, 0);
            Grid.SetColumn(ReferansKartiBorder, 1);
            Grid.SetRow(ReferansKartiBorder, 0);
        }
        else
        {
            IcerikGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

            Grid.SetColumn(SolSutunStack, 0);
            Grid.SetRow(SolSutunStack, 0);
            Grid.SetColumn(ReferansKartiBorder, 0);
            Grid.SetRow(ReferansKartiBorder, 1);
        }
    }

    // Slider değeri değiştikçe anlık hesaplama tetiklenir
    private void DegerSlider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (!sayfaYuklendi)
            return;

        VkiHesaplaVeGuncelle();
    }

    // Kilo azalt butonu
    private void KiloAzalt_Clicked(object? sender, EventArgs e)
    {
        KiloSlider.Value = Math.Max(KiloSlider.Minimum, Math.Round(KiloSlider.Value, 1) - 1.0);
    }

    // Kilo artır butonu
    private void KiloArtir_Clicked(object? sender, EventArgs e)
    {
        KiloSlider.Value = Math.Min(KiloSlider.Maximum, Math.Round(KiloSlider.Value, 1) + 1.0);
    }

    // Boy azalt butonu
    private void BoyAzalt_Clicked(object? sender, EventArgs e)
    {
        BoySlider.Value = Math.Max(BoySlider.Minimum, Math.Round(BoySlider.Value, 1) - 1.0);
    }

    // Boy artır butonu
    private void BoyArtir_Clicked(object? sender, EventArgs e)
    {
        BoySlider.Value = Math.Min(BoySlider.Maximum, Math.Round(BoySlider.Value, 1) + 1.0);
    }

    // Sıfırla butonu
    private void SifirlaButton_Clicked(object? sender, EventArgs e)
    {
        KiloSlider.Value = 70;
        BoySlider.Value = 170;
        VkiHesaplaVeGuncelle();
    }

    // VKİ hesaplama ve UI güncelleme
    private void VkiHesaplaVeGuncelle()
    {
        double kilo = Math.Round(KiloSlider.Value, 1);
        double boy = Math.Round(BoySlider.Value, 1);

        KiloDegerLabel.Text = $"{kilo.ToString("F1", TurkceKultur)} kg";
        BoyDegerLabel.Text = $"{boy.ToString("F1", TurkceKultur)} cm";

        VkiSonucu sonuc = HesaplamaYardimcisi.VkiHesapla(kilo, boy);

        if (!sonuc.Basarili)
        {
            HataLabel.Text = sonuc.HataMesaji;
            HataBorder.IsVisible = true;
            VkiDegerLabel.Text = "—";
            VkiKategoriLabel.Text = "Geçersiz";
            VkiAciklamaLabel.Text = sonuc.HataMesaji;
            AktifSatiriVurgula(-1, Colors.Transparent);
            return;
        }

        HataBorder.IsVisible = false;

        Color durumRengi = Color.FromArgb(sonuc.DurumRengiHex);
        VkiDegerLabel.Text = sonuc.Deger.ToString("F2", TurkceKultur);
        VkiKategoriLabel.Text = sonuc.Kategori;
        VkiAciklamaLabel.Text = sonuc.Aciklama;
        VkiKategoriBorder.BackgroundColor = durumRengi;
        VkiOlcekBar.ProgressColor = durumRengi;

        // İlerleme çubuğunu 0 ile 1 aralığında ayarla (maksimum 45 kabul ediyoruz)
        double barOrani = sonuc.Deger / 45.0;
        if (barOrani > 1.0) barOrani = 1.0;
        if (barOrani < 0.05) barOrani = 0.05;
        VkiOlcekBar.Progress = barOrani;

        AktifSatiriVurgula(sonuc.KategoriIndeksi, durumRengi);
    }

    // 8 Satırlı referans tablosunda mevcut kategoriyi vurgulama
    private void AktifSatiriVurgula(int aktifIndeks, Color vurguRengi)
    {
        for (int i = 0; i < aralikSatirlari.Length; i++)
        {
            Border satir = aralikSatirlari[i];
            if (i == aktifIndeks)
            {
                satir.BackgroundColor = Color.FromRgba(vurguRengi.Red, vurguRengi.Green, vurguRengi.Blue, 0.2);
                satir.Stroke = vurguRengi;
                satir.StrokeThickness = 1;
            }
            else
            {
                satir.BackgroundColor = Colors.Transparent;
                satir.StrokeThickness = 0;
            }
        }
    }
}
