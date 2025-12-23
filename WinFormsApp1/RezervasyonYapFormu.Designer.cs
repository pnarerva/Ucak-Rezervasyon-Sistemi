namespace Uçak_Rezervasyon_Sistemi
{
    partial class RezervasyonYapFormu
    {
       
        private System.ComponentModel.IContainer components = null;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RezervasyonYapFormu));
            lblUcusDetay = new Label();
            btnRezervasyonKaydet = new Button();
            dgvTumUcuslar = new DataGridView();
            btnKoltukSec = new Button();
            lblSecilenKoltukNo = new Label();
            lblUcusDetayi = new Label();
            txtKuponKodu = new TextBox();
            btnKuponUygula = new Button();
            label1 = new Label();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTumUcuslar).BeginInit();
            SuspendLayout();
            // 
            // lblUcusDetay
            // 
            lblUcusDetay.AutoSize = true;
            lblUcusDetay.Location = new Point(320, 60);
            lblUcusDetay.Name = "lblUcusDetay";
            lblUcusDetay.Size = new Size(0, 20);
            lblUcusDetay.TabIndex = 0;
            // 
            // btnRezervasyonKaydet
            // 
            btnRezervasyonKaydet.BackColor = Color.RosyBrown;
            btnRezervasyonKaydet.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRezervasyonKaydet.Location = new Point(48, 397);
            btnRezervasyonKaydet.Name = "btnRezervasyonKaydet";
            btnRezervasyonKaydet.Size = new Size(203, 41);
            btnRezervasyonKaydet.TabIndex = 2;
            btnRezervasyonKaydet.Text = "Rezervasyonu Kaydet";
            btnRezervasyonKaydet.UseVisualStyleBackColor = false;
            btnRezervasyonKaydet.Click += btnRezervasyonKaydet_Click;
            // 
            // dgvTumUcuslar
            // 
            dgvTumUcuslar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTumUcuslar.Location = new Point(344, 12);
            dgvTumUcuslar.Name = "dgvTumUcuslar";
            dgvTumUcuslar.RowHeadersWidth = 51;
            dgvTumUcuslar.Size = new Size(444, 396);
            dgvTumUcuslar.TabIndex = 3;
            dgvTumUcuslar.CellClick += dgvTumUcuslar_CellClick;
            // 
            // btnKoltukSec
            // 
            btnKoltukSec.BackColor = Color.PowderBlue;
            btnKoltukSec.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKoltukSec.Location = new Point(72, 212);
            btnKoltukSec.Name = "btnKoltukSec";
            btnKoltukSec.Size = new Size(136, 40);
            btnKoltukSec.TabIndex = 7;
            btnKoltukSec.Text = "Koltuk Seç";
            btnKoltukSec.UseVisualStyleBackColor = false;
            btnKoltukSec.Click += btnKoltukSec_Click;
            // 
            // lblSecilenKoltukNo
            // 
            lblSecilenKoltukNo.AutoSize = true;
            lblSecilenKoltukNo.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSecilenKoltukNo.Location = new Point(12, 282);
            lblSecilenKoltukNo.Name = "lblSecilenKoltukNo";
            lblSecilenKoltukNo.Size = new Size(229, 25);
            lblSecilenKoltukNo.TabIndex = 8;
            lblSecilenKoltukNo.Text = "Henüz Koltuk Seçilmedi...";
            // 
            // lblUcusDetayi
            // 
            lblUcusDetayi.AutoSize = true;
            lblUcusDetayi.Location = new Point(48, 33);
            lblUcusDetayi.Name = "lblUcusDetayi";
            lblUcusDetayi.Size = new Size(0, 20);
            lblUcusDetayi.TabIndex = 9;
            // 
            // txtKuponKodu
            // 
            txtKuponKodu.Location = new Point(116, 349);
            txtKuponKodu.Name = "txtKuponKodu";
            txtKuponKodu.Size = new Size(118, 27);
            txtKuponKodu.TabIndex = 10;
            // 
            // btnKuponUygula
            // 
            btnKuponUygula.BackColor = Color.Thistle;
            btnKuponUygula.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnKuponUygula.Location = new Point(240, 345);
            btnKuponUygula.Name = "btnKuponUygula";
            btnKuponUygula.Size = new Size(80, 34);
            btnKuponUygula.TabIndex = 11;
            btnKuponUygula.Text = "Uygula";
            btnKuponUygula.UseVisualStyleBackColor = false;
            btnKuponUygula.Click += btnKuponUygula_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Beige;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(4, 352);
            label1.Name = "label1";
            label1.Size = new Size(108, 20);
            label1.TabIndex = 12;
            label1.Text = "Kupon Giriniz:";
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGeriDon.Location = new Point(672, 410);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(116, 39);
            btnGeriDon.TabIndex = 13;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // RezervasyonYapFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(label1);
            Controls.Add(btnKuponUygula);
            Controls.Add(txtKuponKodu);
            Controls.Add(lblUcusDetayi);
            Controls.Add(lblSecilenKoltukNo);
            Controls.Add(btnKoltukSec);
            Controls.Add(dgvTumUcuslar);
            Controls.Add(btnRezervasyonKaydet);
            Controls.Add(lblUcusDetay);
            Name = "RezervasyonYapFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RezervasyonYapFormu";
            Load += RezervasyonYapFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTumUcuslar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUcusDetay;
        private Button btnRezervasyonKaydet;
        private DataGridView dgvTumUcuslar;
        private Button btnKoltukSec;
        private Label lblSecilenKoltukNo;
        private Label lblUcusDetayi;
        private TextBox txtKuponKodu;
        private Button btnKuponUygula;
        private Label label1;
        private Button btnGeriDon;
    }
}