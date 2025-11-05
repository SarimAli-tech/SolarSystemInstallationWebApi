using System.Data;
using System.Data.SqlClient;
using SolarSystemInstallation.Domain.Models;

namespace SolarSystemInstallation.Infrastructure.Repositories;

public class UserRepository
{
    private readonly DbHelper _db;
    public UserRepository(DbHelper db) => _db = db;

    public bool RegisterUser(RegisterUser user)
    {
        using (var conn = _db.GetConnection())
        {
            conn.Open();
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    // 🔒 Hash password before saving
                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);

                    // ✅ SQL Insert query (matching your Users table)
                    const string sql = @"
                    INSERT INTO Users (UserName, Email, Password, Role, CreatedAt, CreatedBy)
                    VALUES (@UserName, @Email, @Password, @Role, GETDATE(), @CreatedBy);";

                    var parameters = new[]
                    {
                        new SqlParameter("@UserName", user.Username),
                        new SqlParameter("@Email", user.Email),
                        new SqlParameter("@Password", hashedPassword),
                        new SqlParameter("@Role", string.IsNullOrEmpty(user.Role) ? "Customer" : user.Role),
                        new SqlParameter("@CreatedBy", string.IsNullOrEmpty(user.CreatedBy) ? "Admin" : user.CreatedBy)
                    };

                    int rows = _db.ExecuteNonQuery(sql, parameters, conn, tran);

                    if (rows <= 0)
                        throw new Exception("No rows inserted — user not created.");

                    // ✅ Commit transaction
                    tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    // ❌ Rollback transaction on failure
                    tran.Rollback();

                    // Log for now (replace with ILogger later)
                    Console.WriteLine($"[RegisterUser] Error: {ex.Message}");
                    return false;
                }
            }
        }
    }

    public UserModel? ValidateUser(string username, string password)
    {
        const string sql = "SELECT UserId, UserName, Email, Password, Role FROM Users WHERE UserName = @Username";
        var parameters = new[] { new SqlParameter("@Username", username) };
        var dt = _db.ExecuteQuery(sql, parameters);

        if (dt.Rows.Count == 0)
            return null;

        var row = dt.Rows[0];
        string hashedPassword = row["Password"].ToString()!;

        // 🔒 Compare password with hash
        bool isValid = BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        if (!isValid)
            return null;

        return new UserModel
        {
            UserId = Convert.ToInt32(row["UserId"]),
            Username = row["UserName"].ToString()!,
            Email = row["Email"].ToString()!,
            Role = row["Role"].ToString()!
        };
    }

    public List<Domain.Models.CustomerModel> GetCustomers()
    {
        var dt = _db.ExecuteQuery("SELECT CustomerId, Name, Email FROM Customers");
        return dt.AsEnumerable().Select(r => new Domain.Models.CustomerModel
        {
            CustomerId = Convert.ToInt32(r["CustomerId"]),
            Name = r["Name"].ToString()!,
            Email = r["Email"].ToString()!
        }).ToList();
    }

    public void UpdateCustomer(Domain.Models.CustomerModel model)
    {
        const string sql = "UPDATE Customers SET Name=@Name, Email=@Email WHERE CustomerId=@Id";
        var parameters = new[]
        {
            new SqlParameter("@Name", model.Name),
            new SqlParameter("@Email", model.Email),
            new SqlParameter("@Id", model.CustomerId)
        };
        _db.ExecuteNonQuery(sql, parameters);
    }
}
