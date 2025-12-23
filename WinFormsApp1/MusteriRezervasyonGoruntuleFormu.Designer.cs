using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Uçak_Rezervasyon_Sistemi
{
    partial class MusteriRezervasyonGoruntuleFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusteriRezervasyonGoruntuleFormu));
            dgvRezervasyonlarim = new DataGridView();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlarim).BeginInit();
            SuspendLayout();
            // 
            // dgvRezervasyonlarim
            // 
            dgvRezervasyonlarim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRezervasyonlarim.Location = new Point(12, 21);
            dgvRezervasyonlarim.Name = "dgvRezervasyonlarim";
            dgvRezervasyonlarim.RowHeadersWidth = 51;
            dgvRezervasyonlarim.Size = new Size(776, 381);
            dgvRezervasyonlarim.TabIndex = 0;
            dgvRezervasyonlarim.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new System.Drawing.Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeriDon.Location = new Point(682, 408);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(107, 37);
            btnGeriDon.TabIndex = 1;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // MusteriRezervasyonGoruntuleFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(dgvRezervasyonlarim);
            Name = "MusteriRezervasyonGoruntuleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rezervasyonlarım";
            Load += MusteriRezervasyonGoruntuleFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlarim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRezervasyonlar;
        private DataGridView dgvRezervasyonlarim;
        private Button btnGeriDon;
    }
}