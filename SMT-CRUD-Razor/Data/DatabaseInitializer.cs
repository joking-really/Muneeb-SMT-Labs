using Microsoft.Data.Sqlite;

namespace WorkstationInventory.Data;

public static class DatabaseInitializer
{
    public static void Initialize(string connectionString)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        const string createTableSql = """
            CREATE TABLE IF NOT EXISTS Computers (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Brand     TEXT NOT NULL,
                Model     TEXT NOT NULL,
                Processor TEXT NULL,
                Ram       TEXT NULL,
                Storage   TEXT NULL,
                Price     REAL NULL,
                Status    TEXT NULL
            );
            """;

        using (var cmd = new SqliteCommand(createTableSql, connection))
        {
            cmd.ExecuteNonQuery();
        }

        using var countCmd = new SqliteCommand("SELECT COUNT(*) FROM Computers;", connection);
        var count = Convert.ToInt64(countCmd.ExecuteScalar() ?? 0L);
        if (count > 0)
        {
            return;
        }

        const string seedSql = """
            INSERT INTO Computers (Brand, Model, Processor, Ram, Storage, Price, Status) VALUES
            ('Lenovo', 'ThinkPad P16 Gen 2', 'Intel Core i9-13980HX', '64 GB DDR5 ECC', '2 TB NVMe SSD', 2799.00, 'In Use'),
            ('Apple', 'MacBook Pro 16 M4 Pro', 'Apple M4 Pro (14-core)', '48 GB Unified', '1 TB SSD', 2899.00, 'In Stock'),
            ('Dell', 'Precision 5680', 'Intel Core i7-13800H', '32 GB LPDDR5', '1 TB NVMe SSD', 2149.50, 'In Stock'),
            ('HP', 'ZBook Fury 16 G10', 'Intel Core i7-13700HX', '32 GB DDR5', '1 TB NVMe SSD', 1949.00, 'Maintenance'),
            ('Framework', 'Laptop 16 Modular', 'AMD Ryzen 9 7940HS', '32 GB DDR5', '1 TB NVMe SSD', 1849.00, 'In Stock'),
            ('Custom Build', 'Ryzen 9 Lab Tower', 'AMD Ryzen 9 7950X', '64 GB DDR5', '2 TB Gen4 NVMe', 2399.99, 'In Use');
            """;

        using var seedCmd = new SqliteCommand(seedSql, connection);
        seedCmd.ExecuteNonQuery();
    }
}
