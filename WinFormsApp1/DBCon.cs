using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    internal class DBCon
    {
        static MySqlConnection conn;
        public static MySqlConnection getconn()
        {
            conn = new MySqlConnection("server=localhost;user id=root;password=;database=lion_parcel");
            return conn;
        }
    }
}
