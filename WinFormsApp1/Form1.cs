using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            lblNamaKurir.Text = Session.Nama;
            lblLokasi.Text = $"Sistem Ekspedisi - {Session.NamaLokasi} ({Session.KotaLokasi})";

            try
            {
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat dashboard:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDashboard()
        {
            using (MySqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();

                lblPaketTersediaCount.Text = GetCount(conn, @"
                    SELECT COUNT(*) FROM paket
                    WHERE id_lokasi_sekarang = @idLokasi
                      AND status_pengiriman IN ('DI_GUDANG','MENUNGGU_PENGAMBILAN')", cmd =>
                {
                    cmd.Parameters.AddWithValue("@idLokasi", Session.IdLokasi);
                }).ToString();

                lblSedangDibawaCount.Text = GetCount(conn, @"
                    SELECT COUNT(DISTINCT dp.id_paket)
                    FROM detail_pengiriman dp
                    JOIN pengiriman p ON p.id_pengiriman = dp.id_pengiriman
                    JOIN paket pk ON pk.id_paket = dp.id_paket
                    WHERE p.id_kurir = @idKurir
                      AND p.status_pengiriman IN ('MENUNGGU','DALAM_PERJALANAN')
                      AND pk.status_pengiriman = 'DALAM_PENGANTARAN'", cmd =>
                {
                    cmd.Parameters.AddWithValue("@idKurir", Session.IdKurir);
                }).ToString();

                lblDititipkanCount.Text = GetCount(conn, @"
                    SELECT COUNT(DISTINCT dp.id_paket)
                    FROM detail_pengiriman dp
                    JOIN pengiriman p ON p.id_pengiriman = dp.id_pengiriman
                    JOIN paket pk ON pk.id_paket = dp.id_paket
                    WHERE p.id_kurir = @idKurir
                      AND p.status_pengiriman IN ('MENUNGGU','DALAM_PERJALANAN')
                      AND pk.status_pengiriman = 'DALAM_PENGANTARAN'
                      AND EXISTS (
                          SELECT 1 FROM history_pengiriman h
                          WHERE h.id_paket = pk.id_paket AND h.id_user = @idUser
                            AND h.keterangan LIKE '%Dititipkan%'
                            AND h.created_at = (SELECT MAX(h2.created_at) FROM history_pengiriman h2 WHERE h2.id_paket = pk.id_paket AND h2.id_user = @idUser)
                      )", cmd =>
                {
                    cmd.Parameters.AddWithValue("@idKurir", Session.IdKurir);
                    cmd.Parameters.AddWithValue("@idUser", Session.IdUser);
                }).ToString();

                lblSelesaiCount.Text = GetCount(conn, @"
                    SELECT COUNT(DISTINCT dp.id_paket)
                    FROM detail_pengiriman dp
                    JOIN pengiriman p ON p.id_pengiriman = dp.id_pengiriman
                    JOIN paket pk ON pk.id_paket = dp.id_paket
                    WHERE p.id_kurir = @idKurir
                      AND pk.status_pengiriman = 'DITERIMA'", cmd =>
                {
                    cmd.Parameters.AddWithValue("@idKurir", Session.IdKurir);
                }).ToString();

                LoadRecentActivities(conn);
            }
        }

        private int GetCount(MySqlConnection conn, string sql, Action<MySqlCommand> bind)
        {
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                bind(cmd);
                object? result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
        }

        private void LoadRecentActivities(MySqlConnection conn)
        {
            string sql = @"
                SELECT h.created_at, h.status_pengiriman, h.keterangan, pk.no_resi, l.nama_lokasi
                FROM history_pengiriman h
                JOIN paket pk ON pk.id_paket = h.id_paket
                LEFT JOIN lokasi l ON l.id_lokasi = h.id_lokasi
                WHERE h.id_user = @idUser
                ORDER BY h.created_at DESC
                LIMIT 2";
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idUser", Session.IdUser);
                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    int i = 0;
                    while (r.Read())
                    {
                        string waktu = r.GetDateTime("created_at").ToString("HH:mm");
                        string resi = r.GetString("no_resi");
                        string status = r.GetString("status_pengiriman");
                        string lokasi = r.IsDBNull(r.GetOrdinal("nama_lokasi")) ? "-" : r.GetString("nama_lokasi");

                        if (i == 0)
                        {
                            lblActivity1.Text = $"Paket {resi} - {FormatStatus(status)}";
                            lblActivity1Sub.Text = lokasi;
                            lblActivity1Time.Text = waktu;
                        }
                        else if (i == 1)
                        {
                            lblActivity2.Text = $"Paket {resi} - {FormatStatus(status)}";
                            lblActivity2Sub.Text = lokasi;
                            lblActivity2Time.Text = waktu;
                        }
                        i++;
                    }

                    if (i == 0)
                    {
                        lblActivity1.Text = "Belum ada aktivitas";
                        lblActivity1Sub.Text = "-";
                        lblActivity1Time.Text = "-";
                        lblActivity2.Text = "Belum ada aktivitas";
                        lblActivity2Sub.Text = "-";
                        lblActivity2Time.Text = "-";
                    }
                    else if (i == 1)
                    {
                        lblActivity2.Text = "Belum ada aktivitas";
                        lblActivity2Sub.Text = "-";
                        lblActivity2Time.Text = "-";
                    }
                }
            }
        }

        private static string FormatStatus(string status)
        {
            return status.Replace('_', ' ');
        }

        private void btnPaketTersedia_Click(object sender, EventArgs e)
        {
            new Paket_Tersedia().ShowDialog();
            RefreshDashboard();
        }

        private void btnPaketSaya_Click(object sender, EventArgs e)
        {
            new Paket_Saya().ShowDialog();
            RefreshDashboard();
        }

        private void btnSerahTerima_Click(object sender, EventArgs e)
        {
            new Serah_Terima_Paket().ShowDialog();
            RefreshDashboard();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            new History_Pengiriman().ShowDialog();
        }

        private void btnProfil_Click(object sender, EventArgs e)
        {
            new Profil_Saya().ShowDialog();
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            try
            {
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat ulang dashboard:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
