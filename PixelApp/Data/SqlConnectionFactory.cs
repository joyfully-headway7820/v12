using Microsoft.Data.SqlClient;
using PixelApp.Config;

namespace PixelApp.Data;

public static class SqlConnectionFactory
{
    public static SqlConnection Create() => new(DbConfig.ConnectionString);
}
