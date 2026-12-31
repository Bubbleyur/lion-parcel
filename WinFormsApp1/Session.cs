namespace WinFormsApp1
{
    internal static class Session
    {
        public static int IdUser { get; set; }
        public static int IdKurir { get; set; }
        public static int IdLokasi { get; set; }
        public static string Nama { get; set; } = string.Empty;
        public static string Username { get; set; } = string.Empty;
        public static string NamaLokasi { get; set; } = string.Empty;
        public static string KotaLokasi { get; set; } = string.Empty;

        public static bool IsLoggedIn => IdUser > 0 && IdKurir > 0;
        public static bool IsLoggingOut { get; set; }

        public static void Clear()
        {
            IdUser = 0;
            IdKurir = 0;
            IdLokasi = 0;
            Nama = string.Empty;
            Username = string.Empty;
            NamaLokasi = string.Empty;
            KotaLokasi = string.Empty;
        }
    }
}
