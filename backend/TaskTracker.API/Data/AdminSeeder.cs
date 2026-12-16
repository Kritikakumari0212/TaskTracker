
using BCrypt.Net;
using Dapper;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.API.Data;

public class AdminSeeder
{
    private readonly SqlConnectionFactory _connectionFactory;

    // Admin credentials
    private const string AdminName = "Admin";
    private const string AdminEmail = "admin@gmail.com";
    private const string AdminPassword = "Admin@123";

    public AdminSeeder(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task CreateAdminAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        var adminExists = await connection.ExecuteScalarAsync<int>(
            @"SELECT COUNT(1)
              FROM dbo.Kritika_Users
              WHERE Email = @Email",
            new { Email = AdminEmail }
        );

        if (adminExists == 0)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword);

            await connection.ExecuteAsync(
                @"INSERT INTO dbo.Kritika_Users
                  (Name, Email, PasswordHash, CreatedAt)
                  VALUES
                  (@Name, @Email, @PasswordHash, SYSUTCDATETIME())",
                new
                {
                    Name = AdminName,
                    Email = AdminEmail,
                    PasswordHash = passwordHash
                }
            );
        }
    }
}
