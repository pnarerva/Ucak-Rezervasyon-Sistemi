using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public partial class UcuslariGoruntuleFormu : Form
    {
        public UcuslariGoruntuleFormu()
        {
            InitializeComponent();
            this.Text = "Tüm Uçuşlar Listesi";
        }

        private void UcuslariGoruntuleFormu_Load(object sender, EventArgs e)
        {
            UcuslariYukle();
        }
        private void UcuslariYukle()
        {
            try
            {
                List<Ucus> ucusListesi = Ucus.TumUcuslariGetir()
                                             .OrderByDescending(u => u.KalkisZamani)
                                             .ToList();

                if (ucusListesi != null && ucusListesi.Count > 0)
                {
                    dataGridView1.DataSource = ucusListesi;
                    FormatGrid();
                    Renklendir();
                }
                else
                {
                    MessageBox.Show("Sistemde kayıtlı uçuş bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uçuşlar yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Tarihi geçen uçuşları gri renkli gösteriyoruz.
        private void Renklendir()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is Ucus ucus)
                {
                    if (ucus.KalkisZamani < DateTime.Now)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.DarkGray;
                    }
                }
            }
        }

        private void FormatGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dataGridView1.Columns["Id"] != null) dataGridView1.Columns["Id"].Visible = false;
            if (dataGridView1.Columns["AtananUcak"] != null) dataGridView1.Columns["AtananUcak"].Visible = false;
            if (dataGridView1.Columns["AktifMi"] != null) dataGridView1.Columns["AktifMi"].Visible = false;

            if (dataGridView1.Columns["UcusNo"] != null) dataGridView1.Columns["UcusNo"].HeaderText = "Uçuş No";
            if (dataGridView1.Columns["KalkisYeri"] != null) dataGridView1.Columns["KalkisYeri"].HeaderText = "Kalkış Yeri";
            if (dataGridView1.Columns["VarisYeri"] != null) dataGridView1.Columns["VarisYeri"].HeaderText = "Varış Yeri";

            if (dataGridView1.Columns["KalkisZamani"] != null)
            {
                dataGridView1.Columns["KalkisZamani"].HeaderText = "Tarih";
                dataGridView1.Columns["KalkisZamani"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }

            if (dataGridView1.Columns["TabanFiyat"] != null)
            {
                dataGridView1.Columns["TabanFiyat"].HeaderText = "Baz Fiyat";
                dataGridView1.Columns["TabanFiyat"].DefaultCellStyle.Format = "C2";
            }

            if (dataGridView1.Columns["Kapasite"] != null) dataGridView1.Columns["Kapasite"].HeaderText = "Toplam Koltuk";
            if (dataGridView1.Columns["DoluKoltukSayisi"] != null) dataGridView1.Columns["DoluKoltukSayisi"].HeaderText = "Dolu Koltuk";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}