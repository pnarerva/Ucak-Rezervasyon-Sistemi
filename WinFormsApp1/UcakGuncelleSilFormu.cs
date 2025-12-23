using System;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;
using System.Linq;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class UcakGuncelleSilFormu : Form
    {
        private Ucak _mevcutUcak;

        public UcakGuncelleSilFormu()
        {
            InitializeComponent();
            this.Text = "Uçak Güncelleme ve Silme";
            this.StartPosition = FormStartPosition.CenterScreen;


            IslemAlanlariniKilitliYap(false);
        }

        private void UcakGuncelleSilFormu_Load(object sender, EventArgs e)
        {
        }

        private void IslemAlanlariniKilitliYap(bool durum)
        {
            txtSeriNo.Enabled = true;
            txtModel.Enabled = durum;
            txtEkoKap.Enabled = durum;
            txtBusKap.Enabled = durum;
            btnGuncelle.Enabled = durum;
            btnSil.Enabled = durum;
        }
        private void btnBul_Click(object sender, EventArgs e)
        {
            string arananSeriNo = txtSeriNo.Text.Trim(); 

            if (string.IsNullOrEmpty(arananSeriNo))
            {
                MessageBox.Show("Lütfen aranacak uçağın Seri Numarasını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //Uçak sınıfından tüm uçakları çekip seri numarasına göre arıyoruz.
                var tumUcaklar = Ucak.TumUcaklariGetir();
                _mevcutUcak = tumUcaklar.FirstOrDefault(u => u.SeriNo.Equals(arananSeriNo, StringComparison.OrdinalIgnoreCase));

                if (_mevcutUcak != null)
                {
                    //Bulunan bilgileri kutulara dolduruyoruz.
                    txtModel.Text = _mevcutUcak.Model;
                    txtSeriNo.Text = _mevcutUcak.SeriNo;
                    txtEkoKap.Text = _mevcutUcak.EkonomiKapasite.ToString();
                    txtBusKap.Text = _mevcutUcak.BusinessKapasite.ToString();

                    IslemAlanlariniKilitliYap(true);
                    MessageBox.Show($"Uçak bulundu: {_mevcutUcak.Model} ({_mevcutUcak.SeriNo})", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    IslemAlanlariniKilitliYap(false);
                    MessageBox.Show("Bu seri numarasına sahip uçak bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_mevcutUcak == null) return;

            string yeniModel = txtModel.Text.Trim();
            string yeniSeriNo = txtSeriNo.Text.Trim();
            string ekoStr = txtEkoKap.Text.Trim();
            string busStr = txtBusKap.Text.Trim();

            if (string.IsNullOrEmpty(yeniModel) || string.IsNullOrEmpty(yeniSeriNo) ||
                string.IsNullOrEmpty(ekoStr) || string.IsNullOrEmpty(busStr))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(ekoStr, out int yeniEko) || yeniEko < 0 ||
                !int.TryParse(busStr, out int yeniBus) || yeniBus < 0)
            {
                MessageBox.Show("Kapasite değerleri geçerli sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //Nesne üzerindeki değerleri güncelliyoruz.
                _mevcutUcak.Model = yeniModel;
                _mevcutUcak.SeriNo = yeniSeriNo;
                _mevcutUcak.EkonomiKapasite = yeniEko;
                _mevcutUcak.BusinessKapasite = yeniBus;
                _mevcutUcak.ToplamKapasite = yeniBus + yeniEko;
                //Admin yetkisiyle veritabanına kaydediyoruz.
                Admin yonetici = new Admin();
                yonetici.UcakGuncelle(_mevcutUcak);

                MessageBox.Show("Uçak bilgileri başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_mevcutUcak == null) return;

            DialogResult cevap = MessageBox.Show(
                $"DİKKAT! {_mevcutUcak.SeriNo} seri numaralı uçağı silmek üzeresiniz.\n\n" +
                "Eğer bu uçağa tanımlı GELECEK UÇUŞLAR varsa hata alabilirsiniz.\n" +
                "Onaylıyor musunuz?",
                "Uçak Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    Admin yonetici = new Admin();
                    yonetici.UcakSil(_mevcutUcak.Id);

                    MessageBox.Show("Uçak sistemden silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}