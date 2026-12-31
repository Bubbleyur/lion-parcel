using MySql.Data.MySqlClient;
using System.Data;

namespace WinFormsApp1
{
    public partial class Paket_Saya : Form
    {
        private string _filterStatus = "SEMUA";

        public Paket_Saya()
        {
            InitializeComponent();
            this.Load += Paket_Saya_Load;
        }

        private void Paket_Saya_Load(object? sender, EventArgs e)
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
                        SELECT dp.id_pengiriman, p.id_paket, p.no_resi AS NoResi, p.nama_barang AS NamaBarang,
                               CONCAT(la.nama_lokasi, ' - ', la.kota) AS Asal,
                               p.alamat_penerima AS Tujuan,
                               CONCAT(p.nama_penerima, ' (', p.telp_penerima, ')') AS Penerima,
                               p.berat AS BeratKg, ly.nama_layanan AS Layanan,
                               p.status_pengiriman AS StatusPaket,
                               pg.status_pengiriman AS StatusPengiriman
                        FROM detail_pengiriman dp
                        JOIN pengiriman pg ON pg.id_pengiriman = dp.id_pengiriman
                        JOIN paket p ON p.id_paket = dp.id_paket
                        JOIN layanan ly ON ly.id_layanan = p.id_layanan
                        JOIN lokasi la ON la.id_lokasi = p.id_lokasi_asal
                        WHERE pg.id_kurir = @idKurir
                          AND pg.status_pengiriman IN ('MENUNGGU','DALAM_PERJALANAN')";

                    if (_filterStatus == "DALAM_PENGANTARAN")
                        sql += " AND p.status_pengiriman = 'DALAM_PENGANTARAN' AND NOT EXISTS (SELECT 1 FROM history_pengiriman h WHERE h.id_paket=p.id_paket AND h.id_user=@idUser AND h.keterangan LIKE '%Dititipkan%' AND h.created_at = (SELECT MAX(h2.created_at) FROM history_pengiriman h2 WHERE h2.id_paket=p.id_paket AND h2.id_user=@idUser))";
                    else if (_filterStatus == "DITITIPKAN")
                        sql += " AND p.status_pengiriman = 'DALAM_PENGANTARAN' AND EXISTS (SELECT 1 FROM history_pengiriman h WHERE h.id_paket=p.id_paket AND h.id_user=@idUser AND h.keterangan LIKE '%Dititipkan%' AND h.created_at = (SELECT MAX(h2.created_at) FROM history_pengiriman h2 WHERE h2.id_paket=p.id_paket AND h2.id_user=@idUser))";
                    else if (_filterStatus == "SELESAI")
                        sql += " AND p.status_pengiriman IN ('DITERIMA','GAGAL_DIKIRIM')";

                    sql += " ORDER BY pg.created_at DESC, p.id_paket DESC";

                    using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@idKurir", Session.IdKurir);
                        da.SelectCommand.Parameters.AddWithValue("@idUser", Session.IdUser);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvPaket.DataSource = dt;
                        if (dgvPaket.Columns.Contains("id_paket") && dgvPaket.Columns["id_paket"] is DataGridViewColumn colPaket)
                            colPaket.Visible = false;
                        if (dgvPaket.Columns.Contains("id_pengiriman") && dgvPaket.Columns["id_pengiriman"] is DataGridViewColumn colPengiriman)
                            colPengiriman.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat paket saya:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSemua_Click(object sender, EventArgs e) { _filterStatus = "SEMUA"; LoadData(); }
        private void btnSedang_Click(object sender, EventArgs e) { _filterStatus = "DALAM_PENGANTARAN"; LoadData(); }
        private void btnDititipkan_Click(object sender, EventArgs e) { _filterStatus = "DITITIPKAN"; LoadData(); }
        private void btnSelesai_Click(object sender, EventArgs e) { _filterStatus = "SELESAI"; LoadData(); }

        private void btnRefresh_Click(object sender, EventArgs e) { LoadData(); }

        private void btnLihatDetail_Click(object sender, EventArgs e)
        {
            if (dgvPaket.CurrentRow == null) { MessageBox.Show("Pilih paket dulu."); return; }
            var row = dgvPaket.CurrentRow;
            string detail =
                $"No Resi: {row.Cells["NoResi"].Value}\n" +
                $"Barang: {row.Cells["NamaBarang"].Value}\n" +
                $"Asal: {row.Cells["Asal"].Value}\n" +
                $"Tujuan: {row.Cells["Tujuan"].Value}\n" +
                $"Penerima: {row.Cells["Penerima"].Value}\n" +
                $"Berat: {row.Cells["BeratKg"].Value} kg\n" +
                $"Layanan: {row.Cells["Layanan"].Value}\n" +
                $"Status Paket: {row.Cells["StatusPaket"].Value}\n" +
                $"Status Pengiriman: {row.Cells["StatusPengiriman"].Value}";
            MessageBox.Show(detail, "Detail Paket", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSerahTerima_Click(object sender, EventArgs e)
        {
            if (dgvPaket.CurrentRow == null) { MessageBox.Show("Pilih paket dulu."); return; }
            int idPaket = Convert.ToInt32(dgvPaket.CurrentRow.Cells["id_paket"].Value);
            int idPengiriman = Convert.ToInt32(dgvPaket.CurrentRow.Cells["id_pengiriman"].Value);
            using (var form = new Serah_Terima_Paket(idPaket, idPengiriman))
            {
                form.ShowDialog();
            }
            LoadData();
        }

        private void btnTitipkan_Click(object sender, EventArgs e)
        {
            if (dgvPaket.CurrentRow == null) { MessageBox.Show("Pilih paket dulu."); return; }
            int idPaket = Convert.ToInt32(dgvPaket.CurrentRow.Cells["id_paket"].Value);
            int idPengiriman = Convert.ToInt32(dgvPaket.CurrentRow.Cells["id_pengiriman"].Value);
            string statusPaket = dgvPaket.CurrentRow.Cells["StatusPaket"].Value?.ToString() ?? "";

            if (statusPaket != "DALAM_PENGANTARAN")
            {
                MessageBox.Show("Paket ini tidak dalam status DALAM_PENGANTARAN.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Tandai paket ini sebagai DITITIPKAN? (Menunggu konfirmasi gudang)", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            string sql = @"INSERT INTO history_pengiriman (id_paket, id_pengiriman, id_user, id_lokasi, status_pengiriman, keterangan, created_at)
                                           VALUES (@idPaket, @idPengiriman, @idUser, @idLokasi, 'DALAM_PENGANTARAN', @ket, NOW())";
                            using (MySqlCommand cmd = new MySqlCommand(sql, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@idPaket", idPaket);
                                cmd.Parameters.AddWithValue("@idPengiriman", idPengiriman);
                                cmd.Parameters.AddWithValue("@idUser", Session.IdUser);
                                cmd.Parameters.AddWithValue("@idLokasi", Session.IdLokasi);
                                cmd.Parameters.AddWithValue("@ket", "Dititipkan oleh kurir, menunggu konfirmasi gudang.");
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                            MessageBox.Show("Paket ditandai sebagai dititipkan (menunggu konfirmasi gudang).", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menandai paket:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
