using System;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class MusteriGiris : Form
    {
        public MusteriGiris()
        {
            InitializeComponent();
            this.Text = "Müşteri Giriş Ekranı";
        }

        private void btnMusteriGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtMusteriTcNo.Text.Trim();
            string sifre = txtMusteriSifre.Text.Trim();

            //Boş alan bırakılmış mı diye kontrol ediyoruz.
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Kullanıcı Adı ve Şifre alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            { 
                Musteri islemci = new Musteri();
                Musteri girisYapan = (Musteri)islemci.GirisYap(kullaniciAdi, sifre);

                if (girisYapan != null)
                {
                    MessageBox.Show($"Hoş geldiniz, {girisYapan.AdSoyad}!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //Giriş yapan müşteri nesnesini Müşteri Paneline taşıyoruz.
                    MusteriFormu musteriPaneli = new MusteriFormu(girisYapan);
                    musteriPaneli.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Geçersiz Kullanıcı Adı veya Şifre.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MusteriGiris_Load(object sender, EventArgs e)
        {

        }
    }
}