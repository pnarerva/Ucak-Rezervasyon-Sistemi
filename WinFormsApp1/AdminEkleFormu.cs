using System;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class AdminEkleFormu : Form
    {
        public AdminEkleFormu()
        {
            InitializeComponent();
            this.Text = "Yeni Admin Ekle";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void AdminEkleFormu_Load(object sender, EventArgs e)
        {
            //Girilen şifreyi yıldızlı olarak gösterir.
            txtSifre.PasswordChar = '*';
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string kAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sifre.Length < 4) //Şifrenin haneden az olmasına izin vermiyoruz güvenlik için.
            {
                MessageBox.Show("Şifre güvenliği için en az 4 karakter giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Admin islemci = new Admin();
                islemci.YeniAdminEkle(kAdi, sifre);
                MessageBox.Show($"Yönetici '{kAdi}' sisteme eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}