using MySql.Data.MySqlClient;
using System.Data;

namespace WinFormsApp1
{
    public partial class Serah_Terima_Paket : Form
    {
        private readonly int? _preselectIdPaket;
        private readonly int? _preselectIdPengiriman;

        public Serah_Terima_Paket()
        {
            InitializeComponent();
            this.Load += Serah_Terima_Paket_Load;
        }

        public Serah_Terima_Paket(int idPaket, int idPengiriman) : this()
        {
            _preselectIdPaket = idPaket;
            _preselectIdPengiriman = idPengiriman;
        }

        private void Serah_Terima_Paket_Load(object? sender, EventArgs e)
        {
            LoadPaketAktif();
        }

        private void LoadPaketAktif()
        {
            try
            {
                using (MySqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT dp.id_pengiriman, p.id_paket,
                               CONCAT(p.no_resi, ' - ', p.nama_barang, ' (', p.status_pengiriman, ')') AS DisplayText
                        FROM detail_pengiriman dp
                        JOIN pengiriman pg ON pg.id_pengiriman = dp.id_pengiriman
                        JOIN paket p ON p.id_paket = dp.id_paket
                        WHERE pg.id_kurir = @idKurir
                          AND pg.status_pengiriman IN ('MENUNGGU','DALAM_PERJALANAN')
                          AND p.status_pengiriman = 'DALAM_PENGANTARAN'
                        ORDER BY p.created_at DESC";
                    using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@idKurir", Session.IdKurir);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cmbPaket.DisplayMember = "DisplayText";
                        cmbPaket.ValueMember = "id_paket";
                        cmbPaket.DataSource = dt;
                    }
                }

                if (_preselectIdPaket.HasValue)
                {
                    cmbPaket.SelectedValue = _preselectIdPaket.Value;
                }

                TampilkanDetail();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat daftar paket:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbPaket_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPaket.SelectedIndex < 0 || cmbPaket.SelectedValue == null || cmbPaket.SelectedValue is DataRowView)
                return;
            TampilkanDetail();
        }

