using System.Windows.Forms;
namespace Uçak_Rezervasyon_Sistemi
{
    partial class MusteriGiris
    {
      
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnMusteriGirisYap;
        private System.Windows.Forms.TextBox txtMusteriSifre;
        private System.Windows.Forms.Label lblMusteriSifre;
        private System.Windows.Forms.TextBox txtMusteriTcNo;
        private System.Windows.Forms.Label lblMusteriTcNo;

        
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusteriGiris));
            btnMusteriGirisYap = new Button();
            txtMusteriSifre = new TextBox();
            lblMusteriSifre = new Label();
            txtMusteriTcNo = new TextBox();
            lblMusteriTcNo = new Label();
            SuspendLayout();
            // 
            // btnMusteriGirisYap
            // 
            btnMusteriGirisYap.BackColor = Color.DarkSalmon;
            btnMusteriGirisYap.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnMusteriGirisYap.Location = new Point(253, 244);
            btnMusteriGirisYap.Name = "btnMusteriGirisYap";
            btnMusteriGirisYap.Size = new Size(119, 38);
            btnMusteriGirisYap.TabIndex = 9;
            btnMusteriGirisYap.Text = "Giriş Yap";
            btnMusteriGirisYap.UseVisualStyleBackColor = false;
            btnMusteriGirisYap.Click += btnMusteriGirisYap_Click;
            // 
            // txtMusteriSifre
            // 
            txtMusteriSifre.Location = new Point(218, 199);
            txtMusteriSifre.Name = "txtMusteriSifre";
            txtMusteriSifre.PasswordChar = '*';
            txtMusteriSifre.Size = new Size(209, 27);
            txtMusteriSifre.TabIndex = 8;
            // 
            // lblMusteriSifre
            // 
            lblMusteriSifre.AutoSize = true;
            lblMusteriSifre.BackColor = Color.Lavender;
            lblMusteriSifre.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMusteriSifre.Location = new Point(154, 199);
            lblMusteriSifre.Name = "lblMusteriSifre";
            lblMusteriSifre.Size = new Size(58, 25);
            lblMusteriSifre.TabIndex = 7;
            lblMusteriSifre.Text = "Şifre:";
            // 
            // txtMusteriTcNo
            // 
            txtMusteriTcNo.Location = new Point(218, 156);
            txtMusteriTcNo.Name = "txtMusteriTcNo";
            txtMusteriTcNo.Size = new Size(209, 27);
            txtMusteriTcNo.TabIndex = 6;
            // 
            // lblMusteriTcNo
            // 
            lblMusteriTcNo.AutoSize = true;
            lblMusteriTcNo.BackColor = Color.Lavender;
            lblMusteriTcNo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMusteriTcNo.Location = new Point(85, 156);
            lblMusteriTcNo.Name = "lblMusteriTcNo";
            lblMusteriTcNo.Size = new Size(127, 25);
            lblMusteriTcNo.TabIndex = 5;
            lblMusteriTcNo.Text = "Kullanıcı Adı:";
            // 
            // MusteriGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(573, 386);
            Controls.Add(btnMusteriGirisYap);
            Controls.Add(txtMusteriSifre);
            Controls.Add(lblMusteriSifre);
            Controls.Add(txtMusteriTcNo);
            Controls.Add(lblMusteriTcNo);
            Name = "MusteriGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Müşteri Girişi";
            Load += MusteriGiris_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}