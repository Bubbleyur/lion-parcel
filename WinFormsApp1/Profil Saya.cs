using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    public partial class Profil_Saya : Form
    {
        public Profil_Saya()
        {
            InitializeComponent();
            this.Load += Profil_Saya_Load;
        }

        private void Profil_Saya_Load(object? sender, EventArgs e)
        {
            LoadProfil();
        }

        private void LoadProfil()
        {
            try
            {
                using (MySqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT u.nama, u.username, u.role, u.status,
                               l.nama_lokasi, l.kota, l.alamat, l.no_telp,
                               k.performa_kurir, k.terakhir_bekerja,
                               (SELECT COUNT(DISTINCT dp.id_paket)
                                FROM detail_pengiriman dp
                                JOIN pengiriman pg ON pg.id_pengiriman = dp.id_pengiriman
                                JOIN paket pk ON pk.id_paket = dp.id_paket
                                WHERE pg.id_kurir = k.id_kurir AND pk.status_pengiriman = 'DITERIMA') AS total_selesai
                        FROM users u
                        JOIN kurir k ON k.id_user = u.id_user
                        JOIN lokasi l ON l.id_lokasi = u.id_lokasi
                        WHERE u.id_user = @idUser AND k.id_kurir = @idKurir
                        LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idUser", Session.IdUser);
                        cmd.Parameters.AddWithValue("@idKurir", Session.IdKurir);
                        using (MySqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                lblNama.Text = r["nama"].ToString();
                                lblUsername.Text = r["username"].ToString();
                                lblRole.Text = r["role"].ToString();
                                lblCabang.Text = $"{r["nama_lokasi"]} - {r["kota"]}";
                                lblNoTelpLokasi.Text = r["no_telp"] == DBNull.Value ? "-" : r["no_telp"].ToString();
                                lblPerforma.Text = r["performa_kurir"].ToString();
                                lblTerakhirBekerja.Text = r["terakhir_bekerja"] == DBNull.Value ? "-" : Convert.ToDateTime(r["terakhir_bekerja"]).ToString("dd-MM-yyyy HH:mm");
                                lblTotal.Text = r["total_selesai"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat profil:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProfil();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Yakin ingin logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            Session.IsLoggingOut = true;
            Session.Clear();

            // Tutup semua form lalu kembali ke login yang masih tersimpan
            Login? login = Application.OpenForms.OfType<Login>().FirstOrDefault();
            if (login == null)
            {
                login = new Login();
                login.Show();
            }
            else
            {
                login.Show();
            }

            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (f is not Login)
                    f.Close();
            }
        }
    }
}
