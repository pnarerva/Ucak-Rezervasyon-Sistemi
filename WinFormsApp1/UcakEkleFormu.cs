using System;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class UcakEkleFormu : Form
    {
        public UcakEkleFormu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void UcakEkleFormu_Load(object sender, EventArgs e) { }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string model = txtModel.Text.Trim();
            string seriNo = txtSeriNo.Text.Trim();
            string ekoKapasiteStr = txtEkoKap.Text.Trim();
            string busKapasiteStr = txtBusKap.Text.Trim();

            if (string.IsNullOrEmpty(model) || string.IsNullOrEmpty(seriNo) ||
                string.IsNullOrEmpty(ekoKapasiteStr) || string.IsNullOrEmpty(busKapasiteStr))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(ekoKapasiteStr, out int ekoKapasite) || ekoKapasite < 0)
            {
                MessageBox.Show("Ekonomi kapasitesi geçerli bir sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(busKapasiteStr, out int busKapasite) || busKapasite < 0)
            {
                MessageBox.Show("Business kapasitesi geçerli bir sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ekoKapasite + busKapasite <= 0)
            {
                MessageBox.Show("Uçağın toplam kapasitesi 0 olamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ucak yeniUcak = new Ucak
                {
                    Model = model,
                    SeriNo = seriNo,
                    EkonomiKapasite = ekoKapasite,
                    BusinessKapasite = busKapasite,
                    AktifMi = true
                };

                Admin yonetici = new Admin();
                yonetici.UcakEkle(yeniUcak);

                MessageBox.Show($"Uçak Eklendi!\nModel: {model}\nSeri No: {seriNo}\nToplam Kapasite: {yeniUcak.ToplamKapasite}",
                                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}