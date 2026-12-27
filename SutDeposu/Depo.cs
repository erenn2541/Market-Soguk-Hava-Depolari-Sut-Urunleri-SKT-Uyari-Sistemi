using System;
using System.Collections.Generic;

namespace SutDeposu
{
    public class Depo
    {
        private List<Parti> partiler = new List<Parti>();
        private int kurtarilan = 0;
        private int sevkEdilen = 0;

        public bool KayitVar(string no)
        {
            foreach (Parti p in partiler)
                if (p.No == no) return true;
            return false;
        }

        public void Ekle(Parti yeni)
        {
            partiler.Add(yeni);

            // Yeni partiyi doğru yere kadar sola kaydır.
            // Tarihler eşitse önce gelen parti önde kalır.
            int i = partiler.Count - 1;
            while (i > 0 && partiler[i - 1].Skt > yeni.Skt)
            {
                partiler[i] = partiler[i - 1];
                i--;
            }
            partiler[i] = yeni;
            Console.WriteLine("Kaydedildi. " + yeni.Durum());
        }

        public void Listele()
        {
            if (partiler.Count == 0) Console.WriteLine("Depo boş.");
            foreach (Parti p in partiler)
            {
                Console.WriteLine(p.No + " | " + p.Urun + " | " + p.Adet
                    + " adet | " + p.Skt.ToShortDateString() + " | " + p.Durum());
            }
        }

        public void SevkEt()
        {
            Listele();
            foreach (Parti p in partiler)
            {
                int gun = p.KalanGun();
                if (gun >= 0)
                {
                    Console.Write("Reyona sevk onayı: " + p.No + " (e/h)? ");
                    string cevap = Console.ReadLine();
                    if (cevap == "e" || cevap == "E")
                    {
                        sevkEdilen += p.Adet;
                        if (gun <= 3) kurtarilan += p.Adet;
                        partiler.Remove(p);
                        Console.WriteLine(p.Adet + " adet stoktan düşüldü.");
                    }
                    else Console.WriteLine("Sevk iptal edildi.");
                    return;
                }
            }
            Console.WriteLine("Sevke uygun parti yok.");
        }

        public void Rapor()
        {
            int stok = 0;
            int gecmis = 0;
            foreach (Parti p in partiler)
            {
                stok += p.Adet;
                if (p.KalanGun() < 0) gecmis += p.Adet;
            }
            Console.WriteLine("Depoda kalan: " + stok + " adet");
            Console.WriteLine("Stok içinde süresi geçen: " + gecmis + " adet");
            Console.WriteLine("Reyona sevk edilen: " + sevkEdilen + " adet");
            Console.WriteLine("Kurtarılan (kritik sevk): " + kurtarilan + " adet");
        }
    }
}
