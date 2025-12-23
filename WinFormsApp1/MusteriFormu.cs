using System;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class MusteriFormu : Form
    {
        private readonly Musteri _mevcutMusteri;


        public MusteriFormu(Musteri musteri)
        {
            InitializeComponent();
            _mevcutMusteri = musteri;
            this.Text = $"Müşteri Paneli - Hoşgeldiniz {_mevcutMusteri.AdSoyad}";
        }

        private void MusteriFormu_Load(object sender, EventArgs e)
        {
        }

        private void btnUcusAra_Click(object sender, EventArgs e)
        {
            UcusAraFormu ucusAraFormu = new UcusAraFormu(_mevcutMusteri);
            this.Hide();
            ucusAraFormu.ShowDialog();
            this.Show();
        }

        private void btnRezervasyonlariGoruntule_Click(object sender, EventArgs e)
        {
            MusteriRezervasyonGoruntuleFormu rezervasyonFormu = new MusteriRezervasyonGoruntuleFormu(_mevcutMusteri);
            this.Hide();
            rezervasyonFormu.ShowDialog();
            this.Show();
        }

        private void btnRezervasyonİptalEt_Click(object sender, EventArgs e)
        {
            RezervasyonİptalFormu iptalFormu = new RezervasyonİptalFormu(_mevcutMusteri);
            this.Hide();
            iptalFormu.ShowDialog();
            this.Show();
        }
        private void btnRezervasyonOlustur_Click(object sender, EventArgs e)
        {
            RezervasyonYapFormu rezervasyonYap = new RezervasyonYapFormu(_mevcutMusteri, null);
            this.Hide();
            rezervasyonYap.ShowDialog();
            this.Show();
        }
        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show(
                "Oturumu kapatmak istediğinize emin misiniz?",
                "Çıkış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                this.Close();
                AnaSayfa anaSayfa = new AnaSayfa();
                anaSayfa.Show();
            }
        }
    }
}