using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class UcaklariGoruntuleFormu : Form
    {
        public UcaklariGoruntuleFormu()
        {
            InitializeComponent();
            this.Text = "Uçak Filosu";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void UcaklariGoruntuleFormu_Load(object sender, EventArgs e)
        {
            UcaklariListele();
        }

        private void UcaklariListele()
        {
            try
            {
                List<Ucak> ucakListesi = Ucak.TumUcaklariGetir();

                if (ucakListesi != null && ucakListesi.Count > 0)
                {
                    dgvUcaklar.DataSource = ucakListesi;
                    FormatGrid();

                    this.Text = $"Uçak Filosu ({ucakListesi.Count} Uçak)";
                }
                else
                {
                    MessageBox.Show("Sistemde kayıtlı uçak bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvUcaklar.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uçaklar listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            dgvUcaklar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUcaklar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUcaklar.ReadOnly = true;
            dgvUcaklar.AllowUserToAddRows = false;
            dgvUcaklar.MultiSelect = false;

            if (dgvUcaklar.Columns["Id"] != null) dgvUcaklar.Columns["Id"].Visible = false;
            if (dgvUcaklar.Columns["AktifMi"] != null) dgvUcaklar.Columns["AktifMi"].Visible = false;

            if (dgvUcaklar.Columns["Model"] != null)
                dgvUcaklar.Columns["Model"].HeaderText = "Uçak Modeli";

            if (dgvUcaklar.Columns["SeriNo"] != null)
                dgvUcaklar.Columns["SeriNo"].HeaderText = "Kuyruk/Seri No";

            if (dgvUcaklar.Columns["EkonomiKapasitesi"] != null)
                dgvUcaklar.Columns["EkonomiKapasitesi"].HeaderText = "Ekonomi Kapasite";

            if (dgvUcaklar.Columns["BusinessKapasitesi"] != null)
                dgvUcaklar.Columns["BusinessKapasitesi"].HeaderText = "Business Kapasite";

            if (dgvUcaklar.Columns["ToplamKapasite"] != null)
            {
                dgvUcaklar.Columns["ToplamKapasite"].HeaderText = "TOPLAM KOLTUK";
                dgvUcaklar.Columns["ToplamKapasite"].DefaultCellStyle.Font = new System.Drawing.Font(dgvUcaklar.Font, System.Drawing.FontStyle.Bold);
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}