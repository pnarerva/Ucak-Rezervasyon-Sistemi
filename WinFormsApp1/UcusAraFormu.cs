using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq; 
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class UcusAraFormu : Form
    {
        private readonly Musteri _mevcutMusteri;

        public UcusAraFormu(Musteri musteri)
        {
            InitializeComponent();
            _mevcutMusteri = musteri ?? throw new ArgumentNullException(nameof(musteri));
            this.Text = $"Uçuş Arama - Hoşgeldiniz {_mevcutMusteri.AdSoyad}";
        }

        private void UcusAraFormu_Load(object sender, EventArgs e)
        {
            dtpTarih.MinDate = DateTime.Today;
            dtpTarih.Value = DateTime.Today;
            chkTarihFiltresi.Checked = false;
            dtpTarih.Enabled = false;

            GridAyarlariniYap();
        }

        private void chkTarihFiltresi_CheckedChanged(object sender, EventArgs e)
        {
            dtpTarih.Enabled = chkTarihFiltresi.Checked;
        }

        private void btnUcusAra_Click(object sender, EventArgs e)
        {
            UcuslariListele();
        }

        private void UcuslariListele()
        {
            try
            {
                string kalkisYeri = txtKalkisYeri.Text.Trim().ToLower(); //Büyük/küçük harf duyarsızlığı için kullanıyoruz.
                string varisYeri = txtVarisYeri.Text.Trim().ToLower();

                List<Ucus> tumUcuslar = Ucus.TumUcuslariGetir();
                var filtrelenmisListe = tumUcuslar.Where(u =>
                u.KalkisZamani > DateTime.Now &&
                    (string.IsNullOrEmpty(kalkisYeri) || u.KalkisYeri.ToLower().Contains(kalkisYeri)) &&
                    (string.IsNullOrEmpty(varisYeri) || u.VarisYeri.ToLower().Contains(varisYeri))
                );

                if (chkTarihFiltresi.Checked)
                {
                    DateTime secilenTarih = dtpTarih.Value.Date;
                    filtrelenmisListe = filtrelenmisListe.Where(u => u.KalkisZamani.Date == secilenTarih);
                }

                var sonucListesi = filtrelenmisListe.ToList();

                dgvSonuclar.DataSource = null;

                if (sonucListesi.Count > 0)
                {
                    dgvSonuclar.DataSource = sonucListesi;
                    FormatDataGrid();
                }
                else
                {
                    MessageBox.Show("Kriterlere uygun uçuş bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRezervasyonYap_Click(object sender, EventArgs e)
        {
            if (dgvSonuclar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir uçuş seçiniz.", "Uyarı");
                return;
            }
            int seciliIndex = dgvSonuclar.SelectedRows[0].Index;
            RezervasyonIsleminiBaslat(seciliIndex);
        }

        private void dgvSonuclar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            RezervasyonIsleminiBaslat(e.RowIndex);
        }

        private void RezervasyonIsleminiBaslat(int rowIndex)
        {
            try
            {
                if (dgvSonuclar.Rows[rowIndex].DataBoundItem is Ucus secilenUcus)
                {
                    int bosKoltuk = secilenUcus.Kapasite - secilenUcus.DoluKoltukSayisi;

                    if (bosKoltuk <= 0)
                    {
                        MessageBox.Show("Bu uçuş maalesef dolu!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    RezervasyonYapFormu rezervasyonFormu = new RezervasyonYapFormu(_mevcutMusteri, secilenUcus);

                    this.Hide();
                    var sonuc = rezervasyonFormu.ShowDialog();
                    this.Show();

                    if (sonuc == DialogResult.OK)
                    {
                        UcuslariListele();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seçim hatası: " + ex.Message);
                this.Show();
            }
        }

        private void GridAyarlariniYap()
        {
            dgvSonuclar.AutoGenerateColumns = true;
            dgvSonuclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSonuclar.MultiSelect = false;
            dgvSonuclar.ReadOnly = true;
            dgvSonuclar.AllowUserToAddRows = false;
        }

        private void FormatDataGrid()
        {
            //Görünmesini istemediğimiz teknik kolonları gizliyoruz.
            if (dgvSonuclar.Columns["Id"] != null) dgvSonuclar.Columns["Id"].Visible = false;
            if (dgvSonuclar.Columns["AtananUcak"] != null) dgvSonuclar.Columns["AtananUcak"].Visible = false;
            if (dgvSonuclar.Columns["AktifMi"] != null) dgvSonuclar.Columns["AktifMi"].Visible = false;
            if (dgvSonuclar.Columns["DoluKoltukSayisi"] != null) dgvSonuclar.Columns["DoluKoltukSayisi"].Visible = false;

            //Veritabanındaki ham taban fiyatı gizliyoruz.
            if (dgvSonuclar.Columns["TabanFiyat"] != null) dgvSonuclar.Columns["TabanFiyat"].Visible = false;

            //Dinamik hesaplanan fiyatı gösteriyoruz.
            if (dgvSonuclar.Columns["GuncelFiyat"] != null)
            {
                dgvSonuclar.Columns["GuncelFiyat"].HeaderText = "Bilet Fiyatı";
                dgvSonuclar.Columns["GuncelFiyat"].DefaultCellStyle.Format = "C2";
                dgvSonuclar.Columns["GuncelFiyat"].DisplayIndex = 4;
            }

            if (dgvSonuclar.Columns["UcusNo"] != null) dgvSonuclar.Columns["UcusNo"].HeaderText = "Uçuş No";
            if (dgvSonuclar.Columns["KalkisYeri"] != null) dgvSonuclar.Columns["KalkisYeri"].HeaderText = "Nereden";
            if (dgvSonuclar.Columns["VarisYeri"] != null) dgvSonuclar.Columns["VarisYeri"].HeaderText = "Nereye";

            if (dgvSonuclar.Columns["KalkisZamani"] != null)
            {
                dgvSonuclar.Columns["KalkisZamani"].HeaderText = "Uçuş Tarihi";
                dgvSonuclar.Columns["KalkisZamani"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }

            if (dgvSonuclar.Columns["Kapasite"] != null) dgvSonuclar.Columns["Kapasite"].HeaderText = "Kapasite";
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}