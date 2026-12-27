# Market Soğuk Hava Depoları Süt Ürünleri SKT Uyarı Sistemi

C# Windows Forms ders projesi. Visual Studio 2026'da **Market Soğuk Hava Depoları Süt Ürünleri SKT Uyarı Sistemi.sln** dosyasını açıp Ctrl+F5'e basın. .NET 10 ve .NET masaüstü geliştirme bileşeni gerekir.

[GitHub deposu](https://github.com/erenn2541/Market-Soguk-Hava-Depolari-Sut-Urunleri-SKT-Uyari-Sistemi)

![Stok ve uyarılar](Stok.png)

## Menü

- **Mal Kabul** ekranında ürün, parti numarası, adet ve son kullanma tarihini girin. Stoktaki parti numarası ikinci kez kullanılamaz.
- **Stok ve Uyarılar** en erken SKT'yi başta gösterir. Tarih eşitse önce kaydedilen öndedir. Bugün dahil 0–3 gün kalan partiler kritiktir.
- **Sevkiyat** süresi geçmiş partileri atlar. Depo şefi, önerilen partinin tamamını “Sevkiyatı onayla” ve “Evet, sevk et” ile gönderir. “Vazgeç” işlemi iptal eder.
- **Rapor** depoda kalan, kritik, süresi geçen, sevk edilen ve kurtarılan adetleri gösterir. Kurtarılan adet, kritik süre içinde yapılan sevklerin toplamıdır.

## Örnek

9 gün sonra süresi dolacak 30 peynir, 2 gün sonra süresi dolacak 12 süt ve tarihi dün geçmiş 8 yoğurt ekleyin. İlk onayda süt sevk edilir. Kalan 38 ürünün 8'i sevke kapalıdır.

Veriler sadece program açıkken bellekte kalır. İşlemler menüden seçilir, kullanıcı girişi yoktur.

![Sınıf diyagramı](SinifDiyagrami.png)
