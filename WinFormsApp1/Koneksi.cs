using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    internal static class Koneksi
    {
        private static readonly string ConnStr = "server=localhost;user id=root;password=;database=db_proyek_parcel;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnStr);
        }
    }
}
