using System;

namespace MarketSKT.Siniflar
{
    public class Parti
    {
        public string Urun { get; set; }
        public string No { get; set; }
        public int Adet { get; set; }
        public DateTime Skt { get; set; }

        public int KalanGun()
        {
            return (Skt - DateTime.Today).Days;
        }

        public string Durum()
        {
            int gun = KalanGun();
            if (gun < 0) return "Süresi geçti / Sevk yok";
            if (gun == 0) return "Kritik / Bugün son gün";
            if (gun <= 3) return "Kritik / " + gun + " gün kaldı";
            return "Normal - " + gun + " gün kaldı";
        }
    }
}
