using Microsoft.Data.SqlClient;

namespace SaebSMG.Tools
{
    internal static class ConnectionDB
    {
        private static string connectionString =
            "Server=localhost\\SQLEXPRESS;" +
            "Database=Bodega_BD_Principal;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;" +
            "Connect Timeout=5;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}