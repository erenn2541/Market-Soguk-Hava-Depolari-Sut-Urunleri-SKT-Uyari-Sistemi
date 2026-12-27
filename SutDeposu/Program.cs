using System;

namespace SutDeposu
{
    class Program
    {
        static int SayiAl(string mesaj, int enFazla)
        {
            while (true)
            {
                Console.Write(mesaj);
                string giris = Console.ReadLine();
                bool uygun = giris.Length > 0 && giris.Length <= 6;
                foreach (char harf in giris)
                    if (harf < '0' || harf > '9') uygun = false;

                if (uygun)
                {
                    int sayi = Convert.ToInt32(giris);
                    if (sayi > 0 && sayi <= enFazla) return sayi;
                }
                Console.WriteLine("1 ile " + enFazla + " arasında sayı girin.");
            }
        }

        static void MalKabul(Depo depo)
        {
            Parti p = new Parti();
            Console.Write("Ürün adı: ");
            p.Urun = Console.ReadLine().Trim();
            Console.Write("Parti no: ");
            p.No = Console.ReadLine().Trim();
            if (p.Urun == "" || p.No == "" || depo.KayitVar(p.No))
            {
                Console.WriteLine("Boş bilgi veya tekrarlanan parti no.");
                return;
            }
            p.Adet = SayiAl("Miktar (adet): ", 999999);
            int yil = SayiAl("SKT yıl: ", 9999);
            int ay = SayiAl("Ay: ", 12);
            int gun = SayiAl("Gün: ", DateTime.DaysInMonth(yil, ay));
            p.Skt = new DateTime(yil, ay, gun);
            depo.Ekle(p);
        }

        static void Main()
        {
            Depo depo = new Depo();
            Console.WriteLine("SÜT ÜRÜNLERİ | SKT UYARI SİSTEMİ");
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Mal kabul görevlisi: Parti ekle");
                Console.WriteLine("2 - Stok ve SKT uyarıları");
                Console.WriteLine("3 - Depo şefi: Sevkiyat onayı");
                Console.WriteLine("4 - Stok ve kurtarılan ürün raporu");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçim: ");
                string secim = Console.ReadLine();
                if (secim == "0" || secim == null) return;
                else if (secim == "1") MalKabul(depo);
                else if (secim == "2") depo.Listele();
                else if (secim == "3") depo.SevkEt();
                else if (secim == "4") depo.Rapor();
                else Console.WriteLine("Geçersiz seçim.");
            }
        }
    }
}
