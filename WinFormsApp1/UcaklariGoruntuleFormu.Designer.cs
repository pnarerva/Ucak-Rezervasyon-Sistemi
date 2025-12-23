namespace Uçak_Rezervasyon_Sistemi
{
    partial class UcaklariGoruntuleFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcaklariGoruntuleFormu));
            dgvUcaklar = new DataGridView();
            label1 = new Label();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUcaklar).BeginInit();
            SuspendLayout();
            // 
            // dgvUcaklar
            // 
            dgvUcaklar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUcaklar.Location = new Point(12, 57);
            dgvUcaklar.Name = "dgvUcaklar";
            dgvUcaklar.RowHeadersWidth = 51;
            dgvUcaklar.Size = new Size(776, 343);
            dgvUcaklar.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightSteelBlue;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label1.Location = new Point(248, 18);
            label1.Name = "label1";
            label1.Size = new Size(278, 31);
            label1.TabIndex = 1;
            label1.Text = "Sistemdeki Tüm Uçaklar:";
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeriDon.Location = new Point(675, 406);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(113, 36);
            btnGeriDon.TabIndex = 2;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // UcaklariGoruntuleFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(label1);
            Controls.Add(dgvUcaklar);
            Name = "UcaklariGoruntuleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tüm Uçaklar";
            Load += UcaklariGoruntuleFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUcaklar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvUcaklar;
        private Label label1;
        private Button btnGeriDon;
    }
}