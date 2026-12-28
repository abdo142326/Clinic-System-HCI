using Microsoft.Data.SqlClient;

namespace Clinic_System_HCI
{
    public static class Db
    {
        public const string ConnectionString =
            @"Server=localhost\SQLEXPRESS;Database=ClinicDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}