using MySql.Data.MySqlClient;
using System.Data;

namespace WinFormsApp1
{
    public partial class Paket_Tersedia : Form
    {
        public Paket_Tersedia()
        {
            InitializeComponent();
            this.Load += Paket_Tersedia_Load;
        }

        private void Paket_Tersedia_Load(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (MySqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT p.id_paket, p.no_resi AS NoResi, p.nama_barang AS NamaBarang,
                               CONCAT(l.nama_lokasi, ' - ', l.kota) AS LokasiSekarang,
                               p.nama_pengirim AS Pengirim, p.nama_penerima AS Penerima,
                               p.alamat_penerima AS AlamatTujuan,
                               p.berat AS BeratKg, ly.nama_layanan AS Layanan,
                               p.status_pengiriman AS Status
                        FROM paket p
                        JOIN lokasi l ON l.id_lokasi = p.id_lokasi_sekarang
                        JOIN layanan ly ON ly.id_layanan = p.id_layanan
                        WHERE p.id_lokasi_sekarang = @idLokasi
                          AND p.status_pengiriman IN ('DI_GUDANG','MENUNGGU_PENGAMBILAN')
                        ORDER BY p.created_at DESC";
                    using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@idLokasi", Session.IdLokasi);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvPaket.DataSource = dt;
                        if (dgvPaket.Columns.Contains("id_paket") && dgvPaket.Columns["id_paket"] is DataGridViewColumn colId)
                            colId.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat paket tersedia:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnLihatDetail_Click(object sender, EventArgs e)
        {
            if (dgvPaket.CurrentRow == null)
            {
                MessageBox.Show("Pilih paket terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvPaket.CurrentRow;
            string detail =
                $"No Resi: {row.Cells["NoResi"].Value}\n" +
                $"Nama Barang: {row.Cells["NamaBarang"].Value}\n" +
                $"Lokasi: {row.Cells["LokasiSekarang"].Value}\n" +
                $"Pengirim: {row.Cells["Pengirim"].Value}\n" +
                $"Penerima: {row.Cells["Penerima"].Value}\n" +
                $"Alamat Tujuan: {row.Cells["AlamatTujuan"].Value}\n" +
                $"Berat: {row.Cells["BeratKg"].Value} kg\n" +
                $"Layanan: {row.Cells["Layanan"].Value}\n" +
                $"Status: {row.Cells["Status"].Value}";
            MessageBox.Show(detail, "Detail Paket", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
