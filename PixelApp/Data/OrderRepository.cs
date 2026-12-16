using Microsoft.Data.SqlClient;
using PixelApp.Models;

namespace PixelApp.Data;

public sealed class OrderRepository
{
    public IReadOnlyList<OrderItem> GetAll()
    {
        const string sql = """
            SELECT
                o.id,
                o.articule,
                o.status,
                o.order_give_point_id,
                p.address,
                o.created_at,
                o.give_date
            FROM Orders o
            INNER JOIN Order_give_points p ON p.id = o.order_give_point_id
            ORDER BY o.created_at DESC, o.articule
            """;

        var orders = new List<OrderItem>();
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
            orders.Add(Map(reader));

        return orders;
    }

    public OrderItem? GetById(int id)
    {
        const string sql = """
            SELECT
                o.id,
                o.articule,
                o.status,
                o.order_give_point_id,
                p.address,
                o.created_at,
                o.give_date
            FROM Orders o
            INNER JOIN Order_give_points p ON p.id = o.order_give_point_id
            WHERE o.id = @id
            """;

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public bool ArticuleExists(string articule, int? excludeId = null)
    {
        var sql = excludeId is null
            ? "SELECT COUNT(1) FROM Orders WHERE articule = @articule"
            : "SELECT COUNT(1) FROM Orders WHERE articule = @articule AND id <> @id";

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@articule", articule);
        if (excludeId is not null)
            command.Parameters.AddWithValue("@id", excludeId.Value);
        connection.Open();
        return (int)command.ExecuteScalar()! > 0;
    }

    public int Insert(OrderSaveData data)
    {
        const string sql = """
            INSERT INTO Orders (articule, status, order_give_point_id, created_at, give_date)
            OUTPUT INSERTED.id
            VALUES (@articule, @status, @give_point_id, @created_at, @give_date)
            """;

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        Bind(command, data);
        connection.Open();
        return (int)command.ExecuteScalar()!;
    }

    public void Update(int id, OrderSaveData data)
    {
        const string sql = """
            UPDATE Orders
            SET
                status = @status,
                order_give_point_id = @give_point_id,
                created_at = @created_at,
                give_date = @give_date
            WHERE id = @id
            """;

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        Bind(command, data);
        command.Parameters.AddWithValue("@id", id);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(string articule)
    {
        using var connection = SqlConnectionFactory.Create();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            using (var deleteItems = new SqlCommand(
                       "DELETE FROM Order_items WHERE order_articule = @articule",
                       connection,
                       transaction))
            {
                deleteItems.Parameters.AddWithValue("@articule", articule);
                deleteItems.ExecuteNonQuery();
            }

            using (var deleteOrder = new SqlCommand(
                       "DELETE FROM Orders WHERE articule = @articule",
                       connection,
                       transaction))
            {
                deleteOrder.Parameters.AddWithValue("@articule", articule);
                deleteOrder.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void Bind(SqlCommand command, OrderSaveData data)
    {
        command.Parameters.AddWithValue("@articule", data.Articule);
        command.Parameters.AddWithValue("@status", data.Status);
        command.Parameters.AddWithValue("@give_point_id", data.GivePointId);
        command.Parameters.AddWithValue("@created_at", data.CreatedAt.Date);
        command.Parameters.AddWithValue("@give_date", data.GiveDate.Date);
    }

    private static OrderItem Map(SqlDataReader reader) =>
        new()
        {
            Id = reader.GetInt32(0),
            Articule = reader.GetString(1),
            Status = reader.GetString(2),
            GivePointId = reader.GetInt32(3),
            GivePointAddress = reader.GetString(4),
            CreatedAt = reader.GetDateTime(5),
            GiveDate = reader.GetDateTime(6)
        };
}
