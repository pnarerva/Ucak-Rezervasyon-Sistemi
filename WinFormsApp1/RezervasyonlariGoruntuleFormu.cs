using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class RezervasyonlariGoruntuleFormu : Form
    {
        public RezervasyonlariGoruntuleFormu()
        {
            InitializeComponent();
            this.Text = "Tüm Rezervasyon Listesi (Yönetici)";
        }

        private void RezervasyonlariGoruntuleFormu_Load(object sender, EventArgs e)
        {
            TumRezervasyonlariListele();
        }

        private void TumRezervasyonlariListele()
        {
            try
            {
                Admin yonetici = new Admin();
                var hamListe = yonetici.TumRezervasyonlariGetir();
                var gridListesi = hamListe.Select(r => new
                {
                    No = r.Id,
                    Müşteri = r.Yolcu != null ? r.Yolcu.AdSoyad : "Bilinmiyor",

                    Kalkış = r.UcusBilgisi != null ? r.UcusBilgisi.KalkisYeri : "-",
                    Varış = r.UcusBilgisi != null ? r.UcusBilgisi.VarisYeri : "-",
                    Tarih = r.UcusBilgisi != null ? r.UcusBilgisi.KalkisZamani : DateTime.MinValue,
                    Koltuk = r.KoltukNo,
                    Fiyat = r.OdemeTutari,
                    Durum = r.AktifMi ? "Aktif" : "İPTAL EDİLDİ"
                }).ToList();

                dgvRezervasyonlar.DataSource = gridListesi;
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            dgvRezervasyonlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRezervasyonlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRezervasyonlar.ReadOnly = true;

            if (dgvRezervasyonlar.Columns["Fiyat"] != null)
                dgvRezervasyonlar.Columns["Fiyat"].DefaultCellStyle.Format = "C2";

            if (dgvRezervasyonlar.Columns["Tarih"] != null)
                dgvRezervasyonlar.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

            foreach (DataGridViewRow row in dgvRezervasyonlar.Rows)
            {
                if (row.Cells["Durum"].Value.ToString() == "İPTAL EDİLDİ")
                {
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        private void dgvRezervasyonlar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}