namespace Uçak_Rezervasyon_Sistemi
{
    partial class AnaSayfa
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaSayfa));
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            btnKayitOl = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(344, 398);
            button1.Name = "button1";
            button1.Size = new Size(222, 208);
            button1.TabIndex = 0;
            button1.Text = "ADMİN GİRİŞİ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 128, 128);
            button2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(845, 398);
            button2.Name = "button2";
            button2.Size = new Size(222, 208);
            button2.TabIndex = 1;
            button2.Text = "KULLANICI GİRİŞİ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Pink;
            label1.Font = new Font("Times New Roman", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label1.Location = new Point(73, 133);
            label1.Name = "label1";
            label1.Size = new Size(1224, 67);
            label1.TabIndex = 2;
            label1.Text = "UÇ UÇ HAVAYOLLARINA HOŞ GELDİNİZ!!!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Sienna;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(549, 706);
            label2.Name = "label2";
            label2.Size = new Size(322, 31);
            label2.TabIndex = 3;
            label2.Text = "Henüz Kullanıcı Değil Misin?";
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.LightGray;
            btnKayitOl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayitOl.Location = new Point(630, 740);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(158, 53);
            btnKayitOl.TabIndex = 4;
            btnKayitOl.Text = "Kaydol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // AnaSayfa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1355, 818);
            Controls.Add(btnKayitOl);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "AnaSayfa";
            StartPosition = FormStartPosition.CenterScreen;
            Tag = "";
            Text = "UÇAK REZERVASYON SİSTEMİ";
            TransparencyKey = Color.White;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private Button btnKayitOl;
    }
}
