using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class KuponEkleFormu : Form
    {
        public KuponEkleFormu()
        {
            InitializeComponent();
        }

        private void KuponEkleFormu_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKuponKodu.Text))
            {
                MessageBox.Show("Kupon kodu boş olamaz.");
                return;
            }

            try
            {   //Eğer girilenlerde bir sıkıntı yoksa kupon sınıfının Ekle methodunu çağırarak girilen bilgileri yolluyoruz.
                Kupon.Ekle(
                    txtKuponKodu.Text.Trim(),
                    numYuzde.Value,
                    numTutar.Value,
                    dtpTarih.Value
                );

                MessageBox.Show("Kupon başarıyla eklendi!", "Başarılı");
                ListeyiYenile();
                txtKuponKodu.Clear();
                numYuzde.Value = 0;
                numTutar.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void ListeyiYenile()
        {
            using (var db = new UygulamaDbContext())
            {
                var kuponListesi = db.Kuponlar
                                     .OrderByDescending(k => k.Id)
                                     .ToList();

                dgvKuponlar.DataSource = kuponListesi;

                if (dgvKuponlar.Columns["Kod"] != null)
                    dgvKuponlar.Columns["Kod"].HeaderText = "Kupon Kodu";

                if (dgvKuponlar.Columns["YuzdeIndirim"] != null)
                    dgvKuponlar.Columns["YuzdeIndirim"].HeaderText = "İndirim Oranı (%)";

                if (dgvKuponlar.Columns["TutarIndirim"] != null)
                    dgvKuponlar.Columns["TutarIndirim"].HeaderText = "Sabit İndirim (TL)";

                if (dgvKuponlar.Columns["SonKullanmaTarihi"] != null)
                    dgvKuponlar.Columns["SonKullanmaTarihi"].HeaderText = "Son Kullanma Tarihi";

                if (dgvKuponlar.Columns["AktifMi"] != null)
                    dgvKuponlar.Columns["AktifMi"].HeaderText = "Aktiflik Durumu";

                if (dgvKuponlar.Columns["Id"] != null)
                    dgvKuponlar.Columns["Id"].Visible = false;
            }
        }
        

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
