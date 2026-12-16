using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace TaskTracker.Infrastructure.Data;

public class SqlConnectionFactory
{
    private readonly IConfiguration _configuration;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public SqlConnection CreateConnection()
    {
        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        return new SqlConnection(connectionString);
    }
}