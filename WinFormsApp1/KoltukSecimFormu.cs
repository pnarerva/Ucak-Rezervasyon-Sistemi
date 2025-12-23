using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class KoltukSecimFormu : Form
    {
        public string SecilenKoltukNo { get; private set; }

        private int _businessKapasite;
        private int _ekonomiKapasite;
        private int _ucusId;

        // Görsel Ayarlar
        private int _koltukBoyut = 45;
        private int _bosluk = 5;         
        private int _koridorBosluk = 60; 
        private int _satirBosluk = 10;   
        private int _baslangicX = 40;
        private int _baslangicY = 50;

        public KoltukSecimFormu(int ucusId, int busKap, int ekoKap)
        {
            InitializeComponent();
            _ucusId = ucusId;
            _businessKapasite = busKap;
            _ekonomiKapasite = ekoKap;

            this.Text = "Koltuk Seçimi";
            this.Size = new Size(500, 750);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void KoltukSecimFormu_Load(object sender, EventArgs e)
        {
            KoltuklariCiz();
        }

        private void KoltuklariCiz()
        {
            pnlKoltukDuzeni.Controls.Clear();

            //Dolu koltukları veritabanından çekiyoruz.
            List<string> doluKoltuklar = new List<string>();
            using (var db = new UygulamaDbContext())
            {
                doluKoltuklar = db.Rezervasyonlar
                                  .Where(r => r.UcusId == _ucusId && r.AktifMi)
                                  .Select(r => r.KoltukNo)
                                  .ToList();
            }

            int currentY = _baslangicY;
            int siraNo = 1; 

            Label lblBus = new Label { Text = "BUSINESS CLASS", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.DarkBlue, AutoSize = true, Location = new Point(_baslangicX, currentY - 30) };
            pnlKoltukDuzeni.Controls.Add(lblBus);

            // Business'ta kaç sıra var olduğunu hesaplıyoruz.
            int busSiraSayisi = (int)Math.Ceiling((double)_businessKapasite / 4);
            string[] busHarfler = { "A", "B", "C", "D" };

            for (int r = 0; r < busSiraSayisi; r++)
            {
                for (int i = 0; i < 4; i++) //Yan yana 4 koltuk olmasını istiyoruz.
                {
                    string tamKoltukNo = siraNo.ToString() + busHarfler[i];

                    Button btn = ButonOlustur(tamKoltukNo, doluKoltuklar, true);
                    int xKonum = _baslangicX + (i * (_koltukBoyut + _bosluk));
                    if (i >= 2) xKonum += _koridorBosluk;

                    btn.Location = new Point(xKonum, currentY);
                    pnlKoltukDuzeni.Controls.Add(btn);
                }
                currentY += _koltukBoyut + _satirBosluk;
                siraNo++; 
            }

            //Bölüm arası boşluk koyuyoruz.
            currentY += 30;

            Label lblEko = new Label { Text = "ECONOMY CLASS", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.DarkSlateGray, AutoSize = true, Location = new Point(_baslangicX, currentY - 30) };
            pnlKoltukDuzeni.Controls.Add(lblEko);

            // Ekonomide kaç sıra olduğunu hesaplıyoruz. (3+3 koltuk düzenine göre.)
            int ekoSiraSayisi = (int)Math.Ceiling((double)_ekonomiKapasite / 6);
            string[] ekoHarfler = { "A", "B", "C", "D", "E", "F" };

            int ekoX = _baslangicX - 25;

            for (int r = 0; r < ekoSiraSayisi; r++)
            {
                for (int i = 0; i < 6; i++) //Yan yana 6 koltuk olmasını istiyoruz.
                {
                    string tamKoltukNo = siraNo.ToString() + ekoHarfler[i];

                    Button btn = ButonOlustur(tamKoltukNo, doluKoltuklar, false);
                    int xKonum = ekoX + (i * (_koltukBoyut + _bosluk));
                    if (i >= 3) xKonum += _koridorBosluk;

                    btn.Location = new Point(xKonum, currentY);
                    pnlKoltukDuzeni.Controls.Add(btn);
                }
                currentY += _koltukBoyut + _satirBosluk;
                siraNo++;
            }
        }

        private Button ButonOlustur(string koltukEtiketi, List<string> doluListesi, bool isBusiness)
        {
            Button btn = new Button();
            btn.Width = _koltukBoyut;
            btn.Height = _koltukBoyut;
            btn.Text = koltukEtiketi;
            btn.Tag = koltukEtiketi;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Arial", 8, FontStyle.Bold);

            if (doluListesi.Contains(koltukEtiketi))
            {   //Dolu olan koltuğun rengini kırmızı yapıyoruz, numarası görünmüyor ve tıklanmıyor.
                btn.BackColor = Color.Red; 
                btn.ForeColor = Color.White;
                btn.Enabled = false;
                btn.Text = "X"; 
            }
            else
            {
                //Boş olan business koltuklar altın sarısı, ekonomi sınıfı koltuklar açık mavi görünüyor. Tıklayarak seçmeye de izin veriyoruz.
                if (isBusiness)
                    btn.BackColor = Color.Gold;
                else
                    btn.BackColor = Color.LightSkyBlue;

                btn.Cursor = Cursors.Hand;
                btn.Click += BtnKoltuk_Click;
            }

            return btn;
        }

        private void BtnKoltuk_Click(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;

            this.SecilenKoltukNo = tiklanan.Tag.ToString(); //Tıklanan koltuk numarasını alıyoruz.

            tiklanan.BackColor = Color.LimeGreen;

            MessageBox.Show($"Seçilen Koltuk: {SecilenKoltukNo}", "Koltuk Onayı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}