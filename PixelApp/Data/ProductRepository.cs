using Microsoft.Data.SqlClient;
using PixelApp.Models;

namespace PixelApp.Data;

public sealed class ProductRepository
{
    public IReadOnlyList<ProductItem> GetAll()
    {
        const string sql = """
            SELECT
                p.id,
                p.articule,
                p.name,
                p.category,
                p.description,
                p.manufacturer_id,
                m.name AS manufacturer,
                p.exporter_id,
                e.name AS exporter,
                p.price,
                p.measurement,
                p.quantity,
                p.discount,
                p.image_url
            FROM Products p
            INNER JOIN Manufacturers m ON m.id = p.manufacturer_id
            INNER JOIN Exporters e ON e.id = p.exporter_id
            ORDER BY p.name
            """;

        var products = new List<ProductItem>();
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
            products.Add(Map(reader));

        return products;
    }

    public ProductItem? GetById(int id)
    {
        const string sql = """
            SELECT
                p.id,
                p.articule,
                p.name,
                p.category,
                p.description,
                p.manufacturer_id,
                m.name AS manufacturer,
                p.exporter_id,
                e.name AS exporter,
                p.price,
                p.measurement,
                p.quantity,
                p.discount,
                p.image_url
            FROM Products p
            INNER JOIN Manufacturers m ON m.id = p.manufacturer_id
            INNER JOIN Exporters e ON e.id = p.exporter_id
            WHERE p.id = @id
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
            ? "SELECT COUNT(1) FROM Products WHERE articule = @articule"
            : "SELECT COUNT(1) FROM Products WHERE articule = @articule AND id <> @id";

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@articule", articule);
        if (excludeId is not null)
            command.Parameters.AddWithValue("@id", excludeId.Value);
        connection.Open();
        return (int)command.ExecuteScalar()! > 0;
    }

    public bool IsUsedInOrders(string articule)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM Order_items
            WHERE product_articule = @articule
            """;

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@articule", articule);
        connection.Open();
        return (int)command.ExecuteScalar()! > 0;
    }

    public int CountImageUsage(string imageUrl, int? excludeId = null)
    {
        var sql = excludeId is null
            ? "SELECT COUNT(1) FROM Products WHERE image_url = @image"
            : "SELECT COUNT(1) FROM Products WHERE image_url = @image AND id <> @id";

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@image", imageUrl);
        if (excludeId is not null)
            command.Parameters.AddWithValue("@id", excludeId.Value);
        connection.Open();
        return (int)command.ExecuteScalar()!;
    }

    public int Insert(ProductSaveData data)
    {
        const string sql = """
            INSERT INTO Products
                (articule, name, category, description, manufacturer_id, exporter_id,
                 price, measurement, quantity, discount, image_url)
            OUTPUT INSERTED.id
            VALUES
                (@articule, @name, @category, @description, @manufacturer_id, @exporter_id,
                 @price, @measurement, @quantity, @discount, @image_url)
            """;

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        BindSave(command, data);
        connection.Open();
        return (int)command.ExecuteScalar()!;
    }

    public void Update(int id, ProductSaveData data)
    {
        const string sql = """
            UPDATE Products
            SET
                name = @name,
                category = @category,
                description = @description,
                manufacturer_id = @manufacturer_id,
                exporter_id = @exporter_id,
                price = @price,
                measurement = @measurement,
                quantity = @quantity,
                discount = @discount,
                image_url = @image_url
            WHERE id = @id
            """;

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        BindSave(command, data);
        command.Parameters.AddWithValue("@id", id);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM Products WHERE id = @id";
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void BindSave(SqlCommand command, ProductSaveData data)
    {
        command.Parameters.AddWithValue("@articule", data.Articule);
        command.Parameters.AddWithValue("@name", data.Name);
        command.Parameters.AddWithValue("@category", data.Category);
        command.Parameters.AddWithValue("@description", data.Description);
        command.Parameters.AddWithValue("@manufacturer_id", data.ManufacturerId);
        command.Parameters.AddWithValue("@exporter_id", data.ExporterId);
        command.Parameters.AddWithValue("@price", data.Price);
        command.Parameters.AddWithValue("@measurement", data.Measurement);
        command.Parameters.AddWithValue("@quantity", data.Quantity);
        command.Parameters.AddWithValue("@discount", data.Discount);
        command.Parameters.AddWithValue("@image_url", (object?)data.ImageUrl ?? DBNull.Value);
    }

    private static ProductItem Map(SqlDataReader reader) =>
        new()
        {
            Id = reader.GetInt32(0),
            Articule = reader.GetString(1),
            Name = reader.GetString(2),
            Category = reader.GetString(3),
            Description = reader.GetString(4),
            ManufacturerId = reader.GetInt32(5),
            Manufacturer = reader.GetString(6),
            ExporterId = reader.GetInt32(7),
            Exporter = reader.GetString(8),
            Price = reader.GetDecimal(9),
            Measurement = reader.GetString(10),
            Quantity = reader.GetInt32(11),
            Discount = reader.GetDecimal(12),
            ImageUrl = reader.IsDBNull(13) ? null : reader.GetString(13)
        };
}
