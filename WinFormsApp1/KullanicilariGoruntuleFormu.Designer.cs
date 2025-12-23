namespace Uçak_Rezervasyon_Sistemi
{
    partial class KullanicilariGoruntuleFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KullanicilariGoruntuleFormu));
            dgvKullanicilar = new DataGridView();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
            SuspendLayout();
            // 
            // dgvKullanicilar
            // 
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKullanicilar.GridColor = Color.GhostWhite;
            dgvKullanicilar.Location = new Point(12, 12);
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.RowHeadersWidth = 51;
            dgvKullanicilar.Size = new Size(776, 383);
            dgvKullanicilar.TabIndex = 0;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeriDon.Location = new Point(691, 401);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(97, 40);
            btnGeriDon.TabIndex = 1;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // KullanicilariGoruntuleFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(dgvKullanicilar);
            Name = "KullanicilariGoruntuleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcı Listesi";
            Load += KullanicilariGoruntuleFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvKullanicilar;
        private Button btnGeriDon;
    }
}