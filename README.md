# Market Soğuk Hava Depoları Süt Ürünleri SKT Uyarı Sistemi

C# Windows Forms ders projesi. Visual Studio 2026'da **Market Soğuk Hava Depoları Süt Ürünleri SKT Uyarı Sistemi.sln** dosyasını açıp Ctrl+F5'e basın. .NET 10 ve .NET masaüstü geliştirme bileşeni gerekir.

[GitHub deposu](https://github.com/erenn2541/Market-Soguk-Hava-Depolari-Sut-Urunleri-SKT-Uyari-Sistemi)

![Stok ve uyarılar](Stok.png)

## Projenin gelişimi

1. **Konsol sürümü** ile parti kaydı, SKT sıralaması ve sevk hesabı denendi.
2. **Windows Forms sürümü** ile metin menüsü yerini Mal Kabul, Stok ve Uyarılar, Sevkiyat ve Rapor ekranlarına bıraktı.
3. **Class Library sürümü** ile stok ve tarih işlemleri arayüzden ayrıldı. Uygulama, kütüphaneyi proje başvurusu üzerinden kullanır.

## Çözüm yapısı

| Proje | Dosya | Görevi |
| --- | --- | --- |
| Windows Forms | [Program.cs](MarketSKT/Program.cs) | Ana pencereyi açar. |
| Windows Forms | [AnaForm.cs](MarketSKT/AnaForm.cs) | Girdileri kontrol eder, işlemleri başlatır ve sonuçları gösterir. |
| Market SKT class | [Parti.cs](Market%20SKT%20class/Parti.cs) | Ürün bilgilerini tutar, kalan günü ve SKT durumunu hesaplar. |
| Market SKT class | [Depo.cs](Market%20SKT%20class/Depo.cs) | Partileri sıralar, sevk edilecek partiyi seçer, stok ve kurtarılan miktarı hesaplar. |

Başlangıç projesi Windows Forms uygulamasıdır. Çözüm derlendiğinde **MarketSKT.Siniflar.dll** otomatik olarak oluşturulur. Kütüphane Windows Forms'a bağlı değildir.

## Menü

- **Mal Kabul** ekranında ürün, parti numarası, adet ve son kullanma tarihini girin. Stoktaki parti numarası ikinci kez kullanılamaz.
- **Stok ve Uyarılar** en erken SKT'yi başta gösterir. Tarih eşitse önce kaydedilen öndedir. Bugün dahil 0–3 gün kalan partiler kritiktir.
- **Sevkiyat** süresi geçmiş partileri atlar. Depo şefi, önerilen partinin tamamını “Sevkiyatı onayla” ve “Evet, sevk et” ile gönderir. “Vazgeç” işlemi iptal eder.
- **Rapor** depoda kalan, kritik, süresi geçen, sevk edilen ve kurtarılan adetleri gösterir. Kurtarılan adet, kritik süre içinde yapılan sevklerin toplamıdır.

## Örnek

9 gün sonra süresi dolacak 30 peynir, 2 gün sonra süresi dolacak 12 süt ve tarihi dün geçmiş 8 yoğurt ekleyin. İlk onayda süt sevk edilir. Kalan 38 ürünün 8'i sevke kapalıdır.

Veriler sadece program açıkken bellekte kalır. İşlemler menüden seçilir, kullanıcı girişi yoktur.

## Kontrol adımları

- Aynı parti numarasını ikinci kez girin. Yeni kayıt reddedilmelidir.
- 31 Şubat girin. Tarih uyarısı çıkmalıdır.
- Sevkiyatta Vazgeç seçeneğine basın. Sıradaki parti ve stok değişmemelidir.
- Aynı SKT ile iki parti girin. Önce girilen parti önce önerilmelidir.

![Sınıf diyagramı](SinifDiyagrami.png)
