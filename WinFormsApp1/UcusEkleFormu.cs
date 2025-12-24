using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class UcusEkleFormu : Form
    {
        public UcusEkleFormu()
        {
            InitializeComponent();
            this.Text = "Yeni Uçuş Ekleme";
        }

        private void UcusEkle_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePicker1.ShowUpDown = true;
            List<Ucak> ucaklar = Ucak.TumUcaklariGetir();

            cmbUcaklar.DataSource = ucaklar;
            cmbUcaklar.DisplayMember = "UcakBilgi";
            cmbUcaklar.ValueMember = "Id";

            if (ucaklar.Count == 0)
            {
                MessageBox.Show("Sistemde kayıtlı uçak bulunamadı! Önce uçak eklemelisiniz.", "Uyarı");
                btnUcusEkle.Enabled = false;
            }
        }

        private void btnUcusEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ucusNo = textBox1.Text.Trim();
                if (string.IsNullOrEmpty(ucusNo))
                {
                    MessageBox.Show("Lütfen Uçuş Numarası giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(textBox2.Text, out decimal tabanFiyat) || tabanFiyat <= 0)
                {
                    MessageBox.Show("Geçerli bir bilet fiyatı giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string kalkisYeri = textBox5.Text.Trim();
                string varisYeri = textBox4.Text.Trim();

                if (string.IsNullOrEmpty(kalkisYeri) || string.IsNullOrEmpty(varisYeri))
                {
                    MessageBox.Show("Kalkış ve Varış yerleri boş olamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dateTimePicker1.Value <= DateTime.Now)
                {
                    MessageBox.Show("Uçuş tarihi ve saati şimdiki zamandan ileride olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbUcaklar.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir uçak seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Ucak secilenUcak = (Ucak)cmbUcaklar.SelectedItem;
                if (!Ucus.UcakMusaitMi(secilenUcak.Id, dateTimePicker1.Value))
                {
                    MessageBox.Show($"DİKKAT! Seçilen uçak ({secilenUcak.SeriNo}) bu saat aralığında başka bir uçuşta görevli.\n\nLütfen uçuş saatini en az 4 saat ileri/geri alın veya başka bir uçak seçin.",
                                    "Planlama Çakışması", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return; // İşlemi durdur, kaydetme.
                }
                Ucus yeniUcus = new Ucus
                {
                    UcusNo = ucusNo,
                    KalkisYeri = kalkisYeri,
                    VarisYeri = varisYeri,
                    KalkisZamani = dateTimePicker1.Value,
                    TabanFiyat = tabanFiyat,
                    AtananUcak = secilenUcak,
                    AktifMi = true
                };

                Admin yonetici = new Admin();
                yonetici.UcusEkle(yeniUcus);

                MessageBox.Show($"Uçuş ({ucusNo}) başarıyla {yeniUcus.KalkisZamani:dd.MM.yyyy HH:mm} tarihine oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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