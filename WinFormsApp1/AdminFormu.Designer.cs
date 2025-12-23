namespace Uçak_Rezervasyon_Sistemi
{
    partial class AdminFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminFormu));
            btnRezervasyonlariGoruntule = new Button();
            btnUcuslariGoruntule = new Button();
            btnUcusEkle = new Button();
            btnUcakEkle = new Button();
            label1 = new Label();
            btnUcusGuncelle = new Button();
            label2 = new Label();
            btnUcakGuncelle = new Button();
            btnAdminEkle = new Button();
            btnKullanicilariGoruntule = new Button();
            btnUcaklariGoruntule = new Button();
            btnCikisYap = new Button();
            sqliteCommand1 = new Microsoft.Data.Sqlite.SqliteCommand();
            btnKuponEkle = new Button();
            SuspendLayout();
            // 
            // btnRezervasyonlariGoruntule
            // 
            btnRezervasyonlariGoruntule.BackColor = Color.LightBlue;
            btnRezervasyonlariGoruntule.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnRezervasyonlariGoruntule.Location = new Point(65, 244);
            btnRezervasyonlariGoruntule.Name = "btnRezervasyonlariGoruntule";
            btnRezervasyonlariGoruntule.Size = new Size(348, 65);
            btnRezervasyonlariGoruntule.TabIndex = 2;
            btnRezervasyonlariGoruntule.Text = "Rezervazyonları Görüntüle";
            btnRezervasyonlariGoruntule.UseVisualStyleBackColor = false;
            btnRezervasyonlariGoruntule.Click += btnRezervasyonlariGoruntule_Click;
            // 
            // btnUcuslariGoruntule
            // 
            btnUcuslariGoruntule.BackColor = Color.LightBlue;
            btnUcuslariGoruntule.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnUcuslariGoruntule.Location = new Point(419, 315);
            btnUcuslariGoruntule.Name = "btnUcuslariGoruntule";
            btnUcuslariGoruntule.Size = new Size(323, 65);
            btnUcuslariGoruntule.TabIndex = 3;
            btnUcuslariGoruntule.Text = "Uçuşları Görüntüle";
            btnUcuslariGoruntule.UseVisualStyleBackColor = false;
            btnUcuslariGoruntule.Click += btnUcusGoruntule_Click;
            // 
            // btnUcusEkle
            // 
            btnUcusEkle.BackColor = Color.MediumPurple;
            btnUcusEkle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnUcusEkle.Location = new Point(408, 187);
            btnUcusEkle.Name = "btnUcusEkle";
            btnUcusEkle.Size = new Size(154, 51);
            btnUcusEkle.TabIndex = 4;
            btnUcusEkle.Text = "Uçuş Ekle";
            btnUcusEkle.UseVisualStyleBackColor = false;
            btnUcusEkle.Click += btnUcusEkle_Click;
            // 
            // btnUcakEkle
            // 
            btnUcakEkle.BackColor = Color.MediumPurple;
            btnUcakEkle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnUcakEkle.Location = new Point(246, 187);
            btnUcakEkle.Name = "btnUcakEkle";
            btnUcakEkle.Size = new Size(154, 51);
            btnUcakEkle.TabIndex = 5;
            btnUcakEkle.Text = "Uçak Ekle";
            btnUcakEkle.UseVisualStyleBackColor = false;
            btnUcakEkle.Click += btnUcakEkle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(172, 122);
            label1.Name = "label1";
            label1.Size = new Size(475, 41);
            label1.TabIndex = 6;
            label1.Text = "Yapmak istediğiniz işlemi seçiniz :";
            // 
            // btnUcusGuncelle
            // 
            btnUcusGuncelle.BackColor = Color.RosyBrown;
            btnUcusGuncelle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnUcusGuncelle.Location = new Point(419, 386);
            btnUcusGuncelle.Name = "btnUcusGuncelle";
            btnUcusGuncelle.Size = new Size(323, 65);
            btnUcusGuncelle.TabIndex = 7;
            btnUcusGuncelle.Text = "Uçuş Güncelle/Sil";
            btnUcusGuncelle.UseVisualStyleBackColor = false;
            btnUcusGuncelle.Click += btnUcusGuncelle_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.SeaShell;
            label2.Font = new Font("Pristina", 36F, FontStyle.Bold);
            label2.Location = new Point(50, 29);
            label2.Name = "label2";
            label2.Size = new Size(725, 79);
            label2.TabIndex = 8;
            label2.Text = "Sistemimize Hos Geldiniz, Admin!";
            // 
            // btnUcakGuncelle
            // 
            btnUcakGuncelle.BackColor = Color.RosyBrown;
            btnUcakGuncelle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnUcakGuncelle.Location = new Point(65, 386);
            btnUcakGuncelle.Name = "btnUcakGuncelle";
            btnUcakGuncelle.Size = new Size(348, 65);
            btnUcakGuncelle.TabIndex = 9;
            btnUcakGuncelle.Text = "Uçak Güncelle/Sil";
            btnUcakGuncelle.UseVisualStyleBackColor = false;
            btnUcakGuncelle.Click += btnUcakGuncelle_Click;
            // 
            // btnAdminEkle
            // 
            btnAdminEkle.BackColor = Color.MediumPurple;
            btnAdminEkle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnAdminEkle.Location = new Point(65, 187);
            btnAdminEkle.Name = "btnAdminEkle";
            btnAdminEkle.Size = new Size(175, 51);
            btnAdminEkle.TabIndex = 10;
            btnAdminEkle.Text = "Admin Ekle";
            btnAdminEkle.UseVisualStyleBackColor = false;
            btnAdminEkle.Click += btnAdminEkle_Click;
            // 
            // btnKullanicilariGoruntule
            // 
            btnKullanicilariGoruntule.BackColor = Color.LightBlue;
            btnKullanicilariGoruntule.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnKullanicilariGoruntule.Location = new Point(419, 244);
            btnKullanicilariGoruntule.Name = "btnKullanicilariGoruntule";
            btnKullanicilariGoruntule.Size = new Size(323, 65);
            btnKullanicilariGoruntule.TabIndex = 11;
            btnKullanicilariGoruntule.Text = "Kullanıcıları Görüntüle";
            btnKullanicilariGoruntule.UseVisualStyleBackColor = false;
            btnKullanicilariGoruntule.Click += btnKullaniciGoruntule_Click;
            // 
            // btnUcaklariGoruntule
            // 
            btnUcaklariGoruntule.BackColor = Color.LightBlue;
            btnUcaklariGoruntule.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnUcaklariGoruntule.Location = new Point(65, 315);
            btnUcaklariGoruntule.Name = "btnUcaklariGoruntule";
            btnUcaklariGoruntule.Size = new Size(348, 65);
            btnUcaklariGoruntule.TabIndex = 12;
            btnUcaklariGoruntule.Text = "Uçakları Görüntüle";
            btnUcaklariGoruntule.UseVisualStyleBackColor = false;
            btnUcaklariGoruntule.Click += btnUcakGoruntule_Click;
            // 
            // btnCikisYap
            // 
            btnCikisYap.BackColor = SystemColors.ActiveBorder;
            btnCikisYap.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnCikisYap.Location = new Point(300, 467);
            btnCikisYap.Name = "btnCikisYap";
            btnCikisYap.Size = new Size(213, 51);
            btnCikisYap.TabIndex = 13;
            btnCikisYap.Text = "Çıkış Yap";
            btnCikisYap.UseVisualStyleBackColor = false;
            btnCikisYap.Click += btnCikisYap_Click;
            // 
            // sqliteCommand1
            // 
            sqliteCommand1.CommandTimeout = 30;
            sqliteCommand1.Connection = null;
            sqliteCommand1.Transaction = null;
            sqliteCommand1.UpdatedRowSource = System.Data.UpdateRowSource.None;
            // 
            // btnKuponEkle
            // 
            btnKuponEkle.BackColor = Color.MediumPurple;
            btnKuponEkle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnKuponEkle.Location = new Point(569, 187);
            btnKuponEkle.Name = "btnKuponEkle";
            btnKuponEkle.Size = new Size(173, 51);
            btnKuponEkle.TabIndex = 14;
            btnKuponEkle.Text = "Kupon Ekle";
            btnKuponEkle.UseVisualStyleBackColor = false;
            btnKuponEkle.Click += btnKuponEkle_Click;
            // 
            // AdminFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(850, 559);
            Controls.Add(btnKuponEkle);
            Controls.Add(btnCikisYap);
            Controls.Add(btnUcaklariGoruntule);
            Controls.Add(btnKullanicilariGoruntule);
            Controls.Add(btnAdminEkle);
            Controls.Add(btnUcakGuncelle);
            Controls.Add(label2);
            Controls.Add(btnUcusGuncelle);
            Controls.Add(label1);
            Controls.Add(btnUcakEkle);
            Controls.Add(btnUcusEkle);
            Controls.Add(btnUcuslariGoruntule);
            Controls.Add(btnRezervasyonlariGoruntule);
            Name = "AdminFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Paneli";
            Load += AdminFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnRezervasyonlariGoruntule;
        private Button btnUcuslariGoruntule;
        private Button btnUcusEkle;
        private Button btnUcakEkle;
        private Label label1;
        private Button btnUcusGuncelle;
        private Label label2;
        private Button btnUcakGuncelle;
        private Button btnAdminEkle;
        private Button btnKullanicilariGoruntule;
        private Button btnUcaklariGoruntule;
        private Button btnCikisYap;
        private Microsoft.Data.Sqlite.SqliteCommand sqliteCommand1;
        private Button btnKuponEkle;
    }
}