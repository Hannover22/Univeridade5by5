using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string _connectionString = "Data Source=*********;" +
            "User ID=*****;" + 
            "Password=******;" +
            "TrustServerCertificate=True;" +
            "Database=GabrielPedro_Matricula";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
