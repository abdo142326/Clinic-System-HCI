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

        // Makes special characters safe to use inside a grid search filter.
        public static string EscapeSearch(string text)
        {
            var result = new System.Text.StringBuilder();
            foreach (char c in text)
            {
                if (c == '\'') result.Append("''");
                else if (c is '[' or ']' or '%' or '*') result.Append('[').Append(c).Append(']');
                else result.Append(c);
            }
            return result.ToString();
        }
    }
}
