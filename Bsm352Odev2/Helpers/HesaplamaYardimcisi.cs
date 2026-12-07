using System.Globalization;

namespace Bsm352Odev2.Helpers;

// Kredi türlerini ve her türe ait KKDF / BSMV oranlarını tutan sınıf
public class KrediTuruBilgisi
{
    public string Ad { get; set; }
    public double KkdfOrani { get; set; }
    public double BsmvOrani { get; set; }

    public KrediTuruBilgisi(string ad, double kkdfOrani, double bsmvOrani)
    {
        Ad = ad;
        KkdfOrani = kkdfOrani;
        BsmvOrani = bsmvOrani;
    }

    public override string ToString() => Ad;
}

// Kredi hesaplama sonuçlarını tutan sınıf
public class KrediHesapSonucu
{
    public bool Basarili { get; set; }
    public string HataMesaji { get; set; } = string.Empty;
    public double AylikTaksit { get; set; }
    public double ToplamOdeme { get; set; }
    public double ToplamFaiz { get; set; }
    public double BrutFaizYuzde { get; set; }

    public KrediHesapSonucu(bool basarili, string hataMesaji, double aylikTaksit, double toplamOdeme, double toplamFaiz, double brutFaizYuzde)
    {
        Basarili = basarili;
        HataMesaji = hataMesaji;
        AylikTaksit = aylikTaksit;
        ToplamOdeme = toplamOdeme;
        ToplamFaiz = toplamFaiz;
        BrutFaizYuzde = brutFaizYuzde;
    }
}

// Vücut Kitle İndeksi hesaplama sonuçlarını tutan sınıf
public class VkiSonucu
{
    public bool Basarili { get; set; }
    public string HataMesaji { get; set; } = string.Empty;
    public double Deger { get; set; }
    public int KategoriIndeksi { get; set; }
    public string Kategori { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string DurumRengiHex { get; set; } = string.Empty;

    public VkiSonucu(bool basarili, string hataMesaji, double deger, int kategoriIndeksi, string kategori, string aciklama, string durumRengiHex)
    {
        Basarili = basarili;
        HataMesaji = hataMesaji;
        Deger = deger;
        KategoriIndeksi = kategoriIndeksi;
        Kategori = kategori;
        Aciklama = aciklama;
        DurumRengiHex = durumRengiHex;
    }
}

// Kredi, VKİ ve Renk hesaplamalarını içeren yardımcı sınıf
public static class HesaplamaYardimcisi
{
    // Ödevde istenen kredi türleri ve vergi oranları
    // İhtiyaç: KKDF %15, BSMV %10
    // Konut: KKDF %0, BSMV %0
    // Taşıt: KKDF %15, BSMV %5
    // Ticari: KKDF %0, BSMV %5
    public static List<KrediTuruBilgisi> KrediTurleri { get; } = new List<KrediTuruBilgisi>
    {
        new KrediTuruBilgisi("İhtiyaç Kredisi", 0.15, 0.10),
        new KrediTuruBilgisi("Konut Kredisi",   0.00, 0.00),
        new KrediTuruBilgisi("Taşıt Kredisi",   0.15, 0.05),
        new KrediTuruBilgisi("Ticari Kredi",    0.00, 0.05)
    };

    // Sayısal değerleri güvenli biçimde çevirme
    public static bool SayiCozumle(string? metin, out double deger)
    {
        deger = 0;
        if (string.IsNullOrWhiteSpace(metin))
            return false;

        // Hem virgül hem nokta ile yazılan sayıları destekliyoruz
        string temiz = metin.Trim().Replace(" ", "").Replace(',', '.');

        if (!double.TryParse(temiz, CultureInfo.InvariantCulture, out deger))
            return false;

        // NaN ve Sonsuz değer girişlerini engelliyoruz
        return !double.IsNaN(deger) && !double.IsInfinity(deger);
    }

    // Kredi taksit ve toplam ödeme hesaplama
    public static KrediHesapSonucu KrediHesapla(
        KrediTuruBilgisi? krediTuru,
        string? tutarMetni,
        string? faizOraniMetni,
        int vadeAy)
    {
        if (krediTuru == null)
        {
            return new KrediHesapSonucu(false, "Lütfen bir kredi türü seçiniz.", 0, 0, 0, 0);
        }

        if (!SayiCozumle(tutarMetni, out double tutar))
        {
            return new KrediHesapSonucu(false, "Lütfen geçerli bir kredi tutarı giriniz.", 0, 0, 0, 0);
        }

        if (tutar <= 0 || tutar > 100_000_000)
        {
            return new KrediHesapSonucu(false, "Kredi tutarı 0'dan büyük ve makul bir tutar olmalıdır.", 0, 0, 0, 0);
        }

        if (!SayiCozumle(faizOraniMetni, out double oran))
        {
            return new KrediHesapSonucu(false, "Lütfen geçerli bir faiz oranı giriniz.", 0, 0, 0, 0);
        }

        if (oran <= 0 || oran > 100)
        {
            return new KrediHesapSonucu(false, "Faiz oranı %0 ile %100 arasında olmalıdır.", 0, 0, 0, 0);
        }

        if (vadeAy < 1 || vadeAy > 120)
        {
            return new KrediHesapSonucu(false, "Vade 1 ile 120 ay arasında olmalıdır.", 0, 0, 0, 0);
        }

        // Ödev formülü:
        // brutFaiz = ((Oran + (Oran * BSMV) + (Oran * KKDF)) / 100)
        double brutFaiz = (oran + (oran * krediTuru.BsmvOrani) + (oran * krediTuru.KkdfOrani)) / 100.0;
        double carpan = Math.Pow(1.0 + brutFaiz, vadeAy);
        double payda = carpan - 1.0;

        if (payda <= 0 || double.IsNaN(carpan) || double.IsInfinity(carpan))
        {
            return new KrediHesapSonucu(false, "Hesaplama yapılamadı, lütfen girdi değerlerini kontrol ediniz.", 0, 0, 0, 0);
        }

        // Aylık taksit formülü: ((carpan * brutFaiz) / payda) * tutar
        double aylikTaksit = ((carpan * brutFaiz) / payda) * tutar;
        double toplamOdeme = aylikTaksit * vadeAy;
        double toplamFaiz = toplamOdeme - tutar;

        return new KrediHesapSonucu(
            basarili: true,
            hataMesaji: string.Empty,
            aylikTaksit: aylikTaksit,
            toplamOdeme: toplamOdeme,
            toplamFaiz: toplamFaiz,
            brutFaizYuzde: brutFaiz * 100.0);
    }

