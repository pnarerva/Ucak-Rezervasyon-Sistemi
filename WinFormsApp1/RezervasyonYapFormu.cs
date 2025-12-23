using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class RezervasyonYapFormu : Form
    {
        private readonly Musteri _musteri;
        private Ucus _secilenUcus;
        private string _secilenKoltukNumarasi = null;
        private bool _isBusinessSecildi = false;

        private decimal _aktifYuzdeIndirim = 0;
        private decimal _aktifTutarIndirim = 0;
        private string _aktifKuponKodu = "";
        public RezervasyonYapFormu(Musteri musteri, Ucus ucus)
        {
            InitializeComponent();
            _musteri = musteri;
            _secilenUcus = ucus;
            this.Text = "Rezervasyon Tamamlama";
        }

        private void RezervasyonYapFormu_Load(object sender, EventArgs e)
        {
            GridAyarlariniYap();
            UcusListesiniDoldur();

            if (_secilenUcus != null)
            {
                SeciliUcusuTablodaIsaretle();
                FormuDoldur();
            }
        }

        private void btnKuponUygula_Click(object sender, EventArgs e)
        {
            string girilenKod = txtKuponKodu.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(girilenKod))
            {
                MessageBox.Show("Lütfen bir kupon kodu giriniz.");
                return;
            }

            Kupon bulunanKupon = Kupon.Bul(girilenKod);

            if (bulunanKupon != null)
            {
                using (var db = new UygulamaDbContext())
                {
                    //Bu müşteri, bu kuponu daha önce herhangi bir rezervasyonda kullanmış mı diye kontrol ediyoruz.
                    bool kullanilmisMi = db.Rezervasyonlar.Any(r => r.MusteriId == _musteri.Id && r.KuponId == bulunanKupon.Id);

                    if (kullanilmisMi)
                    {
                        MessageBox.Show("Bu kupon kodunu daha önce kullandınız! Her müşteri kuponu sadece bir kez kullanabilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        _aktifYuzdeIndirim = 0;
                        _aktifTutarIndirim = 0;
                        _aktifKuponKodu = "";
                        txtKuponKodu.Clear();
                        FormuDoldur();
                        return; 
                    }
                }

                _aktifYuzdeIndirim = bulunanKupon.YuzdeIndirim;
                _aktifTutarIndirim = bulunanKupon.TutarIndirim;
                _aktifKuponKodu = bulunanKupon.Kod;

                MessageBox.Show($"Kupon uygulandı: {bulunanKupon.Kod}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _aktifYuzdeIndirim = 0;
                _aktifTutarIndirim = 0;
                _aktifKuponKodu = "";
                MessageBox.Show("Böyle bir kupon bulunamadı veya süresi dolmuş.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            FormuDoldur();
        }

        private void btnKoltukSec_Click(object sender, EventArgs e)
        {
            if (_secilenUcus == null)
            {
                MessageBox.Show("Lütfen önce listeden bir uçuş seçiniz.");
                return;
            }

            var ucak = _secilenUcus.AtananUcak;
            if (ucak == null)
            {
                MessageBox.Show("Bu uçuşa atanmış bir uçak bulunamadı.");
                return;
            }

            KoltukSecimFormu frm = new KoltukSecimFormu(
                _secilenUcus.Id,
                ucak.BusinessKapasite,
                ucak.EkonomiKapasite
            );

            DialogResult sonuc = frm.ShowDialog();

            if (sonuc == DialogResult.OK)
            {
                _secilenKoltukNumarasi = frm.SecilenKoltukNo;
                _isBusinessSecildi = SinifHesapla(_secilenKoltukNumarasi, ucak.BusinessKapasite);

                string sinifMetni = _isBusinessSecildi ? "Business Class" : "Ekonomi";
                lblSecilenKoltukNo.Text = $"Seçtiğiniz Koltuk: {_secilenKoltukNumarasi} ({sinifMetni})";
                lblSecilenKoltukNo.ForeColor = _isBusinessSecildi ? Color.Goldenrod : Color.DarkGreen;

                FormuDoldur();
            }
        }

        private bool SinifHesapla(string koltukNo, int businessKapasite) //Seçilen koltuk numarasının business mı ekonomi mi olduğuna karar verir.
        {
            string sadeceRakamlar = "";
            foreach (char karakter in koltukNo)
            {
                if (char.IsDigit(karakter)) sadeceRakamlar += karakter;
            }

            if (int.TryParse(sadeceRakamlar, out int siraNo))
            {
                int businessSiraSayisi = (int)Math.Ceiling((double)businessKapasite / 4);
                return siraNo <= businessSiraSayisi;
            }
            return false;
        }
        private void btnRezervasyonKaydet_Click(object sender, EventArgs e)
        {
            if (_secilenUcus == null)
            {
                MessageBox.Show("Lütfen bir uçuş seçiniz.");
                return;
            }

            if (string.IsNullOrEmpty(_secilenKoltukNumarasi))
            {
                MessageBox.Show("Lütfen koltuk seçiniz.");
                return;
            }

            try
            {
                decimal odenecekTutar = _secilenUcus.DinamikFiyatHesapla(
                    _isBusinessSecildi,
                    _aktifYuzdeIndirim,
                    _aktifTutarIndirim
                );
                
                int? kullanilanKuponId = null;
                if (!string.IsNullOrEmpty(_aktifKuponKodu))
                {
                    var kpn = Kupon.Bul(_aktifKuponKodu);
                    if (kpn != null) kullanilanKuponId = kpn.Id;
                }

                _musteri.RezervasyonYap(_secilenUcus, _secilenKoltukNumarasi, _isBusinessSecildi, odenecekTutar, kullanilanKuponId);

                MessageBox.Show(
                    $"REZERVASYON TAMAMLANDI!\n\n" +
                    $"Koltuk: {_secilenKoltukNumarasi}\n" +
                    $"Tutar: {odenecekTutar:C2}\n" + 
                    $"İyi uçuşlar dileriz.",
                    "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem Başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormuDoldur()
        {
            if (_secilenUcus == null)
            {
                lblUcusDetay.Text = "Lütfen listeden bir uçuş seçiniz.";
                btnRezervasyonKaydet.Enabled = false;
                btnKoltukSec.Enabled = false;
                return;
            }

            btnKoltukSec.Enabled = true;

            decimal guncelFiyat = _secilenUcus.DinamikFiyatHesapla(
                _isBusinessSecildi,
                _aktifYuzdeIndirim,
                _aktifTutarIndirim
            );

            int toplamKapasite = _secilenUcus.AtananUcak != null ? _secilenUcus.AtananUcak.ToplamKapasite : 0;
            int bosKoltukSayisi = toplamKapasite - _secilenUcus.DoluKoltukSayisi;

            string sinifAdi = _isBusinessSecildi ? "Business Class" : "Ekonomi";

            if (string.IsNullOrEmpty(_secilenKoltukNumarasi))
            {
                sinifAdi = "(Koltuk Seçiniz)";
                guncelFiyat = _secilenUcus.DinamikFiyatHesapla(false, _aktifYuzdeIndirim, _aktifTutarIndirim);
            }

            string kuponMetni = string.IsNullOrEmpty(_aktifKuponKodu) ? "Yok" : _aktifKuponKodu;

            lblUcusDetayi.Text =
                $"SEÇİLEN UÇUŞ DETAYLARI:\n" +
                $"✈ {_secilenUcus.KalkisYeri} -> {_secilenUcus.VarisYeri}\n" +
                $"📅 Tarih: {_secilenUcus.KalkisZamani:dd.MM.yyyy HH:mm}\n" +
                $"💺 Uçak: {(_secilenUcus.AtananUcak != null ? _secilenUcus.AtananUcak.Model : "Belirsiz")}\n" +
                $"🎫 Sınıf: {sinifAdi}\n" +
                $"🎟 Kupon: {kuponMetni}\n" +
                $"💰 Bilet Fiyatı: {guncelFiyat:C2}\n" +
                $"📉 Kalan Boş Koltuk: {bosKoltukSayisi}";

            if (bosKoltukSayisi > 0)
            {
                btnRezervasyonKaydet.Enabled = true;
                lblUcusDetayi.ForeColor = Color.Black;
            }
            else
            {
                btnRezervasyonKaydet.Enabled = false;
                lblUcusDetayi.Text += "\n(BU UÇUŞ DOLUDUR!)";
                lblUcusDetayi.ForeColor = Color.Red;
            }
        }
        private void UcusListesiniDoldur()
        {
            List<Ucus> ucusListesi = Ucus.TumUcuslariGetir()
                                  .Where(u => u.KalkisZamani > DateTime.Now)
                                  .OrderBy(u => u.KalkisZamani) 
                                  .ToList();

            dgvTumUcuslar.DataSource = ucusListesi;
            FormatDataGrid();
        }

        private void GridAyarlariniYap()
        {
            dgvTumUcuslar.AutoGenerateColumns = false;
            dgvTumUcuslar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTumUcuslar.MultiSelect = false;
            dgvTumUcuslar.ReadOnly = true;
            dgvTumUcuslar.AllowUserToAddRows = false;
            dgvTumUcuslar.Columns.Clear();

            dgvTumUcuslar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", Visible = false });
            dgvTumUcuslar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UcusNo", HeaderText = "Uçuş No" });
            dgvTumUcuslar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KalkisYeri", HeaderText = "Nereden" });
            dgvTumUcuslar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "VarisYeri", HeaderText = "Nereye" });

            var colTarih = new DataGridViewTextBoxColumn { DataPropertyName = "KalkisZamani", HeaderText = "Tarih" };
            colTarih.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            dgvTumUcuslar.Columns.Add(colTarih);

        }

        private void FormatDataGrid() { }

        private void dgvTumUcuslar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvTumUcuslar.Rows[e.RowIndex].DataBoundItem is Ucus yeniSecilen)
            {
                _secilenUcus = yeniSecilen;
                _secilenKoltukNumarasi = null;
                _isBusinessSecildi = false;
                _aktifYuzdeIndirim = 0;
                _aktifTutarIndirim = 0;
                _aktifKuponKodu = "";
                txtKuponKodu.Text = "";

                lblSecilenKoltukNo.Text = "---";
                lblSecilenKoltukNo.ForeColor = Color.Black;

                FormuDoldur();
            }
        }

        private void SeciliUcusuTablodaIsaretle()
        {
            foreach (DataGridViewRow row in dgvTumUcuslar.Rows)
            {
                if (row.DataBoundItem is Ucus rowUcus && rowUcus.Id == _secilenUcus.Id)
                {
                    row.Selected = true;
                    if (row.Index >= 0 && row.Index < dgvTumUcuslar.Rows.Count)
                    {
                        dgvTumUcuslar.FirstDisplayedScrollingRowIndex = row.Index;
                    }
                    break;
                }
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}