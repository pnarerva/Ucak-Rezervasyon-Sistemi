namespace Uçak_Rezervasyon_Sistemi
{
    partial class RezervasyonİptalFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RezervasyonİptalFormu));
            dgvRezervasyonListesi = new DataGridView();
            btnRezervasyonSil = new Button();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonListesi).BeginInit();
            SuspendLayout();
            // 
            // dgvRezervasyonListesi
            // 
            dgvRezervasyonListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRezervasyonListesi.Location = new Point(12, 12);
            dgvRezervasyonListesi.Name = "dgvRezervasyonListesi";
            dgvRezervasyonListesi.RowHeadersWidth = 51;
            dgvRezervasyonListesi.Size = new Size(761, 343);
            dgvRezervasyonListesi.TabIndex = 0;
            dgvRezervasyonListesi.CellContentClick += dgvRezervasyonListesi_CellContentClick;
            // 
            // btnRezervasyonSil
            // 
            btnRezervasyonSil.BackColor = Color.RosyBrown;
            btnRezervasyonSil.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRezervasyonSil.Location = new Point(317, 373);
            btnRezervasyonSil.Name = "btnRezervasyonSil";
            btnRezervasyonSil.Size = new Size(153, 50);
            btnRezervasyonSil.TabIndex = 1;
            btnRezervasyonSil.Text = "Seçileni İptal Et";
            btnRezervasyonSil.UseVisualStyleBackColor = false;
            btnRezervasyonSil.Click += btnSecileniSil_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeriDon.Location = new Point(667, 373);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(106, 50);
            btnGeriDon.TabIndex = 2;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // RezervasyonİptalFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(btnRezervasyonSil);
            Controls.Add(dgvRezervasyonListesi);
            Name = "RezervasyonİptalFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rezervasyon İptal";
            Load += RezervasyonİptalFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonListesi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRezervasyonListesi;
        private Button btnRezervasyonSil;
        private Button btnGeriDon;
    }
}