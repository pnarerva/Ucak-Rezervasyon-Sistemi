using System;
using System.Data;
using System.Linq; // LINQ sorguları için gerekli
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class MusteriRezervasyonGoruntuleFormu : Form
    {
        private readonly Musteri _mevcutMusteri;

        public MusteriRezervasyonGoruntuleFormu(Musteri musteri)
        {
            InitializeComponent();
            _mevcutMusteri = musteri;
            this.Text = "Rezervasyonlarım";
        }

        private void MusteriRezervasyonGoruntuleFormu_Load(object sender, EventArgs e)
        {
            RezervasyonlarimiListele();
        }
        private void RezervasyonlarimiListele()
        {
            try
            {
                var hamListe = _mevcutMusteri.GecmisUcuslariGetir();
                var aktifRezervasyonlar = hamListe.Where(r => r.AktifMi == true).ToList(); //Sadece iptal edilmemiş rezervasyonları getiriyoruz.
                var gridListesi = aktifRezervasyonlar.Select(r => new
                {
                    No = r.Id,
                    Kalkış = r.UcusBilgisi != null ? r.UcusBilgisi.KalkisYeri : "-",
                    Varış = r.UcusBilgisi != null ? r.UcusBilgisi.VarisYeri : "-",
                    Tarih = r.UcusBilgisi != null ? r.UcusBilgisi.KalkisZamani : DateTime.MinValue,
                    Koltuk = r.KoltukNo,
                    Fiyat = r.OdemeTutari,
                    Durum = r.UcusBilgisi.KalkisZamani < DateTime.Now ? "Tamamlandı" : "Aktif"

                }).OrderByDescending(x => x.Tarih).ToList(); //Veritabanından aldığımız aktif rezervasyonları tarihe göre sıralıyoruz ve tarihi geçenlerin aktiflik durumuna "Tamamlandı" diyoruz.

                dgvRezervasyonlarim.DataSource = gridListesi;
                FormatGrid();
                SatirlariRenklendir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void SatirlariRenklendir()
        {
            foreach (DataGridViewRow row in dgvRezervasyonlarim.Rows)
            {
                var durumHucre = row.Cells["Durum"].Value;

                if (durumHucre != null)
                {
                    string durum = durumHucre.ToString(); 
                    //Tamamlananları gri, aktif olanları açık yeşil gösteriyoruz.
                    if (durum == "Tamamlandı")
                    {
                        row.DefaultCellStyle.BackColor = Color.Gray;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }

                    else 
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen; 
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }

        private void FormatGrid()
        {
            dgvRezervasyonlarim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRezervasyonlarim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRezervasyonlarim.ReadOnly = true;
            dgvRezervasyonlarim.MultiSelect = false; 

            if (dgvRezervasyonlarim.Columns["No"] != null)
                dgvRezervasyonlarim.Columns["No"].Width = 50;

            if (dgvRezervasyonlarim.Columns["Fiyat"] != null)
                dgvRezervasyonlarim.Columns["Fiyat"].DefaultCellStyle.Format = "C2";

            if (dgvRezervasyonlarim.Columns["Tarih"] != null)
                dgvRezervasyonlarim.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}