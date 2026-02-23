using Infrastructure.Services;
using Domain.Models;
using Npgsql;

namespace Infrastructure.Services;
public class MovieService
{
    private readonly DbConnectionFactory _factory;

    public MovieService(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public List<Movie> GetAll()
    {
        var movies = new List<Movie>();

        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new NpgsqlCommand("SELECT * FROM movies ORDER BY year DESC", conn);
        var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            movies.Add(new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration = reader.GetInt32(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            });
        }

        return movies;
    }

    public void Add(Movie movie)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        string sql = @"INSERT INTO movies(title, director, year, duration, genre, description)
                       VALUES(@t,@d,@y,@dur,@g,@desc)";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("t", movie.Title);
        cmd.Parameters.AddWithValue("d", movie.Director);
        cmd.Parameters.AddWithValue("y", movie.Year);
        cmd.Parameters.AddWithValue("dur", movie.Duration);
        cmd.Parameters.AddWithValue("g", movie.Genre);
        cmd.Parameters.AddWithValue("desc", movie.Description);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new NpgsqlCommand("DELETE FROM movies WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);

        cmd.ExecuteNonQuery();
    }
}