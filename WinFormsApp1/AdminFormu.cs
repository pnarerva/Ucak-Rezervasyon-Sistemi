using System;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class AdminFormu : Form
    {
        public AdminFormu()
        {
            InitializeComponent();
        }

        private void AdminFormu_Load(object sender, EventArgs e)
        {
        }

        private void btnRezervasyonlariGoruntule_Click(object sender, EventArgs e)
        {
            RezervasyonlariGoruntuleFormu form = new RezervasyonlariGoruntuleFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void btnUcusEkle_Click(object sender, EventArgs e)
        {
            UcusEkleFormu form = new UcusEkleFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void btnUcusGuncelle_Click(object sender, EventArgs e)
        {
            UcusGuncelleSilFormu form = new UcusGuncelleSilFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void btnAdminEkle_Click(object sender, EventArgs e)
        {
            AdminEkleFormu form = new AdminEkleFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }
        private void btnKuponEkle_Click(object sender, EventArgs e)
        {
            KuponEkleFormu form = new KuponEkleFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }
        private void btnUcusGoruntule_Click(object sender, EventArgs e)
        {
            UcuslariGoruntuleFormu form = new UcuslariGoruntuleFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void btnUcakEkle_Click(object sender, EventArgs e)
        {
            UcakEkleFormu form = new UcakEkleFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void btnUcakGuncelle_Click(object sender, EventArgs e)
        {
            UcakGuncelleSilFormu form = new UcakGuncelleSilFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void btnKullaniciGoruntule_Click(object sender, EventArgs e)
        {
            KullanicilariGoruntuleFormu form = new KullanicilariGoruntuleFormu();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void btnUcakGoruntule_Click(object sender, EventArgs e)
        {
            UcaklariGoruntuleFormu form = new UcaklariGoruntuleFormu();
            this.Hide();
            form.ShowDialog();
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
                //Mevcut Admin formunu kapatıp ana sayfaya geri dönüyoruz.
                this.Close();

                AnaSayfa anaSayfa=new AnaSayfa();
                anaSayfa.Show();
            }
        }
    }
}