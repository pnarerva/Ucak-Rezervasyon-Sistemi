namespace Uçak_Rezervasyon_Sistemi
{
    partial class UcuslariGoruntuleFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcuslariGoruntuleFormu));
            dataGridView1 = new DataGridView();
            label1 = new Label();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 59);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(778, 346);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.SeaShell;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(208, 23);
            label1.Name = "label1";
            label1.Size = new Size(358, 31);
            label1.TabIndex = 1;
            label1.Text = "Sistemde Bulunan Tüm Uçuşlar :";
            label1.Click += label1_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeriDon.Location = new Point(656, 408);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(132, 38);
            btnGeriDon.TabIndex = 2;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // UcuslariGoruntuleFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "UcuslariGoruntuleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Uçuş Listesi";
            Load += UcuslariGoruntuleFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Button btnGeriDon;
    }
}