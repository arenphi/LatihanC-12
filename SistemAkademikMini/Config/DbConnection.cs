using MySqlConnector;

namespace SistemAkademikMini.Config
{
    public static class DbConnection
    {
        // Konfigurasi default MySQL XAMPP (Port 3306, user root, tanpa password)
        private static readonly string ConnectionString =
            "Server=localhost;Port=3306;Database=db_akademik_mini;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
