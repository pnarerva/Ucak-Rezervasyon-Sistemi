using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class KullanicilariGoruntuleFormu : Form
    {
        public KullanicilariGoruntuleFormu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void KullanicilariGoruntuleFormu_Load(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void MusterileriListele()
        {
            try
            {
                Admin yonetici = new Admin();
                List<Musteri> musteriListesi = yonetici.TumMusterileriGetir();

                if (musteriListesi != null && musteriListesi.Count > 0)
                {
                    //Müşterilerin şifresini göstermek istemediğimiz için yeni bir liste oluşturup elemanları select ile seçiyoruz.
                    var gridListesi = musteriListesi.Select(m => new
                    {
                        Id = m.Id,
                        AdSoyad = m.AdSoyad,
                        TCNo = m.TcNo,
                        Telefon = m.TelNo,
                        KullaniciAdi = m.KullaniciAdi
                    }).ToList();

                    dgvKullanicilar.DataSource = gridListesi;
                    FormatGrid();

                    this.Text = $"Kayıtlı Müşteri Listesi ({gridListesi.Count} Kişi)";
                }
                else
                {
                    MessageBox.Show("Sistemde kayıtlı müşteri bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvKullanicilar.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            //Gridin genel ayarlarını yapıyoruz.
            dgvKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKullanicilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilar.ReadOnly = true;
            dgvKullanicilar.AllowUserToAddRows = false;
            dgvKullanicilar.MultiSelect = false;

            if (dgvKullanicilar.Columns["Id"] != null)
                dgvKullanicilar.Columns["Id"].Visible = false; //Id kısmının görünmesine gerek olmadığı için görünmez yapıyoruz.

            if (dgvKullanicilar.Columns["AdSoyad"] != null)
                dgvKullanicilar.Columns["AdSoyad"].HeaderText = "Adı Soyadı";

            if (dgvKullanicilar.Columns["TCNo"] != null)
                dgvKullanicilar.Columns["TCNo"].HeaderText = "TC Kimlik No";

            if (dgvKullanicilar.Columns["Telefon"] != null)
                dgvKullanicilar.Columns["Telefon"].HeaderText = "Telefon No";

            if (dgvKullanicilar.Columns["KullaniciAdi"] != null)
                dgvKullanicilar.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}