    // VKİ hesaplama ve 8 kategoriye göre sınıflandırma
    public static VkiSonucu VkiHesapla(double kiloKg, double boyCm)
    {
        if (double.IsNaN(kiloKg) || double.IsInfinity(kiloKg) || kiloKg < 20 || kiloKg > 300)
        {
            return new VkiSonucu(false, "Kilo 20 ile 300 kg arasında olmalıdır.", 0, -1, "Geçersiz", string.Empty, "#DC2626");
        }

        if (double.IsNaN(boyCm) || double.IsInfinity(boyCm) || boyCm < 50 || boyCm > 250)
        {
            return new VkiSonucu(false, "Boy 50 ile 250 cm arasında olmalıdır.", 0, -1, "Geçersiz", string.Empty, "#DC2626");
        }

        // Formül: kilo / (boy/100)^2
        double boyMetre = boyCm / 100.0;
        double vki = kiloKg / (boyMetre * boyMetre);

        if (double.IsNaN(vki) || double.IsInfinity(vki))
        {
            return new VkiSonucu(false, "VKİ hesaplanamadı.", 0, -1, "Hata", string.Empty, "#DC2626");
        }

        // 8 Kategori sınıflandırması
        int indeks;
        string kategori;
        string aciklama;
        string renkHex;

        if (vki < 16.0)
        {
            indeks = 0;
            kategori = "İleri Düzeyde Zayıf";
            aciklama = "VKİ 16'nın altında; kilo almanız önerilir.";
            renkHex = "#1D4ED8";
        }
        else if (vki < 17.0)
        {
            indeks = 1;
            kategori = "Orta Düzeyde Zayıf";
            aciklama = "VKİ 16,00 - 16,99 aralığında.";
            renkHex = "#0369A1";
        }
        else if (vki < 18.5)
        {
            indeks = 2;
            kategori = "Hafif Düzeyde Zayıf";
            aciklama = "VKİ 17,00 - 18,49 aralığında.";
            renkHex = "#0F766E";
        }
        else if (vki < 25.0)
        {
            indeks = 3;
            kategori = "Normal Kilolu";
            aciklama = "VKİ 18,50 - 24,99 ideal sağlıklı aralıktasınız.";
            renkHex = "#15803D";
        }
        else if (vki < 30.0)
        {
            indeks = 4;
            kategori = "Hafif Şişman / Fazla Kilolu";
            aciklama = "VKİ 25,00 - 29,99 aralığında.";
            renkHex = "#B45309";
        }
        else if (vki < 35.0)
        {
            indeks = 5;
            kategori = "1. Derecede Obez";
            aciklama = "VKİ 30,00 - 34,99 aralığında.";
            renkHex = "#C2410C";
        }
        else if (vki < 40.0)
        {
            indeks = 6;
            kategori = "2. Derecede Obez";
            aciklama = "VKİ 35,00 - 39,99 aralığında.";
            renkHex = "#DC2626";
        }
        else
        {
            indeks = 7;
            kategori = "3. Derecede Obez / Morbid Obez";
            aciklama = "VKİ 40 ve üzerinde; tıbbi destek önerilir.";
            renkHex = "#991B1B";
        }

        return new VkiSonucu(true, string.Empty, vki, indeks, kategori, aciklama, renkHex);
    }

    // RGB bileşenlerinden #RRGGBB formatında hex renk kodu üretme
    public static string HexRenkOlustur(int kirmizi, int yesil, int mavi)
    {
        int r = Math.Clamp(kirmizi, 0, 255);
        int g = Math.Clamp(yesil, 0, 255);
        int b = Math.Clamp(mavi, 0, 255);
        return $"#{r:X2}{g:X2}{b:X2}";
    }

    // Açık renklerde siyah, koyu renklerde beyaz metin seçimi
    public static bool AcikRenkMi(int kirmizi, int yesil, int mavi)
    {
        int r = Math.Clamp(kirmizi, 0, 255);
        int g = Math.Clamp(yesil, 0, 255);
        int b = Math.Clamp(mavi, 0, 255);
        double parlaklik = (0.299 * r + 0.587 * g + 0.114 * b) / 255.0;
        return parlaklik >= 0.6;
    }
}
