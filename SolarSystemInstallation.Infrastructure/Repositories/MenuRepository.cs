using SolarSystemInstallation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarSystemInstallation.Infrastructure.Repositories
{
    public class MenuRepository
    {
        private readonly DbHelper _db;
        public MenuRepository(DbHelper db) => _db = db;

        // Add new menu (with rollback)
        public void AddMenu(MenuModel menu)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sql = @"INSERT INTO Menus (MenuName, Role, Url, CreatedBy)
                                       VALUES (@MenuName, @Role, @Url, @CreatedBy)";
                        var cmd = new SqlCommand(sql, conn, tran);
                        cmd.Parameters.AddWithValue("@MenuName", menu.MenuName);
                        cmd.Parameters.AddWithValue("@Role", menu.Role);
                        cmd.Parameters.AddWithValue("@Url", menu.Url ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CreatedBy", menu.CreatedBy);
                        cmd.ExecuteNonQuery();

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // Get menu list by Role
        public List<MenuModel> GetMenuByRole(string role)
        {
            var menus = new List<MenuModel>();

            try
            {
                const string sql = "SELECT MenuId, MenuName, Role, Url FROM Menus WHERE Role = @Role";
                var parameters = new[] { new SqlParameter("@Role", role) };

                // Fetch data
                var dt = _db.ExecuteQuery(sql, parameters);

                // Validate result
                if (dt == null || dt.Rows.Count == 0)
                    return menus; // return empty list if no menus found

                menus = dt.AsEnumerable().Select(r => new MenuModel
                {
                    MenuId = r["MenuId"] != DBNull.Value ? Convert.ToInt32(r["MenuId"]) : 0,
                    MenuName = r["MenuName"]?.ToString() ?? string.Empty,
                    Role = r["Role"]?.ToString() ?? string.Empty,
                    Url = r["Url"]?.ToString() ?? string.Empty
                }).ToList();
            }
            catch (SqlException sqlEx)
            {
                // Log SQL-level errors (e.g., query or connection issues)
                throw new Exception($"Database error while fetching menu for role '{role}': {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex)
            {
                // General fallback for any other issue
                throw new Exception($"Unexpected error while fetching menu for role '{role}': {ex.Message}", ex);
            }

            return menus;
        }
    }
}
