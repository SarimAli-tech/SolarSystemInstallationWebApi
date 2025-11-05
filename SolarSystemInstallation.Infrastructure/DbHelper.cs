using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace SolarSystemInstallation.Infrastructure
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1️ This is the missing method
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // 2️ ExecuteNonQuery with transaction support
        public int ExecuteNonQuery(string sql, SqlParameter[] parameters, SqlConnection conn, SqlTransaction tran)
        {
            using (var cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        // 3️ ExecuteNonQuery without transaction
        public int ExecuteNonQuery(string sql, SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // 4️ ExecuteQuery returning DataTable
        public DataTable ExecuteQuery(string sql, SqlParameter[]? parameters = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
