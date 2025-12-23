namespace Uçak_Rezervasyon_Sistemi
{
    partial class KuponEkleFormu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KuponEkleFormu));
            txtKuponKodu = new TextBox();
            numYuzde = new NumericUpDown();
            numTutar = new NumericUpDown();
            dtpTarih = new DateTimePicker();
            btnEkle = new Button();
            dgvKuponlar = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)numYuzde).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTutar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKuponlar).BeginInit();
            SuspendLayout();
            // 
            // txtKuponKodu
            // 
            txtKuponKodu.Font = new Font("Segoe UI", 10F);
            txtKuponKodu.Location = new Point(166, 99);
            txtKuponKodu.Name = "txtKuponKodu";
            txtKuponKodu.Size = new Size(137, 30);
            txtKuponKodu.TabIndex = 0;
            // 
            // numYuzde
            // 
            numYuzde.Font = new Font("Segoe UI", 10F);
            numYuzde.Location = new Point(188, 146);
            numYuzde.Name = "numYuzde";
            numYuzde.Size = new Size(84, 30);
            numYuzde.TabIndex = 1;
            // 
            // numTutar
            // 
            numTutar.Font = new Font("Segoe UI", 10F);
            numTutar.Location = new Point(185, 194);
            numTutar.Name = "numTutar";
            numTutar.Size = new Size(86, 30);
            numTutar.TabIndex = 2;
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(42, 281);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(250, 27);
            dtpTarih.TabIndex = 3;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = SystemColors.ActiveCaption;
            btnEkle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEkle.Location = new Point(122, 327);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(72, 35);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // dgvKuponlar
            // 
            dgvKuponlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKuponlar.Location = new Point(354, 51);
            dgvKuponlar.Name = "dgvKuponlar";
            dgvKuponlar.RowHeadersWidth = 51;
            dgvKuponlar.Size = new Size(434, 326);
            dgvKuponlar.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.MistyRose;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(37, 102);
            label1.Name = "label1";
            label1.Size = new Size(123, 25);
            label1.TabIndex = 6;
            label1.Text = "Kupon Kodu:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.MistyRose;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(35, 149);
            label2.Name = "label2";
            label2.Size = new Size(147, 25);
            label2.TabIndex = 7;
            label2.Text = "İndirim Yüzdesi:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.MistyRose;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(53, 197);
            label3.Name = "label3";
            label3.Size = new Size(126, 25);
            label3.TabIndex = 8;
            label3.Text = "Sabit İndirim:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.MistyRose;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(79, 249);
            label4.Name = "label4";
            label4.Size = new Size(167, 25);
            label4.TabIndex = 9;
            label4.Text = "Kupon Bitiş Tarihi:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.BurlyWood;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(495, 19);
            label5.Name = "label5";
            label5.Size = new Size(156, 25);
            label5.TabIndex = 10;
            label5.Text = "Tanımlı Kuponlar";
            label5.Click += label5_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeriDon.Location = new Point(682, 403);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(106, 35);
            btnGeriDon.TabIndex = 11;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // KuponEkleFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvKuponlar);
            Controls.Add(btnEkle);
            Controls.Add(dtpTarih);
            Controls.Add(numTutar);
            Controls.Add(numYuzde);
            Controls.Add(txtKuponKodu);
            Name = "KuponEkleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kupon Ekleme";
            Load += KuponEkleFormu_Load;
            ((System.ComponentModel.ISupportInitialize)numYuzde).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTutar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKuponlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKuponKodu;
        private NumericUpDown numYuzde;
        private NumericUpDown numTutar;
        private DateTimePicker dtpTarih;
        private Button btnEkle;
        private DataGridView dgvKuponlar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnGeriDon;
    }
}