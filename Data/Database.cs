using Microsoft.Data.Sqlite;

namespace TodoMVC.Data;

public static class Database
{
    private const string ConnectionString = "Data Source=productos.db";

    public static void Inicializar()
    {
        using var connection = AbrirConexion();
        var sql = @"
            CREATE TABLE IF NOT EXISTS Productos (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre    TEXT    NOT NULL,
                Categoria TEXT    NOT NULL DEFAULT 'Otros',
                Cantidad  INTEGER NOT NULL DEFAULT 1,
                Comprado  INTEGER NOT NULL DEFAULT 0
            )";
        using var cmd = new SqliteCommand(sql, connection);
        cmd.ExecuteNonQuery();

        var infoSql = "PRAGMA table_info(Productos);";
        using var infoCmd = new SqliteCommand(infoSql, connection);
        using var reader = infoCmd.ExecuteReader();
        var hasCategoria = false;

        while (reader.Read())
        {
            if (reader.GetString(1) == "Categoria")
            {
                hasCategoria = true;
                break;
            }
        }

        if (!hasCategoria)
        {
            using var addCmd = new SqliteCommand("ALTER TABLE Productos ADD COLUMN Categoria TEXT NOT NULL DEFAULT 'Otros';", connection);
            addCmd.ExecuteNonQuery();
        }
    }

    public static SqliteConnection AbrirConexion()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }
}
