using Domain.Models;
using Npgsql;
namespace Infrastructure.Services;

public class ScreeningService
{
    private readonly DbConnectionFactory _factory;

    public ScreeningService(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public void ShowAll()
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        string sql = @"SELECT s.id, m.title, s.screening_time, s.ticket_price, s.available_seats
                       FROM screenings s
                       JOIN movies m ON s.movie_id = m.id
                       ORDER BY s.screening_time";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine($"{reader["id"]}. {reader["title"]} | {reader["screening_time"]} | " +
                              $"Price: {reader["ticket_price"]} | Seats: {reader["available_seats"]}");
        }
    }
}
