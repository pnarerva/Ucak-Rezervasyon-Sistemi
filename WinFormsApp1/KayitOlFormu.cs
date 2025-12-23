using System;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class KayitOlFormu : Form
    {
        public KayitOlFormu()
        {
            InitializeComponent();
        }

        private void KayitOlFormu_Load(object sender, EventArgs e)
        {
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            try
            {
                //Formda doldurulmamış alan var mı diye kontrol ediyoruz.
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                    string.IsNullOrWhiteSpace(txtTcNo.Text) ||
                    string.IsNullOrWhiteSpace(txtSifre.Text) ||
                    string.IsNullOrWhiteSpace(txtTelNo.Text))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Kimlik Numarası için 11 hane olup olmadığını kontrol ediyoruz.
                if (!long.TryParse(txtTcNo.Text, out long tcNo) || txtTcNo.Text.Length != 11)
                {
                    MessageBox.Show("TC Kimlik Numarası 11 haneli sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Telefon numarası için uzunluk ve sayısal kontrol yapıyoruz.
                if (!long.TryParse(txtTelNo.Text, out _) || txtTelNo.Text.Length != 10)
                {
                    MessageBox.Show("Telefon numarası başında 0 olmadan 10 hane girilmelidir (5XX...)", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Musteri yeniMusteri = new Musteri(
                    txtAdSoyad.Text.Trim(),
                    tcNo,
                    txtTelNo.Text.Trim(),
                    txtSifre.Text.Trim()
                );

                Musteri.KayitOl(yeniMusteri);
                MessageBox.Show(
                    $"Kaydınız başarıyla oluşturuldu! Giriş yapabilirsiniz.\n\n" +
                    $"OTOMATİK ATANAN KULLANICI ADINIZ: {yeniMusteri.KullaniciAdi}", //Sistem kullanıcı adını otomatik olarak oluşturduğu için kullanıcı kayıt olurken atanan kullanıcı adını da gösteriyoruz.
                    "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Bilgi Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}