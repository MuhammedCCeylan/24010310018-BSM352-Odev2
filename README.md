# BSM352 Görsel Programlama - Ödev 2

**Ad Soyad:** Muhammed Can Ceylan  
**Öğrenci No:** 24010310018  
**Bölüm:** Bartın Üniversitesi - Bilgisayar Mühendisliği  

---

## Proje Hakkında
Bu proje, Bartın Üniversitesi Bilgisayar Mühendisliği Bölümü **BSM352 Görsel Programlama** dersi 2. Ödevi kapsamında .NET MAUI platformu kullanılarak geliştirilmiş, Açık ve Koyu tema destekli çok sayfalı masaüstü ve mobil uygulamadır.

### Sayfalar ve Modüller
1. **Ana Sayfa (`Bsm352Odev2/Views/AnaSayfaPage.xaml`):** Öğrenci bilgileri (ad, soyad, öğrenci numarası, bölüm), profil fotoğrafı (`Image`) ve sayfa yönlendirme butonları.
2. **Kredi Hesaplama (`Bsm352Odev2/Views/KrediHesaplamaPage.xaml`):** Kredi türü seçimi (`Picker` — İhtiyaç, Konut, Taşıt, Ticari), kredi tutarı ve faiz oranı (`Entry`), vade süresi (`Slider` + `Label`), hesapla butonu (`Button`) ve KKDF/BSMV vergileri dahil aylık taksit ve toplam ödeme hesabı.
3. **Vücut Kitle İndeksi (`Bsm352Odev2/Views/VkiHesaplamaPage.xaml`):** Kilo ve boy sürgüleri (`Slider` + `Label`) değiştikçe dinamik/anlık VKİ hesabı, renkli gösterge çubuğu ve 8 kademeli DSÖ kategori sınıflandırması.
4. **Renk Seçici (`Bsm352Odev2/Views/RenkSeciciPage.xaml`):** Kırmızı, Yeşil ve Mavi sürgüleri (`Slider`) ile dinamik sayfa arka planı güncellemesi, `#RRGGBB` renk kodu üretimi, panoya kopyalama (`Clipboard` + `DisplayAlert`) ve rastgele renk oluşturma.

### Yardımcı Sınıf
- `Bsm352Odev2/Helpers/HesaplamaYardimcisi.cs`: Kredi formülleri, vergi oranları, VKİ hesaplama/sınıflandırma ve RGB-Hex renk dönüşümlerini içeren yardımcı sınıf.

### Nasıl Çalıştırılır?
Visual Studio (`Bsm352Odev2.slnx` dosyasını açarak) veya .NET CLI ile:

```bash
# Projeyi derleme
dotnet build Bsm352Odev2/Bsm352Odev2.csproj

# Windows masaüstü uygulamasını çalıştırma
dotnet run --project Bsm352Odev2/Bsm352Odev2.csproj -f net10.0-windows10.0.19041.0
```
