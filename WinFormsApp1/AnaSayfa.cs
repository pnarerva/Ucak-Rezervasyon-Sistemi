using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var baslat = VeriYoneticisi.Instance;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminGiris adminGiris = new AdminGiris();
            adminGiris.Show();
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            MusteriGiris musteriGiris = new MusteriGiris();

            musteriGiris.Show();
            this.Hide();
        }
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            KayitOlFormu kayitFormu = new KayitOlFormu();

            DialogResult sonuc = kayitFormu.ShowDialog(); //showDialog ile açarak formun sonucunda geri dönecek bir deðer tutacaðýz DialogResult'ta.

            if (sonuc == DialogResult.OK) //DialogResult ile aldýðýmýz sonuç iþlemin tamamlandýðýný söylüyorsa (DialogResult.OK) müþteri giriþ formuna yönlendirilir.
            {
                MessageBox.Show("Kaydýnýz baþarýyla oluþturuldu! Þimdi Müþteri Giriþ sayfasýna yönlendiriliyorsunuz.", "Yönlendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MusteriGiris musteriGirisFormu = new MusteriGiris();

                this.Hide();

                musteriGirisFormu.Show();
            }
        }
    }
}
