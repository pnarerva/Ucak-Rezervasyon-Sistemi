using System;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;
using System.Linq;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class UcusGuncelleSilFormu : Form
    {
        private Ucus _mevcutUcus;

        public UcusGuncelleSilFormu()
        {
            InitializeComponent();
            this.Text = "Uçuş Güncelleme ve Silme";
            dtpYeniKalkisZamani.Format = DateTimePickerFormat.Custom;
            dtpYeniKalkisZamani.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpYeniKalkisZamani.ShowUpDown = true;

            IslemAlanlariniKilitliYap(false);
        }

        private void IslemAlanlariniKilitliYap(bool durum)
        {
            txtYeniKalkisYeri.Enabled = durum;
            txtYeniVarisYeri.Enabled = durum;
            dtpYeniKalkisZamani.Enabled = durum;
            txtYeniFiyat.Enabled = durum;
            btnGuncelle.Enabled = durum;
            btnSil.Enabled = durum;
        }

        private void btnUcusBul_Click(object sender, EventArgs e)
        {
            string ucusNo = txtUcusNoBul.Text.Trim();

            if (string.IsNullOrEmpty(ucusNo))
            {
                MessageBox.Show("Lütfen Uçuş Numarası girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var tumUcuslar = Ucus.TumUcuslariGetir();
                _mevcutUcus = tumUcuslar.FirstOrDefault(u => u.UcusNo == ucusNo);

                if (_mevcutUcus != null)
                {
                    txtYeniKalkisYeri.Text = _mevcutUcus.KalkisYeri;
                    txtYeniVarisYeri.Text = _mevcutUcus.VarisYeri;
                    dtpYeniKalkisZamani.Value = _mevcutUcus.KalkisZamani;
                    txtYeniFiyat.Text = _mevcutUcus.TabanFiyat.ToString("N2");

                    IslemAlanlariniKilitliYap(true);
                    MessageBox.Show($"Uçuş ({ucusNo}) bulundu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    IslemAlanlariniKilitliYap(false);
                    MessageBox.Show("Uçuş bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_mevcutUcus == null) return;

            if (string.IsNullOrWhiteSpace(txtYeniKalkisYeri.Text) ||
                string.IsNullOrWhiteSpace(txtYeniVarisYeri.Text) ||
                !decimal.TryParse(txtYeniFiyat.Text, out decimal yeniFiyat))
            {
                MessageBox.Show("Lütfen alanları doğru doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _mevcutUcus.KalkisYeri = txtYeniKalkisYeri.Text.Trim();
                _mevcutUcus.VarisYeri = txtYeniVarisYeri.Text.Trim();
                _mevcutUcus.KalkisZamani = dtpYeniKalkisZamani.Value;
                _mevcutUcus.TabanFiyat = yeniFiyat;
                Admin yonetici = new Admin();
                yonetici.UcusGuncelle(_mevcutUcus);

                MessageBox.Show($"Uçuş saati ve bilgileri güncellendi.\nYeni Tarih/Saat: {_mevcutUcus.KalkisZamani:dd.MM.yyyy HH:mm}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_mevcutUcus == null) return;

            DialogResult cevap = MessageBox.Show(
                $"DİKKAT! {_mevcutUcus.UcusNo} numaralı uçuşu silmek üzeresiniz.\n\n" +
                "Bu işlem geri alınamaz. Onaylıyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    Admin yonetici = new Admin();
                    yonetici.UcusSil(_mevcutUcus.Id);

                    MessageBox.Show("Uçuş başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UcusGuncelleSilFormu_Load(object sender, EventArgs e)
        {
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}