namespace Uçak_Rezervasyon_Sistemi
{
    partial class UcakEkleFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcakEkleFormu));
            txtSeriNo = new TextBox();
            txtModel = new TextBox();
            txtEkoKap = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            txtBusKap = new TextBox();
            label4 = new Label();
            btnKaydet = new Button();
            btnGeriDon = new Button();
            SuspendLayout();
            // 
            // txtSeriNo
            // 
            txtSeriNo.Location = new Point(302, 84);
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Size = new Size(241, 27);
            txtSeriNo.TabIndex = 0;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(302, 151);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(241, 27);
            txtModel.TabIndex = 1;
            // 
            // txtEkoKap
            // 
            txtEkoKap.Location = new Point(443, 229);
            txtEkoKap.Name = "txtEkoKap";
            txtEkoKap.Size = new Size(80, 27);
            txtEkoKap.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.MistyRose;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(213, 84);
            label2.Name = "label2";
            label2.Size = new Size(83, 25);
            label2.TabIndex = 3;
            label2.Text = "Seri No:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.MistyRose;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(225, 151);
            label1.Name = "label1";
            label1.Size = new Size(71, 25);
            label1.TabIndex = 4;
            label1.Text = "Model:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.MistyRose;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(146, 229);
            label3.Name = "label3";
            label3.Size = new Size(291, 25);
            label3.TabIndex = 5;
            label3.Text = "Ekonomi Sınıfı Koltuk Kapasitesi:";
            // 
            // txtBusKap
            // 
            txtBusKap.Location = new Point(443, 292);
            txtBusKap.Name = "txtBusKap";
            txtBusKap.Size = new Size(80, 27);
            txtBusKap.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.MistyRose;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(147, 292);
            label4.Name = "label4";
            label4.Size = new Size(290, 25);
            label4.TabIndex = 7;
            label4.Text = "Business Sınıfı Koltuk Kapasitesi:";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.LightSteelBlue;
            btnKaydet.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.Location = new Point(337, 347);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(145, 43);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Ekle";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGeriDon.Location = new Point(673, 395);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(115, 43);
            btnGeriDon.TabIndex = 9;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // UcakEkleFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(btnKaydet);
            Controls.Add(label4);
            Controls.Add(txtBusKap);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(txtEkoKap);
            Controls.Add(txtModel);
            Controls.Add(txtSeriNo);
            Name = "UcakEkleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Uçak Ekleme";
            Load += UcakEkleFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSeriNo;
        private TextBox txtModel;
        private TextBox txtEkoKap;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox txtBusKap;
        private Label label4;
        private Button btnKaydet;
        private Button btnGeriDon;
    }
}