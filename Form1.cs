using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
       
        string konfigurasi = "server=localhost;username=root;database=db_laundry_remedial2";
        public Form1()
        {
            InitializeComponent();
        }
        public void tampil()
        {
            MySqlConnection koneksi = new MySqlConnection(konfigurasi);
            try
            {
                koneksi.Open();
                string query = "SELECT * tb_order_laundry";
                MySqlCommand cmd = new MySqlCommand(query);
                MySqlDataAdapter da = new MySqlDataAdapter(query, koneksi);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLaundry.DataSource = dt;
                AturKolomDataGridview();
                prosesstatusdataRingkasan(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data:" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AturKolomDataGridview()
        {
            dgvLaundry.Columns.Contains("id_order");
            dgvLaundry.Columns["id_order"].Visible = false;
            dgvLaundry.Columns["kode_order"].HeaderText = "Kode order";
            dgvLaundry.Columns["nama_pelanggan"].HeaderText = "Nama Pelanggan";
            dgvLaundry.Columns["jenis_layanan"].HeaderText = "Jenis layanan";
            dgvLaundry.Columns["berat_kg"].HeaderText = "Berat (kg)";
            dgvLaundry.Columns["total_biaya"].HeaderText = "Total Biaya";
            dgvLaundry.Columns["status_cucian"].HeaderText = "Status Cucian";

            dgvLaundry.Columns["total_biaya"].DefaultCellStyle.Format = "NO";
            dgvLaundry.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void prosesstatusdataRingkasan(DataTable dt)
        {
            decimal totalPendapatan = 0;
            int totalorder = dt.Rows.Count;
            label7.Text = $"Total Order: {totalorder} Data";
            label8.Text = $"Total Pendapatan: Rp {totalPendapatan.ToString("NO", new System.Globalization.CultureInfo("id-ID"))}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tampil();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKodeOrder.Text) ||
                string.IsNullOrWhiteSpace(txtNamaPelanggan.Text) ||
                string.IsNullOrWhiteSpace(txtJenisLayanan.Text) ||
                string.IsNullOrWhiteSpace(txtBerat.Text) ||
                string.IsNullOrWhiteSpace(txtTotalBiaya.Text))
            {
                MessageBox.Show("Semua field harus diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool isBeratValid = int.TryParse(txtBerat.Text.Trim(), out int berat);
            bool isBiayaValid = int.TryParse(txtTotalBiaya.Text.Trim(), out int totalbiaya);

            if (!isBeratValid || !isBiayaValid)
            {
                MessageBox.Show("Berat dan Total Biaya harus berupa angka.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (MySqlConnection koneksi = new MySqlConnection(konfigurasi))
            {
                try
                {
                    koneksi.Open();
                    string query = "INSERT INTO tb_order_laundry (kode_order, jenis_kelamin,berat_kg, total_biaya, status_cucian) VALUES (@kode_order, @nama_pelanggan, @berat_kg, @total_biaya, @status_cucian)";
                    using (MySqlCommand cmd = new MySqlCommand(query, koneksi))
                    {
                        cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text.Trim());
                        cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text.Trim());
                        cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text.Trim());
                        cmd.Parameters.AddWithValue("@berat_kg", berat);
                    }
                    {
                        MessageBox.Show("data order berhasil di tambahkan", "informasi", MessageBoxButtons.OK ,MessageBoxIcon.Information);
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                    {
                        MessageBox.Show("Kode order sudah ada.", "peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }
                    else
                    {
                        MessageBox.Show("terjadi kesalahan database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void BersihkanInput()
        {
            txtKodeOrder.Clear();
            txtNamaPelanggan.Clear();
            txtJenisLayanan.Clear();
            txtBerat.Clear();
            txtTotalBiaya.Clear();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {

        }
    }
}
