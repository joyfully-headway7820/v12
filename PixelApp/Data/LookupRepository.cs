using Microsoft.Data.SqlClient;
using PixelApp.Models;

namespace PixelApp.Data;

public sealed class LookupRepository
{
    public IReadOnlyList<NamedItem> GetManufacturers() =>
        ReadNamedItems("SELECT id, name FROM Manufacturers ORDER BY name");

    public IReadOnlyList<NamedItem> GetExporters() =>
        ReadNamedItems("SELECT id, name FROM Exporters ORDER BY name");

    public IReadOnlyList<NamedItem> GetGivePoints() =>
        ReadNamedItems("SELECT id, address FROM Order_give_points ORDER BY address");

    public static IReadOnlyList<string> Categories { get; } =
    [
        "Клавиатуры",
        "Мыши",
        "Гарнитуры",
        "Веб-камеры",
        "Коврики",
        "USB-концентраторы"
    ];

    public static IReadOnlyList<string> OrderStatuses { get; } =
    [
        "Новый",
        "В обработке",
        "Готов к выдаче",
        "Выдан",
        "Отменен"
    ];


    private static IReadOnlyList<NamedItem> ReadNamedItems(string sql)
    {
        var items = new List<NamedItem>();
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new NamedItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return items;
    }
}
