namespace Uçak_Rezervasyon_Sistemi
{
    partial class UcakGuncelleSilFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcakGuncelleSilFormu));
            txtSeriNo = new TextBox();
            txtModel = new TextBox();
            txtEkoKap = new TextBox();
            txtBusKap = new TextBox();
            btnBul = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnGeriDon = new Button();
            SuspendLayout();
            // 
            // txtSeriNo
            // 
            txtSeriNo.Font = new Font("Segoe UI", 11F);
            txtSeriNo.Location = new Point(276, 95);
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Size = new Size(180, 32);
            txtSeriNo.TabIndex = 0;
            // 
            // txtModel
            // 
            txtModel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtModel.Location = new Point(276, 159);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(180, 31);
            txtModel.TabIndex = 1;
            // 
            // txtEkoKap
            // 
            txtEkoKap.Font = new Font("Segoe UI", 11F);
            txtEkoKap.Location = new Point(398, 225);
            txtEkoKap.Name = "txtEkoKap";
            txtEkoKap.Size = new Size(58, 32);
            txtEkoKap.TabIndex = 2;
            // 
            // txtBusKap
            // 
            txtBusKap.Font = new Font("Segoe UI", 11F);
            txtBusKap.Location = new Point(398, 294);
            txtBusKap.Name = "txtBusKap";
            txtBusKap.Size = new Size(58, 32);
            txtBusKap.TabIndex = 3;
            // 
            // btnBul
            // 
            btnBul.BackColor = Color.PowderBlue;
            btnBul.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBul.Location = new Point(462, 93);
            btnBul.Name = "btnBul";
            btnBul.Size = new Size(80, 34);
            btnBul.TabIndex = 4;
            btnBul.Text = "Bul";
            btnBul.UseVisualStyleBackColor = false;
            btnBul.Click += btnBul_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.LightSteelBlue;
            btnGuncelle.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGuncelle.Location = new Point(310, 363);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(102, 36);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.LightSteelBlue;
            btnSil.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSil.Location = new Point(418, 363);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(102, 36);
            btnSil.TabIndex = 6;
            btnSil.Text = "Uçağı Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.MistyRose;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(60, 98);
            label1.Name = "label1";
            label1.Size = new Size(210, 25);
            label1.TabIndex = 7;
            label1.Text = "Aranan Uçağın Seri No:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.MistyRose;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(199, 162);
            label2.Name = "label2";
            label2.Size = new Size(71, 25);
            label2.TabIndex = 8;
            label2.Text = "Model:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.MistyRose;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(101, 228);
            label3.Name = "label3";
            label3.Size = new Size(291, 25);
            label3.TabIndex = 9;
            label3.Text = "Ekonomi Sınıfı Koltuk Kapasitesi:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.MistyRose;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(101, 296);
            label4.Name = "label4";
            label4.Size = new Size(290, 25);
            label4.TabIndex = 10;
            label4.Text = "Business Sınıfı Koltuk Kapasitesi:";
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackColor = Color.LightSteelBlue;
            btnGeriDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGeriDon.Location = new Point(686, 402);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(102, 36);
            btnGeriDon.TabIndex = 11;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = false;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // UcakGuncelleSilFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeriDon);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnBul);
            Controls.Add(txtBusKap);
            Controls.Add(txtEkoKap);
            Controls.Add(txtModel);
            Controls.Add(txtSeriNo);
            Name = "UcakGuncelleSilFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Uçak Yönetimi";
            Load += UcakGuncelleSilFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSeriNo;
        private TextBox txtModel;
        private TextBox txtEkoKap;
        private TextBox txtBusKap;
        private Button btnBul;
        private Button btnGuncelle;
        private Button btnSil;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnGeriDon;
    }
}