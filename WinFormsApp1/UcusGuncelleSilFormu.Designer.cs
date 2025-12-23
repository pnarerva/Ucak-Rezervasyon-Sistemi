namespace Uçak_Rezervasyon_Sistemi
{
    partial class UcusGuncelleSilFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcusGuncelleSilFormu));
            txtUcusNoBul = new TextBox();
            txtYeniFiyat = new TextBox();
            txtYeniVarisYeri = new TextBox();
            txtYeniKalkisYeri = new TextBox();
            btnUcusBul = new Button();
            btnGuncelle = new Button();
            dtpYeniKalkisZamani = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnSil = new Button();
            btnGeriDon = new Button();
            SuspendLayout();
            // 
            // txtUcusNoBul
            // 
            txtUcusNoBul.Font = new Font("Segoe UI", 11F);
            txtUcusNoBul.Location = new Point(322, 97);
            txtUcusNoBul.Name = "txtUcusNoBul";
            txtUcusNoBul.Size = new Size(195, 32);
            txtUcusNoBul.TabIndex = 0;
            // 
            // txtYeniFiyat
            // 
            txtYeniFiyat.Location = new Point(322, 235);
            txtYeniFiyat.Name = "txtYeniFiyat";
            txtYeniFiyat.Size = new Size(195, 27);
            txtYeniFiyat.TabIndex = 1;
            // 
            // txtYeniVarisYeri
            // 
            txtYeniVarisYeri.Font = new Font("Segoe UI", 11F);
            txtYeniVarisYeri.Location = new Point(322, 187);
            txtYeniVarisYeri.Name = "txtYeniVarisYeri";
            txtYeniVarisYeri.Size = new Size(195, 32);
            txtYeniVarisYeri.TabIndex = 2;
            // 
            // txtYeniKalkisYeri
            // 
            txtYeniKalkisYeri.Font = new Font("Segoe UI", 11F);
            txtYeniKalkisYeri.Location = new Point(322, 140);
            txtYeniKalkisYeri.Name = "txtYeniKalkisYeri";
            txtYeniKalkisYeri.Size = new Size(195, 32);
            txtYeniKalkisYeri.TabIndex = 3;
            // 
            // btnUcusBul
            // 
            btnUcusBul.BackColor = Color.RosyBrown;
            btnUcusBul.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUcusBul.Location = new Point(523, 95);
            btnUcusBul.Name = "btnUcusBul";
            btnUcusBul.Size = new Size(94, 34);
            btnUcusBul.TabIndex = 4;
            btnUcusBul.Text = "Bul";
            btnUcusBul.UseVisualStyleBackColor = false;
            btnUcusBul.Click += btnUcusBul_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.Tan;
            btnGuncelle.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGuncelle.Location = new Point(322, 328);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(104, 39);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // dtpYeniKalkisZamani
            // 
            dtpYeniKalkisZamani.Location = new Point(322, 283);
            dtpYeniKalkisZamani.Name = "dtpYeniKalkisZamani";
            dtpYeniKalkisZamani.Size = new Size(216, 27);
            dtpYeniKalkisZamani.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightCyan;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(32, 99);
            label1.Name = "label1";
            label1.Size = new Size(284, 25);
            label1.TabIndex = 7;
            label1.Text = "Aranan Uçuşun Uçuş Numarası :\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LightCyan;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(168, 142);
            label2.Name = "label2";
            label2.Size = new Size(148, 25);
            label2.TabIndex = 8;
            label2.Text = "Yeni Kalkış Yeri :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LightCyan;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(177, 190);
            label3.Name = "label3";
            label3.Size = new Size(139, 25);
            label3.TabIndex = 9;
            label3.Text = "Yeni Varış Yeri :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.LightCyan;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(213, 237);
            label4.Name = "label4";
            label4.Size = new Size(103, 25);
            label4.TabIndex = 10;
            label4.Text = "Yeni Fiyat :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.LightCyan;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(212, 285);
            label5.Name = "label5";
            label5.Size = new Size(104, 25);
            label5.TabIndex = 11;
            label5.Text = "Yeni Tarih :";
            // 
            // btnSil
            // 
            btnSil.BackColor = SystemColors.InactiveCaption;
            btnSil.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSil.Location = new Point(432, 328);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(104, 39);
            btnSil.TabIndex = 12;
            btnSil.Text = "Uçuşu Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGeriDon.Location = new Point(684, 399);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(104, 39);
            btnGeriDon.TabIndex = 13;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // UcusGuncelleSilFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(btnSil);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpYeniKalkisZamani);
            Controls.Add(btnGuncelle);
            Controls.Add(btnUcusBul);
            Controls.Add(txtYeniKalkisYeri);
            Controls.Add(txtYeniVarisYeri);
            Controls.Add(txtYeniFiyat);
            Controls.Add(txtUcusNoBul);
            Name = "UcusGuncelleSilFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Uçuş Güncelle";
            Load += UcusGuncelleSilFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUcusNoBul;
        private TextBox txtYeniFiyat;
        private TextBox txtYeniVarisYeri;
        private TextBox txtYeniKalkisYeri;
        private Button btnUcusBul;
        private Button btnGuncelle;
        private DateTimePicker dtpYeniKalkisZamani;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnSil;
        private Button btnGeriDon;
    }
}