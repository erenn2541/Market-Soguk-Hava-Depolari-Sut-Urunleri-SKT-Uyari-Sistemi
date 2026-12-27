using System;
using System.Drawing;
using System.Windows.Forms;
using MarketSKT.Siniflar;

namespace MarketSKT
{
    public partial class AnaForm : Form
    {
        Depo depo = new Depo();
        Parti aday;
        bool onayBekliyor;

        public AnaForm()
        {
            InitializeComponent();
            MenuSec(btnKabul);
        }

        void MenuSec(Button secilen)
        {
            pnlKabul.Visible = secilen == btnKabul;
            pnlStok.Visible = secilen == btnStok;
            pnlSevk.Visible = secilen == btnSevk;
            pnlRapor.Visible = secilen == btnRapor;
            btnKabul.BackColor = btnStok.BackColor = Color.FromArgb(32, 61, 80);
            btnSevk.BackColor = btnRapor.BackColor = btnStok.BackColor;
            secilen.BackColor = Color.FromArgb(0, 112, 103);
            lblBilgi.Text = "";
        }

        private void btnKabul_Click(object sender, EventArgs e)
        {
            MenuSec(btnKabul);
            txtUrun.Focus();
        }

        // Boş veya harf içeren girişleri sayıya çevirmiyoruz.
        int Sayi(string metin)
        {
            if (metin == "") return 0;
            foreach (char c in metin)
                if (c < '0' || c > '9') return 0;
            return Convert.ToInt32(metin);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Parti p = new Parti();
            p.Urun = txtUrun.Text.Trim();
            p.No = txtNo.Text.Trim().ToUpper();
            p.Adet = Sayi(txtAdet.Text);
            int gun = Sayi(txtGun.Text);
            int ay = Sayi(txtAy.Text);
            int yil = Sayi(txtYil.Text);

            if (p.Urun == "" || p.No == "" || p.Adet == 0)
            {
                lblBilgi.Text = "Ürün ve parti numarasını doldurun. Adet sıfırdan büyük olmalı.";
                return;
            }
            if (yil < 1000 || ay < 1 || ay > 12 || gun < 1 || gun > DateTime.DaysInMonth(yil, ay))
            {
                lblBilgi.Text = "Geçerli bir gün, ay ve dört basamaklı yıl girin.";
                return;
            }
            p.Skt = new DateTime(yil, ay, gun);
            if (!depo.Ekle(p))
            {
                lblBilgi.Text = "Bu parti numarası zaten stokta.";
                return;
            }
            lblBilgi.Text = p.No + " kaydedildi. " + p.Durum();
            txtUrun.Clear();
            txtNo.Clear();
            txtAdet.Clear();
            txtGun.Clear();
            txtAy.Clear();
            txtYil.Clear();
            txtUrun.Focus();
        }

        private void btnStok_Click(object sender, EventArgs e)
        {
            MenuSec(btnStok);
            txtListe.Text = depo.Listele();
        }

        private void btnSevk_Click(object sender, EventArgs e)
        {
            MenuSec(btnSevk);
            aday = depo.Siradaki();
            onayBekliyor = false;
            btnOnay.Text = "Sevkiyatı onayla";
            btnOnay.Enabled = aday != null;
            btnIptal.Visible = false;
            if (aday == null)
                lblAday.Text = "Sevke uygun parti yok.";
            else
                lblAday.Text = aday.No + "   /   " + aday.Urun + "   /   " + aday.Adet
                    + " adet\r\nSKT: " + aday.Skt.ToString("dd.MM.yyyy") + "     " + aday.Durum();
        }

        private void btnOnay_Click(object sender, EventArgs e)
        {
            if (aday == null) return;
            if (!onayBekliyor)
            {
                onayBekliyor = true;
                btnIptal.Visible = true;
                btnOnay.Text = "Evet, sevk et";
                lblBilgi.Text = aday.No + " numaralı partinin tamamı reyona gönderilsin mi?";
                return;
            }

            string sonuc = "Parti artık uygun değil.";
            if (depo.SevkEt(aday))
                sonuc = aday.No + " sevk edildi. " + aday.Adet + " adet stoktan düşüldü.";
            btnSevk_Click(sender, e);
            lblBilgi.Text = sonuc;
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            btnSevk_Click(sender, e);
            lblBilgi.Text = "Sevk iptal edildi. Stok değişmedi.";
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            MenuSec(btnRapor);
            lblRapor.Text = depo.Rapor();
        }
    }
}
