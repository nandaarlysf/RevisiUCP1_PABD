using MySql.Data.MySqlClient; // Library MySQL
using System;
using System.Data;
using System.Windows.Forms;

namespace RevisiUCP1
{
    public partial class Form1 : Form
    {
        // Pastikan Pwd sesuai dengan password database kamu
        string connectionString = "Server=127.0.0.1;Database=db_hidrasi;Uid=root;Pwd=Nanda12345;";
        MySqlConnection koneksi;

        public Form1()
        {
            InitializeComponent();
            koneksi = new MySqlConnection(connectionString);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TampilData();
        }

        private void btnKoneksi_Click(object sender, EventArgs e)
        {
            try
            {
                if (koneksi.State == ConnectionState.Open) koneksi.Close();

                koneksi.Open();
                lblStatusKoneksi.Text = "Status Koneksi: Berhasil Terhubung";
                lblStatusKoneksi.ForeColor = System.Drawing.Color.Green;
                koneksi.Close();
            }
            catch (Exception ex)
            {
                lblStatusKoneksi.Text = "Status Koneksi: Gagal - " + ex.Message;
                lblStatusKoneksi.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtVolume.Text))
                {
                    MessageBox.Show("Volume air tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "INSERT INTO Hidrasi (Tgl_input, volume, keterangan) VALUES (@tgl, @vol, @ket)";

                // Gunakan MySqlCommand dan masukkan objek koneksi
                MySqlCommand cmd = new MySqlCommand(query, koneksi);
                cmd.Parameters.AddWithValue("@tgl", dtpTanggal.Value);
                cmd.Parameters.AddWithValue("@vol", Convert.ToInt32(txtVolume.Text));
                cmd.Parameters.AddWithValue("@ket", txtKeterangan.Text);

                koneksi.Open();
                cmd.ExecuteNonQuery();
                koneksi.Close();

                MessageBox.Show("Data berhasil disimpan!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BersihkanInput();
                TampilData();
            }
            catch (Exception ex)
            {
                if (koneksi.State == ConnectionState.Open) koneksi.Close();
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TampilData()
        {
            try
            {
                string query = "SELECT * FROM hidrasi ORDER BY Tgl_input DESC";
                MySqlDataAdapter da = new MySqlDataAdapter(query, koneksi);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDataHidrasi.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            try
            {
                // MySQL menggunakan DATE() bukan CONVERT(DATE, ...)
                string query = "SELECT * FROM Hidrasi WHERE DATE(Tgl_input) = @tanggal";
                MySqlCommand cmd = new MySqlCommand(query, koneksi);
                cmd.Parameters.AddWithValue("@tanggal", dtpCariTanggal.Value.ToString("yyyy-MM-dd"));

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    dgvDataHidrasi.DataSource = dt;
                    MessageBox.Show($"Ditemukan {dt.Rows.Count} data.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Data tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TampilData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencari: " + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDataHidrasi.SelectedRows.Count == 0) return;

                int id = Convert.ToInt32(dgvDataHidrasi.SelectedRows[0].Cells["Record_id"].Value);
                string query = "UPDATE Hidrasi SET Tgl_input = @tgl, volume = @vol, keterangan = @ket WHERE Record_id = @id";

                MySqlCommand cmd = new MySqlCommand(query, koneksi);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@tgl", dtpTanggal.Value);
                cmd.Parameters.AddWithValue("@vol", Convert.ToInt32(txtVolume.Text));
                cmd.Parameters.AddWithValue("@ket", txtKeterangan.Text);

                koneksi.Open();
                cmd.ExecuteNonQuery();
                koneksi.Close();

                MessageBox.Show("Data diperbarui!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TampilData();
            }
            catch (Exception ex)
            {
                if (koneksi.State == ConnectionState.Open) koneksi.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDataHidrasi.SelectedRows.Count == 0) return;

                if (MessageBox.Show("Hapus data?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvDataHidrasi.SelectedRows[0].Cells["Record_id"].Value);
                    string query = "DELETE FROM Hidrasi WHERE Record_id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, koneksi);
                    cmd.Parameters.AddWithValue("@id", id);

                    koneksi.Open();
                    cmd.ExecuteNonQuery();
                    koneksi.Close();
                    TampilData();
                }
            }
            catch (Exception ex)
            {
                if (koneksi.State == ConnectionState.Open) koneksi.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnHitungTotal_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT SUM(volume) FROM Hidrasi";
                MySqlCommand cmd = new MySqlCommand(query, koneksi);

                koneksi.Open();
                object hasil = cmd.ExecuteScalar();
                koneksi.Close();

                lblTotalVolume.Text = "Total: " + (hasil != DBNull.Value ? hasil.ToString() : "0") + " ml";
            }
            catch (Exception ex)
            {
                if (koneksi.State == ConnectionState.Open) koneksi.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvDataHidrasi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDataHidrasi.Rows[e.RowIndex];
                dtpTanggal.Value = Convert.ToDateTime(row.Cells["Tgl_input"].Value);
                txtVolume.Text = row.Cells["volume"].Value.ToString();
                txtKeterangan.Text = row.Cells["keterangan"].Value.ToString();
            }
        }

        private void BersihkanInput()
        {
            txtVolume.Clear();
            txtKeterangan.Clear();
            dtpTanggal.Value = DateTime.Now;
        }

        private void btnTampilSemua_Click(object sender, EventArgs e)
        {
            TampilData();
        }
    }
}