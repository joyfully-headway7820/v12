using Microsoft.Data.SqlClient;
using PixelApp.Models;

namespace PixelApp.Data;

public sealed class UserRepository
{
    public AppUser? FindByLoginPassword(string login, string password)
    {
        const string sql = """
            SELECT full_name, role, login
            FROM Users
            WHERE login = @login AND password = @password
            """;

        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@login", login);
        command.Parameters.AddWithValue("@password", password);
        connection.Open();

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        return new AppUser
        {
            FullName = reader.GetString(0),
            Role = reader.GetString(1),
            Login = reader.GetString(2)
        };
    }
}
