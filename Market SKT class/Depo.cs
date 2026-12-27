using System;
using System.Collections.Generic;

namespace MarketSKT.Siniflar
{
    public class Depo
    {
        private List<Parti> partiler = new List<Parti>();
        private int kurtarilan = 0;
        private int sevkEdilen = 0;

        public bool Ekle(Parti yeni)
        {
            foreach (Parti p in partiler)
                if (p.No == yeni.No) return false;

            // Tarihler eşitse ilk gelen parti önde kalır.
            partiler.Add(yeni);
            int i = partiler.Count - 1;
            while (i > 0 && partiler[i - 1].Skt > yeni.Skt)
            {
                partiler[i] = partiler[i - 1];
                i--;
            }
            partiler[i] = yeni;
            return true;
        }

        public string Listele()
        {
            if (partiler.Count == 0) return "Henüz kayıt yok. Mal Kabul menüsünden parti ekleyin.";
            string liste = "";
            foreach (Parti p in partiler)
            {
                liste += p.No.PadRight(13) + p.Urun.PadRight(21)
                    + p.Adet.ToString().PadLeft(6) + "    "
                    + p.Skt.ToString("dd.MM.yyyy") + "    " + p.Durum() + "\r\n\r\n";
            }
            return liste;
        }

        public Parti Siradaki()
        {
            foreach (Parti p in partiler)
                if (p.KalanGun() >= 0) return p;
            return null;
        }

        public bool SevkEt(Parti p)
        {
            if (p == null || p != Siradaki()) return false;
            sevkEdilen += p.Adet;
            if (p.KalanGun() <= 3) kurtarilan += p.Adet;
            partiler.Remove(p);
            return true;
        }

        public string Rapor()
        {
            int stok = 0;
            int gecmis = 0;
            int kritik = 0;
            foreach (Parti p in partiler)
            {
                stok += p.Adet;
                if (p.KalanGun() < 0) gecmis += p.Adet;
                else if (p.KalanGun() <= 3) kritik += p.Adet;
            }
            return "Depoda kalan: " + stok + " adet\r\n\r\n"
                + "Stokta kritik: " + kritik + " adet\r\n"
                + "Stokta süresi geçen: " + gecmis + " adet\r\n\r\n"
                + "Reyona sevk edilen: " + sevkEdilen + " adet\r\n"
                + "Kurtarılan: " + kurtarilan + " adet";
        }
    }
}
