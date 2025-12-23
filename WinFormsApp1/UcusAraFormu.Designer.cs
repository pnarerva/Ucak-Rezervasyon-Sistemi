namespace Uçak_Rezervasyon_Sistemi
{
    partial class UcusAraFormu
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcusAraFormu));
            txtKalkisYeri = new TextBox();
            txtVarisYeri = new TextBox();
            dtpTarih = new DateTimePicker();
            btnUcusAra = new Button();
            dgvSonuclar = new DataGridView();
            chkTarihFiltresi = new CheckBox();
            btnRezervasyonYap = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSonuclar).BeginInit();
            SuspendLayout();
            // 
            // txtKalkisYeri
            // 
            txtKalkisYeri.Location = new Point(46, 85);
            txtKalkisYeri.Name = "txtKalkisYeri";
            txtKalkisYeri.Size = new Size(181, 27);
            txtKalkisYeri.TabIndex = 0;
            // 
            // txtVarisYeri
            // 
            txtVarisYeri.Location = new Point(299, 85);
            txtVarisYeri.Name = "txtVarisYeri";
            txtVarisYeri.Size = new Size(181, 27);
            txtVarisYeri.TabIndex = 1;
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(592, 85);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(130, 27);
            dtpTarih.TabIndex = 3;
            // 
            // btnUcusAra
            // 
            btnUcusAra.BackColor = Color.Silver;
            btnUcusAra.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUcusAra.Location = new Point(314, 129);
            btnUcusAra.Name = "btnUcusAra";
            btnUcusAra.Size = new Size(130, 43);
            btnUcusAra.TabIndex = 4;
            btnUcusAra.Text = "Uçuş Ara";
            btnUcusAra.UseVisualStyleBackColor = false;
            btnUcusAra.Click += btnUcusAra_Click;
            // 
            // dgvSonuclar
            // 
            dgvSonuclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSonuclar.Location = new Point(26, 224);
            dgvSonuclar.Name = "dgvSonuclar";
            dgvSonuclar.RowHeadersWidth = 51;
            dgvSonuclar.Size = new Size(734, 162);
            dgvSonuclar.TabIndex = 6;
            dgvSonuclar.Click += btnUcusAra_Click;
            // 
            // chkTarihFiltresi
            // 
            chkTarihFiltresi.AutoSize = true;
            chkTarihFiltresi.Location = new Point(568, 90);
            chkTarihFiltresi.Name = "chkTarihFiltresi";
            chkTarihFiltresi.Size = new Size(18, 17);
            chkTarihFiltresi.TabIndex = 7;
            chkTarihFiltresi.UseVisualStyleBackColor = true;
            chkTarihFiltresi.CheckedChanged += chkTarihFiltresi_CheckedChanged;
            // 
            // btnRezervasyonYap
            // 
            btnRezervasyonYap.BackColor = SystemColors.ActiveCaption;
            btnRezervasyonYap.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnRezervasyonYap.Location = new Point(275, 397);
            btnRezervasyonYap.Name = "btnRezervasyonYap";
            btnRezervasyonYap.Size = new Size(227, 38);
            btnRezervasyonYap.TabIndex = 8;
            btnRezervasyonYap.Text = "Seç ve Rezervasyon Yap";
            btnRezervasyonYap.UseVisualStyleBackColor = false;
            btnRezervasyonYap.Click += btnRezervasyonYap_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.OldLace;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(82, 52);
            label1.Name = "label1";
            label1.Size = new Size(111, 25);
            label1.TabIndex = 9;
            label1.Text = "Kalkış Yeri :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.OldLace;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(330, 52);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 10;
            label2.Text = "Varış Yeri :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.OldLace;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(623, 52);
            label3.Name = "label3";
            label3.Size = new Size(65, 25);
            label3.TabIndex = 11;
            label3.Text = "Tarih :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.OldLace;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(293, 190);
            label4.Name = "label4";
            label4.Size = new Size(161, 25);
            label4.TabIndex = 12;
            label4.Text = "Bulunan Uçuşlar :";
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGeriDon.Location = new Point(679, 397);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(109, 38);
            btnGeriDon.TabIndex = 13;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // UcusAraFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRezervasyonYap);
            Controls.Add(chkTarihFiltresi);
            Controls.Add(dgvSonuclar);
            Controls.Add(btnUcusAra);
            Controls.Add(dtpTarih);
            Controls.Add(txtVarisYeri);
            Controls.Add(txtKalkisYeri);
            Name = "UcusAraFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UcusAraFormu";
            Load += UcusAraFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSonuclar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKalkisYeri;
        private TextBox txtVarisYeri;
        private DateTimePicker dtpTarih;
        private Button btnUcusAra;
        private Button button2;
        private DataGridView dgvSonuclar;
        private CheckBox chkTarihFiltresi;
        private Button btnRezervasyonYap;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnGeriDon;
    }
}