using System.Data.SqlClient;

namespace ComputerClubApp
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            "Server=localhost;Database=ComputerClubDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}