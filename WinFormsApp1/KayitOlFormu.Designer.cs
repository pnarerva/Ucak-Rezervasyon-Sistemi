namespace Uçak_Rezervasyon_Sistemi
{
    partial class KayitOlFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KayitOlFormu));
            txtAdSoyad = new TextBox();
            txtTcNo = new TextBox();
            txtSifre = new TextBox();
            txtTelNo = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnKayitOl = new Button();
            SuspendLayout();
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(249, 58);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(245, 27);
            txtAdSoyad.TabIndex = 0;
            // 
            // txtTcNo
            // 
            txtTcNo.Location = new Point(249, 130);
            txtTcNo.Name = "txtTcNo";
            txtTcNo.Size = new Size(245, 27);
            txtTcNo.TabIndex = 1;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(249, 204);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(245, 27);
            txtSifre.TabIndex = 2;
            // 
            // txtTelNo
            // 
            txtTelNo.Location = new Point(249, 273);
            txtTelNo.Name = "txtTelNo";
            txtTelNo.Size = new Size(245, 27);
            txtTelNo.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.RosyBrown;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(136, 58);
            label1.Name = "label1";
            label1.Size = new Size(107, 25);
            label1.TabIndex = 4;
            label1.Text = "Ad Soyad :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.RosyBrown;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(56, 130);
            label2.Name = "label2";
            label2.Size = new Size(187, 25);
            label2.TabIndex = 5;
            label2.Text = "TC Kimlik Numarası :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.RosyBrown;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(180, 206);
            label3.Name = "label3";
            label3.Size = new Size(61, 25);
            label3.TabIndex = 6;
            label3.Text = "Şifre :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.RosyBrown;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(70, 275);
            label4.Name = "label4";
            label4.Size = new Size(171, 25);
            label4.TabIndex = 7;
            label4.Text = "Telefon Numarası :";
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.LightSteelBlue;
            btnKayitOl.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayitOl.Location = new Point(301, 326);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(131, 41);
            btnKayitOl.TabIndex = 8;
            btnKayitOl.Text = "Kaydol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // KayitOlFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(686, 425);
            Controls.Add(btnKayitOl);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTelNo);
            Controls.Add(txtSifre);
            Controls.Add(txtTcNo);
            Controls.Add(txtAdSoyad);
            Name = "KayitOlFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kaydol";
            Load += KayitOlFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAdSoyad;
        private TextBox txtTcNo;
        private TextBox txtSifre;
        private TextBox txtTelNo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnKayitOl;
    }
}