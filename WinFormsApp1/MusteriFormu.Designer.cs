namespace Uçak_Rezervasyon_Sistemi
{
    partial class MusteriFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusteriFormu));
            label1 = new Label();
            btnRezervasyonGoruntule = new Button();
            btnRezervasyonİptalEt = new Button();
            btnRezervasyonOlustur = new Button();
            btnUcusAra = new Button();
            label2 = new Label();
            btnCikisYap = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Cursor = Cursors.WaitCursor;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(202, 124);
            label1.Name = "label1";
            label1.Size = new Size(491, 41);
            label1.TabIndex = 1;
            label1.Text = "Yapmak istediğiniz işlemi seçiniz :";
            // 
            // btnRezervasyonGoruntule
            // 
            btnRezervasyonGoruntule.BackColor = Color.DarkSalmon;
            btnRezervasyonGoruntule.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnRezervasyonGoruntule.Location = new Point(570, 258);
            btnRezervasyonGoruntule.Name = "btnRezervasyonGoruntule";
            btnRezervasyonGoruntule.Size = new Size(254, 54);
            btnRezervasyonGoruntule.TabIndex = 2;
            btnRezervasyonGoruntule.Text = "Rezervasyon Görüntüle";
            btnRezervasyonGoruntule.UseVisualStyleBackColor = false;
            btnRezervasyonGoruntule.Click += btnRezervasyonlariGoruntule_Click;
            // 
            // btnRezervasyonİptalEt
            // 
            btnRezervasyonİptalEt.BackColor = Color.DarkSalmon;
            btnRezervasyonİptalEt.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRezervasyonİptalEt.Location = new Point(306, 258);
            btnRezervasyonİptalEt.Name = "btnRezervasyonİptalEt";
            btnRezervasyonİptalEt.Size = new Size(254, 54);
            btnRezervasyonİptalEt.TabIndex = 3;
            btnRezervasyonİptalEt.Text = "Rezervasyon İptal Et";
            btnRezervasyonİptalEt.UseVisualStyleBackColor = false;
            btnRezervasyonİptalEt.Click += btnRezervasyonİptalEt_Click;
            // 
            // btnRezervasyonOlustur
            // 
            btnRezervasyonOlustur.BackColor = Color.DarkSalmon;
            btnRezervasyonOlustur.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnRezervasyonOlustur.Location = new Point(31, 258);
            btnRezervasyonOlustur.Name = "btnRezervasyonOlustur";
            btnRezervasyonOlustur.Size = new Size(269, 54);
            btnRezervasyonOlustur.TabIndex = 4;
            btnRezervasyonOlustur.Text = "Rezervasyon Oluştur";
            btnRezervasyonOlustur.UseVisualStyleBackColor = false;
            btnRezervasyonOlustur.Click += btnRezervasyonOlustur_Click;
            // 
            // btnUcusAra
            // 
            btnUcusAra.BackColor = SystemColors.ActiveCaption;
            btnUcusAra.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUcusAra.Location = new Point(306, 186);
            btnUcusAra.Name = "btnUcusAra";
            btnUcusAra.Size = new Size(254, 54);
            btnUcusAra.TabIndex = 5;
            btnUcusAra.Text = "Uçuş Ara";
            btnUcusAra.UseVisualStyleBackColor = false;
            btnUcusAra.Click += btnUcusAra_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LavenderBlush;
            label2.Font = new Font("Pristina", 28F, FontStyle.Bold);
            label2.Location = new Point(48, 51);
            label2.Name = "label2";
            label2.Size = new Size(776, 61);
            label2.TabIndex = 6;
            label2.Text = "Degerli Müsterimiz, Sistemimize Hos Geldiniz!";
            // 
            // btnCikisYap
            // 
            btnCikisYap.BackColor = SystemColors.ActiveBorder;
            btnCikisYap.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCikisYap.Location = new Point(306, 328);
            btnCikisYap.Name = "btnCikisYap";
            btnCikisYap.Size = new Size(254, 54);
            btnCikisYap.TabIndex = 7;
            btnCikisYap.Text = "Çıkış Yap";
            btnCikisYap.UseVisualStyleBackColor = false;
            btnCikisYap.Click += btnCikisYap_Click;
            // 
            // MusteriFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(884, 444);
            Controls.Add(btnCikisYap);
            Controls.Add(label2);
            Controls.Add(btnUcusAra);
            Controls.Add(btnRezervasyonOlustur);
            Controls.Add(btnRezervasyonİptalEt);
            Controls.Add(btnRezervasyonGoruntule);
            Controls.Add(label1);
            Name = "MusteriFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Müşteri Paneli";
            Load += MusteriFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnRezervasyonGoruntule;
        private Button btnRezervasyonİptalEt;
        private Button btnRezervasyonOlustur;
        private Button btnUcusAra;
        private Label label2;
        private Button btnCikisYap;
    }
}