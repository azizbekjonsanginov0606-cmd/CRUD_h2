namespace Infrastructure.Services;

using Npgsql;

public class TicketService
{
    private readonly DbConnectionFactory _factory;

    public TicketService(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public void BuyTicket(int screeningId, string customerName, string seat)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        using var transaction = conn.BeginTransaction();

        try
        {
            var checkCmd = new NpgsqlCommand(
                "SELECT available_seats, ticket_price FROM screenings WHERE id=@id",
                conn, transaction);

            checkCmd.Parameters.AddWithValue("id", screeningId);

            using var reader = checkCmd.ExecuteReader();

            if (!reader.Read())
                throw new Exception("Screening not found");

            int seats = reader.GetInt32(0);
            decimal price = reader.GetDecimal(1);

            if (seats <= 0)
                throw new Exception("No seats available");

            reader.Close();

            var insertCmd = new NpgsqlCommand(
                "INSERT INTO tickets(screening_id, customer_name, seat_number, price) VALUES(@sid,@n,@s,@p)",
                conn, transaction);

            insertCmd.Parameters.AddWithValue("sid", screeningId);
            insertCmd.Parameters.AddWithValue("n", customerName);
            insertCmd.Parameters.AddWithValue("s", seat);
            insertCmd.Parameters.AddWithValue("p", price);

            insertCmd.ExecuteNonQuery();

            var updateCmd = new NpgsqlCommand(
                "UPDATE screenings SET available_seats = available_seats - 1 WHERE id=@id",
                conn, transaction);

            updateCmd.Parameters.AddWithValue("id", screeningId);
            updateCmd.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
