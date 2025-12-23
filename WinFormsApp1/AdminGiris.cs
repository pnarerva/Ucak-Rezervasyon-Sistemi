using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class AdminGiris : Form
    {
        public AdminGiris()
        {
            InitializeComponent();
        }

        private void btnAdminGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtAdminID.Text.Trim();
            string sifre = txtAdminSifre.Text.Trim();

            //Boş alan bırakılmış mı diye kontrol ediyoruz.
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Kullanıcı Adı ve Şifre alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Admin islemci = new Admin();
                Admin girisYapan = (Admin)islemci.GirisYap(kullaniciAdi, sifre);//Admin sınıfı üzerindeki override methodumuz olan GirisYap methodunu çağırarak adminin var olup olmadığını kontrol ediyoruz.

                if (girisYapan != null)
                {
                    MessageBox.Show("Yönetici Girişi Başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AdminFormu adminPaneli = new AdminFormu();
                    adminPaneli.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdminGiris_Load(object sender, EventArgs e)
        {
        }
        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(AdminGiris));
            btnAdminGirisYap = new Button();
            txtAdminSifre = new TextBox();
            lblAdminSifre = new Label();
            txtAdminID = new TextBox();
            lblAdminID = new Label();
            SuspendLayout();
            // 
            // btnAdminGirisYap
            // 
            btnAdminGirisYap.BackColor = Color.DarkSalmon;
            btnAdminGirisYap.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnAdminGirisYap.Location = new Point(262, 246);
            btnAdminGirisYap.Name = "btnAdminGirisYap";
            btnAdminGirisYap.Size = new Size(119, 38);
            btnAdminGirisYap.TabIndex = 9;
            btnAdminGirisYap.Text = "Giriş Yap";
            btnAdminGirisYap.UseVisualStyleBackColor = false;
            btnAdminGirisYap.Click += btnAdminGirisYap_Click;
            // 
            // txtAdminSifre
            // 
            txtAdminSifre.Location = new Point(223, 201);
            txtAdminSifre.Name = "txtAdminSifre";
            txtAdminSifre.PasswordChar = '*';
            txtAdminSifre.Size = new Size(209, 27);
            txtAdminSifre.TabIndex = 8;
            // 
            // lblAdminSifre
            // 
            lblAdminSifre.AutoSize = true;
            lblAdminSifre.BackColor = Color.Lavender;
            lblAdminSifre.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdminSifre.Location = new Point(161, 202);
            lblAdminSifre.Name = "lblAdminSifre";
            lblAdminSifre.Size = new Size(56, 25);
            lblAdminSifre.TabIndex = 7;
            lblAdminSifre.Text = "Şifre:";
            // 
            // txtAdminID
            // 
            txtAdminID.Location = new Point(223, 163);
            txtAdminID.Name = "txtAdminID";
            txtAdminID.Size = new Size(209, 27);
            txtAdminID.TabIndex = 6;
            // 
            // lblAdminID
            // 
            lblAdminID.AutoSize = true;
            lblAdminID.BackColor = Color.Lavender;
            lblAdminID.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdminID.Location = new Point(93, 163);
            lblAdminID.Name = "lblAdminID";
            lblAdminID.Size = new Size(124, 25);
            lblAdminID.TabIndex = 5;
            lblAdminID.Text = "Kullanıcı Adı:";
            lblAdminID.Click += lblAdminID_Click;
            // 
            // AdminGiris
            // 
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(573, 386);
            Controls.Add(btnAdminGirisYap);
            Controls.Add(txtAdminSifre);
            Controls.Add(lblAdminSifre);
            Controls.Add(txtAdminID);
            Controls.Add(lblAdminID);
            Name = "AdminGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Girişi";
            Load += AdminGiris_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnAdminGirisYap;
        private TextBox txtAdminSifre;
        private Label lblAdminSifre;
        private TextBox txtAdminID;
        private Label lblAdminID;

        private void lblAdminID_Click(object sender, EventArgs e)
        {

        }
    }
}