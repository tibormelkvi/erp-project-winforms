using System;
using System.Data;
using System.Data.SqlClient;

namespace VectorCukraszda.Database
{
    /// <summary>
    /// Központi adatbázis-kezelő osztály (Helper pattern).
    /// Statikus felépítése lehetővé teszi a példányosítás nélküli, gyors elérést az egész projektben.
    /// </summary>
    public static class DbHelper
    {
        /// <summary>
        /// A bejelentkezéskor validált és összeállított kapcsolati karakterlánc.
        /// </summary>
        public static string ConnectionString { get; set; }

        // Ez a metódus fogja lekérni a partnereket és termékeket
        public static DataTable GetDataTable(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // SQL Injection elleni védekezés lehetősége paraméterezett lekérdezésekkel
                    if (parameters != null) cmd.Parameters.AddRange(parameters);

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public static void ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}