using Npgsql;

namespace Infrastructure.Services;

public class DbConnectionFactory
{
    private readonly string _connectionString =
        "Host=localhost;Port=5433;Username=hacker;Password=200606;Database=cinema_db";

    public NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}
