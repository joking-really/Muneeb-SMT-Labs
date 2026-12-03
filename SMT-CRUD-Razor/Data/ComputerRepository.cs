using Microsoft.Data.Sqlite;
using WorkstationInventory.Models;

namespace WorkstationInventory.Data;

public sealed class ComputerRepository
{
    private readonly string _connectionString;

    public ComputerRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=computers.db";
    }

    public List<Computer> GetAll(string? searchTerm = null, string? statusFilter = null)
    {
        var items = new List<Computer>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var sql = """
            SELECT Id, Brand, Model, Processor, Ram, Storage, Price, Status
            FROM Computers
            WHERE 1 = 1
            """;

        using var cmd = conn.CreateCommand();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            sql += " AND (Brand LIKE $q OR Model LIKE $q OR Processor LIKE $q OR Status LIKE $q)";
            cmd.Parameters.AddWithValue("$q", $"%{searchTerm.Trim()}%");
        }
        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            sql += " AND Status = $status";
            cmd.Parameters.AddWithValue("$status", statusFilter.Trim());
        }

        sql += " ORDER BY Id DESC;";
        cmd.CommandText = sql;

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(MapReader(reader));
        }
        return items;
    }

    public Computer? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, Brand, Model, Processor, Ram, Storage, Price, Status
            FROM Computers
            WHERE Id = $id;
            """;
        cmd.Parameters.AddWithValue("$id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReader(reader) : null;
    }

    public int Create(Computer computer)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Computers (Brand, Model, Processor, Ram, Storage, Price, Status)
            VALUES ($brand, $model, $cpu, $ram, $storage, $price, $status);
            SELECT last_insert_rowid();
            """;
        BindParameters(cmd, computer);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public bool Update(Computer computer)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE Computers
            SET Brand = $brand,
                Model = $model,
                Processor = $cpu,
                Ram = $ram,
                Storage = $storage,
                Price = $price,
                Status = $status
            WHERE Id = $id;
            """;
        cmd.Parameters.AddWithValue("$id", computer.Id);
        BindParameters(cmd, computer);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Computers WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public (int Total, int InStock, int InUse, int Maintenance, decimal TotalValue) GetSummary()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT
                COUNT(*),
                COALESCE(SUM(CASE WHEN Status = 'In Stock' THEN 1 ELSE 0 END), 0),
                COALESCE(SUM(CASE WHEN Status = 'In Use' THEN 1 ELSE 0 END), 0),
                COALESCE(SUM(CASE WHEN Status = 'Maintenance' THEN 1 ELSE 0 END), 0),
                COALESCE(SUM(COALESCE(Price, 0)), 0)
            FROM Computers;
            """;

        using var r = cmd.ExecuteReader();
        if (!r.Read())
        {
            return (0, 0, 0, 0, 0m);
        }
        return (
            r.GetInt32(0),
            r.GetInt32(1),
            r.GetInt32(2),
            r.GetInt32(3),
            Convert.ToDecimal(r.GetDouble(4))
        );
    }

    private static void BindParameters(SqliteCommand cmd, Computer c)
    {
        cmd.Parameters.AddWithValue("$brand", c.Brand.Trim());
        cmd.Parameters.AddWithValue("$model", c.Model.Trim());
        cmd.Parameters.AddWithValue("$cpu", string.IsNullOrWhiteSpace(c.Processor) ? DBNull.Value : c.Processor.Trim());
        cmd.Parameters.AddWithValue("$ram", string.IsNullOrWhiteSpace(c.Ram) ? DBNull.Value : c.Ram.Trim());
        cmd.Parameters.AddWithValue("$storage", string.IsNullOrWhiteSpace(c.Storage) ? DBNull.Value : c.Storage.Trim());
        cmd.Parameters.AddWithValue("$price", c.Price.HasValue ? Convert.ToDouble(c.Price.Value) : DBNull.Value);
        cmd.Parameters.AddWithValue("$status", string.IsNullOrWhiteSpace(c.Status) ? "In Stock" : c.Status.Trim());
    }

    private static Computer MapReader(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Brand = reader.GetString(1),
        Model = reader.GetString(2),
        Processor = reader.IsDBNull(3) ? null : reader.GetString(3),
        Ram = reader.IsDBNull(4) ? null : reader.GetString(4),
        Storage = reader.IsDBNull(5) ? null : reader.GetString(5),
        Price = reader.IsDBNull(6) ? null : Convert.ToDecimal(reader.GetDouble(6)),
        Status = reader.IsDBNull(7) ? null : reader.GetString(7)
    };
}
