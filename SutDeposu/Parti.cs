using System;

namespace SutDeposu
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
            if (gun < 0) return "SÜRESİ GEÇTİ - Sevk yasak";
            if (gun == 0) return "KRİTİK - Bugün son gün";
            if (gun <= 3) return "KRİTİK - " + gun + " gün kaldı";
            return "Normal - " + gun + " gün kaldı";
        }
    }
}
