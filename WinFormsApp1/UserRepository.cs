using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    internal static class UserRepository
    {
        public static bool TryLogin(string username, string password, out string error)
        {
            error = "";
            try
            {
                using (MySqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT u.id_user, u.nama, u.username, u.id_lokasi, k.id_kurir, l.nama_lokasi, l.kota
                                   FROM users u
                                   JOIN kurir k ON k.id_user = u.id_user
                                   JOIN lokasi l ON l.id_lokasi = u.id_lokasi
                                   WHERE u.username = @username AND u.password = @password
                                     AND u.role = 'KURIR' AND u.status = 'AKTIF'
                                   LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session.IdUser = reader.GetInt32("id_user");
                                Session.Nama = reader.GetString("nama");
                                Session.Username = reader.GetString("username");
                                Session.IdLokasi = reader.GetInt32("id_lokasi");
                                Session.IdKurir = reader.GetInt32("id_kurir");
                                Session.NamaLokasi = reader.GetString("nama_lokasi");
                                Session.KotaLokasi = reader.GetString("kota");
                                return true;
                            }
                        }
                    }
                }
                error = "Username/password salah atau akun bukan kurir aktif.";
                return false;
            }
            catch (Exception ex)
            {
                error = "Gagal terhubung ke database:\n" + ex.Message;
                return false;
            }
        }
    }
}