        private void TampilkanDetail()
        {
            if (cmbPaket.SelectedIndex < 0 || cmbPaket.SelectedValue == null || cmbPaket.SelectedValue is DataRowView)
            {
                lblDetail.Text = "Pilih paket untuk melihat detail.";
                return;
            }

            try
            {
                int idPaket = Convert.ToInt32(cmbPaket.SelectedValue);
                using (MySqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT p.no_resi, p.nama_barang, p.nama_penerima, p.telp_penerima, p.alamat_penerima,
                               p.status_pengiriman, l.nama_lokasi, l.kota
                        FROM paket p
                        LEFT JOIN lokasi l ON l.id_lokasi = p.id_lokasi_sekarang
                        WHERE p.id_paket = @idPaket LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idPaket", idPaket);
                        using (MySqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                lblDetail.Text =
                                    $"Resi: {r["no_resi"]}\n" +
                                    $"Barang: {r["nama_barang"]}\n" +
                                    $"Penerima: {r["nama_penerima"]} ({r["telp_penerima"]})\n" +
                                    $"Alamat: {r["alamat_penerima"]}\n" +
                                    $"Lokasi sekarang: {r["nama_lokasi"]} - {r["kota"]}\n" +
                                    $"Status: {r["status_pengiriman"]}";
                                if (string.IsNullOrWhiteSpace(txtNamaPenerima.Text))
                                    txtNamaPenerima.Text = r["nama_penerima"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblDetail.Text = "Gagal memuat detail: " + ex.Message;
            }
        }

        private int GetSelectedIdPengiriman()
        {
            if (cmbPaket.SelectedItem is DataRowView drv)
                return Convert.ToInt32(drv["id_pengiriman"]);
            // fallback: query
            int idPaket = Convert.ToInt32(cmbPaket.SelectedValue);
            using (MySqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT dp.id_pengiriman FROM detail_pengiriman dp
                               JOIN pengiriman pg ON pg.id_pengiriman = dp.id_pengiriman
                               WHERE dp.id_paket=@idPaket AND pg.id_kurir=@idKurir
                               ORDER BY dp.id_detail_pengiriman DESC LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPaket", idPaket);
                    cmd.Parameters.AddWithValue("@idKurir", Session.IdKurir);
                    object? o = cmd.ExecuteScalar();
                    return o == null ? 0 : Convert.ToInt32(o);
                }
            }
        }

        private void btnKirimKonfirmasi_Click(object sender, EventArgs e)
        {
            if (cmbPaket.SelectedIndex < 0 || cmbPaket.SelectedValue == null || cmbPaket.SelectedValue is DataRowView)
            {
                MessageBox.Show("Pilih paket terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string namaPenerima = txtNamaPenerima.Text.Trim();
            string catatan = txtCatatan.Text.Trim();
            if (string.IsNullOrWhiteSpace(namaPenerima))
            {
                MessageBox.Show("Nama penerima wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPaket = Convert.ToInt32(cmbPaket.SelectedValue);
            int idPengiriman = GetSelectedIdPengiriman();
            if (idPengiriman == 0)
            {
                MessageBox.Show("Data pengiriman paket tidak ditemukan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                "Kirim serah terima ini ke gudang untuk konfirmasi?\nStatus paket belum final sampai gudang mengonfirmasi.",
                "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
                            string ket = $"Diserahkan ke penerima: {namaPenerima}. Catatan: {(string.IsNullOrWhiteSpace(catatan) ? "-" : catatan)}. Menunggu konfirmasi gudang.";

                            string sqlHistory = @"
                                INSERT INTO history_pengiriman
                                (id_paket, id_pengiriman, id_user, id_lokasi, status_pengiriman, keterangan, created_at)
                                VALUES (@idPaket, @idPengiriman, @idUser, @idLokasi, 'DALAM_PENGANTARAN', @ket, NOW())";
                            using (MySqlCommand cmd = new MySqlCommand(sqlHistory, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@idPaket", idPaket);
                                cmd.Parameters.AddWithValue("@idPengiriman", idPengiriman);
                                cmd.Parameters.AddWithValue("@idUser", Session.IdUser);
                                cmd.Parameters.AddWithValue("@idLokasi", Session.IdLokasi);
                                cmd.Parameters.AddWithValue("@ket", ket);
                                cmd.ExecuteNonQuery();
                            }

                            string sqlPengiriman = @"
                                UPDATE pengiriman
                                SET keterangan = @ket
                                WHERE id_pengiriman = @idPengiriman AND id_kurir = @idKurir";
                            using (MySqlCommand cmd = new MySqlCommand(sqlPengiriman, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@ket", "Ada paket diserahkan kurir, menunggu konfirmasi gudang.");
                                cmd.Parameters.AddWithValue("@idPengiriman", idPengiriman);
                                cmd.Parameters.AddWithValue("@idKurir", Session.IdKurir);
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                            MessageBox.Show("Serah terima berhasil dikirim. Menunggu konfirmasi gudang.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtCatatan.Clear();
                            LoadPaketAktif();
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
                MessageBox.Show("Gagal menyimpan serah terima:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGagalKirim_Click(object sender, EventArgs e)
        {
            if (cmbPaket.SelectedIndex < 0 || cmbPaket.SelectedValue == null || cmbPaket.SelectedValue is DataRowView)
            {
                MessageBox.Show("Pilih paket terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string catatan = txtCatatan.Text.Trim();
            if (string.IsNullOrWhiteSpace(catatan))
            {
                MessageBox.Show("Isi catatan/alasan gagal kirim.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPaket = Convert.ToInt32(cmbPaket.SelectedValue);
            int idPengiriman = GetSelectedIdPengiriman();
            if (idPengiriman == 0) { MessageBox.Show("Data pengiriman tidak ditemukan."); return; }

            var confirm = MessageBox.Show("Tandai paket ini GAGAL DIKIRIM? (Menunggu konfirmasi gudang)", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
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
                            string ket = $"Gagal dikirim oleh kurir. Catatan: {catatan}. Menunggu konfirmasi gudang.";
                            string sqlHistory = @"INSERT INTO history_pengiriman
                                (id_paket, id_pengiriman, id_user, id_lokasi, status_pengiriman, keterangan, created_at)
                                VALUES (@idPaket, @idPengiriman, @idUser, @idLokasi, 'DALAM_PENGANTARAN', @ket, NOW())";
                            using (MySqlCommand cmd = new MySqlCommand(sqlHistory, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@idPaket", idPaket);
                                cmd.Parameters.AddWithValue("@idPengiriman", idPengiriman);
                                cmd.Parameters.AddWithValue("@idUser", Session.IdUser);
                                cmd.Parameters.AddWithValue("@idLokasi", Session.IdLokasi);
                                cmd.Parameters.AddWithValue("@ket", ket);
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                            MessageBox.Show("Laporan gagal kirim dicatat. Menunggu konfirmasi gudang.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtCatatan.Clear();
                            LoadPaketAktif();
                        }
                        catch { tx.Rollback(); throw; }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan laporan:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
