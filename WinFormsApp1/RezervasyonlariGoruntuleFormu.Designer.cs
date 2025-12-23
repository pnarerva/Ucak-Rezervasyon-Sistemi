namespace Uçak_Rezervasyon_Sistemi
{
    partial class RezervasyonlariGoruntuleFormu
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RezervasyonlariGoruntuleFormu));
            dgvRezervasyonlar = new DataGridView();
            label1 = new Label();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlar).BeginInit();
            SuspendLayout();
            // 
            // dgvRezervasyonlar
            // 
            dgvRezervasyonlar.ColumnHeadersHeight = 29;
            dgvRezervasyonlar.Location = new Point(12, 53);
            dgvRezervasyonlar.Name = "dgvRezervasyonlar";
            dgvRezervasyonlar.RowHeadersWidth = 51;
            dgvRezervasyonlar.Size = new Size(776, 357);
            dgvRezervasyonlar.TabIndex = 0;
            dgvRezervasyonlar.CellContentClick += dgvRezervasyonlar_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Lavender;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(166, 14);
            label1.Name = "label1";
            label1.Size = new Size(439, 31);
            label1.TabIndex = 1;
            label1.Text = "Sistemde Bulunan Tüm Rezervasyonlar :";
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeriDon.Location = new Point(674, 415);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(114, 33);
            btnGeriDon.TabIndex = 2;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // RezervasyonlariGoruntuleFormu
            // 
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(label1);
            Controls.Add(dgvRezervasyonlar);
            Name = "RezervasyonlariGoruntuleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tüm Rezervasyonlar";
            Load += RezervasyonlariGoruntuleFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRezervasyonlar;
        private Label label1;
        private Button btnGeriDon;
    }
}