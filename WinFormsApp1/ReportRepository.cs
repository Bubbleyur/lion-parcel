using System.Data;
using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    internal static class ReportRepository
    {
        public static DataTable GetHistoryPengiriman(DateTime dari, DateTime sampai)
        {
            using (MySqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        DATE_FORMAT(h.created_at, '%d-%m-%Y %H:%i') AS Tanggal,
                        p.no_resi AS NoResi,
                        p.nama_barang AS NamaBarang,
                        CONCAT(p.nama_penerima, ' (', p.telp_penerima, ')') AS Penerima,
                        h.status_pengiriman AS Status,
                        h.keterangan AS Keterangan
                    FROM history_pengiriman h
                    JOIN paket p ON p.id_paket = h.id_paket
                    WHERE h.id_user = @idUser
                      AND DATE(h.created_at) BETWEEN @dari AND @sampai
                    ORDER BY h.created_at DESC";

                using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@idUser", Session.IdUser);
                    da.SelectCommand.Parameters.AddWithValue("@dari", dari.Date);
                    da.SelectCommand.Parameters.AddWithValue("@sampai", sampai.Date);
                    DataTable dt = new DataTable("HistoryPengiriman");
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
