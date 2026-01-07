using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class RezervasyonİptalFormu : Form
    {
        private readonly Musteri _mevcutMusteri;
        public RezervasyonİptalFormu(Musteri musteri)
        {
            InitializeComponent();
            _mevcutMusteri = musteri;
            this.Text = "Rezervasyon İptali";
        }

        private void RezervasyonİptalFormu_Load(object sender, EventArgs e)
        {
            MusteriRezervasyonlariniListele();
        }

        private void MusteriRezervasyonlariniListele()
        {
            try
            {
                var hamListe = _mevcutMusteri.GecmisUcuslariGetir();
                var aktifRezervasyonlar = hamListe.Where(r => 
                r.AktifMi &&
                r.UcusBilgisi != null &&
                r.UcusBilgisi.KalkisZamani > DateTime.Now).ToList();

                var gridListesi = aktifRezervasyonlar.Select(r => new
                {
                    No = r.Id,
                    Kalkış = r.UcusBilgisi != null ? r.UcusBilgisi.KalkisYeri : "-",
                    Varış = r.UcusBilgisi != null ? r.UcusBilgisi.VarisYeri : "-",
                    Tarih = r.UcusBilgisi != null ? r.UcusBilgisi.KalkisZamani : DateTime.MinValue,
                    Koltuk = r.KoltukNo,
                    Fiyat = r.OdemeTutari,
                    Durum = "Aktif"
                }).ToList();

                dgvRezervasyonListesi.DataSource = gridListesi;
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            dgvRezervasyonListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRezervasyonListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRezervasyonListesi.ReadOnly = true;
            dgvRezervasyonListesi.MultiSelect = false;

            if (dgvRezervasyonListesi.Columns["Fiyat"] != null)
                dgvRezervasyonListesi.Columns["Fiyat"].DefaultCellStyle.Format = "C2";

            if (dgvRezervasyonListesi.Columns["Tarih"] != null)
                dgvRezervasyonListesi.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }

        private void btnSecileniSil_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonListesi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen iptal etmek istediğiniz rezervasyonu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Seçili satırdan ID'yi alıyoruz.
            DataGridViewRow seciliSatir = dgvRezervasyonListesi.SelectedRows[0];
            int rezervasyonId = (int)seciliSatir.Cells["No"].Value;
            string kalkis = seciliSatir.Cells["Kalkış"].Value.ToString();
            string varis = seciliSatir.Cells["Varış"].Value.ToString();
            string tarih = seciliSatir.Cells["Tarih"].Value.ToString();

            DialogResult sonuc = MessageBox.Show(
                $"REZERVASYON İPTAL EDİLECEK!\n\n" +
                $"Kalkış: {kalkis}\n" +
                $"Varış: {varis}\n" +
                $"Tarih: {tarih}\n\n" +
                $"Bu işlemi onaylıyor musunuz?",
                "İptal Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                RezervasyonSil(rezervasyonId);
            }
        }

        private void RezervasyonSil(int rezervasyonId)
        {
            try
            {
                _mevcutMusteri.RezervasyonIptalEt(rezervasyonId);

                MessageBox.Show("Rezervasyon başarıyla iptal edildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //Listeyi güncelliyoruz.
                MusteriRezervasyonlariniListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvRezervasyonListesi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}