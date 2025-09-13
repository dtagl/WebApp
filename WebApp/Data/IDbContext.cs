using System.Data;
using System.Data.Common;
using Npgsql;
namespace WebApp.Data;

public interface IDbContext
{
    IDbConnection newConnection();
}

public class DbContext : IDbContext
{
    private readonly string _connection;
    public DbContext(string connectionString)
    {
        _connection = connectionString;
    }

    public IDbConnection newConnection()
    {
        return new NpgsqlConnection(_connection);
    }
}