# Market soğuk hava deposu • Süt ürünleri SKT uyarı sistemi

Visual Studio 2026 ve .NET 10 ile SutDeposu.sln dosyasını açın. Ctrl+F5 ile çalıştırın.

1. Mal kabul ekranında ürün adını, parti numarasını, adedi ve SKT’yi yıl, ay, gün sırasıyla girin.
2. Stok listesini açın. En yakın tarih öndedir. Tarih eşitse ilk giren önce çıkar.
3. Depo şefi ilk uygun partiyi e ile onaylar, h ile iptal eder. Süresi geçen ürün sevk edilemez.
4. Raporu açın. SKT’ye 0–3 gün kala sevk edilen adet, kurtarılan miktar olarak sayılır.

Örnek olarak 9 gün sonra süresi dolacak 30 peynir, 2 gün sonra süresi dolacak 12 süt ve tarihi dün geçmiş 8 yoğurt ekleyin. İlk onayda süt sevk edilir. Kalan 38 ürünün 8’i sevke kapalıdır.

Program bir ders uygulamasıdır. Görevler menüden seçilir. Veriler bellekte tutulur ve program kapanınca silinir.

![Sınıf diyagramı](SinifDiyagrami.png)
