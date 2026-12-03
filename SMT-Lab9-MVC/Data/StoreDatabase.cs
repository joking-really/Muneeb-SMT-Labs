using Microsoft.Data.Sqlite;
using AxovionHardwareMvc.Models;

namespace AxovionHardwareMvc.Data;

public sealed class StoreDatabase
{
    private readonly string _connectionString;
    private readonly string _setupScriptPath;

    public StoreDatabase(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var databasePath = configuration["Database:FileName"] ?? "App_Data/axovion_store.db";
        var fullDatabasePath = Path.Combine(environment.ContentRootPath, databasePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullDatabasePath)!);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullDatabasePath
        }.ToString();
        _setupScriptPath = Path.Combine(environment.ContentRootPath, "Data", "setup.sql");
    }

    public void Initialize()
    {
        using var connection = OpenConnection();
        var setupSql = File.ReadAllText(_setupScriptPath);
        using (var command = connection.CreateCommand())
        {
            command.CommandText = setupSql;
            command.ExecuteNonQuery();
        }

        using var columnsCommand = connection.CreateCommand();
        columnsCommand.CommandText = "PRAGMA table_info(Products);";
        var hasImagePath = false;
        using (var reader = columnsCommand.ExecuteReader())
        {
            while (reader.Read())
            {
                if (reader.GetString(1) == "ImagePath")
                {
                    hasImagePath = true;
                    break;
                }
            }
        }

        if (!hasImagePath)
        {
            using var migrationCommand = connection.CreateCommand();
            migrationCommand.CommandText = "ALTER TABLE Products ADD COLUMN ImagePath TEXT NOT NULL DEFAULT '';";
            migrationCommand.ExecuteNonQuery();
        }
    }

    public List<Product> GetProducts(string? search = null, string? category = null)
    {
        var products = new List<Product>();
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();

        var sql = "SELECT Id, Name, Category, Description, Price, Stock, ImagePath FROM Products WHERE 1 = 1";
        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (Name LIKE $q OR Category LIKE $q OR Description LIKE $q)";
            command.Parameters.AddWithValue("$q", $"%{search.Trim()}%");
        }
        if (!string.IsNullOrWhiteSpace(category))
        {
            sql += " AND Category = $cat";
            command.Parameters.AddWithValue("$cat", category.Trim());
        }
        sql += " ORDER BY Id ASC;";
        command.CommandText = sql;

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(MapProduct(reader));
        }
        return products;
    }

    public List<string> GetCategories()
    {
        var categories = new List<string>();
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT DISTINCT Category FROM Products ORDER BY Category ASC;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(reader.GetString(0));
        }
        return categories;
    }

    public Product? GetProduct(int id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Category, Description, Price, Stock, ImagePath
            FROM Products
            WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapProduct(reader) : null;
    }

    public int CreateProduct(Product product)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Products (Name, Category, Description, Price, Stock, ImagePath)
            VALUES ($name, $cat, $desc, $price, $stock, $img);
            SELECT last_insert_rowid();
            """;
        Bind(command, product);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool UpdateProduct(Product product)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Products
            SET Name = $name,
                Category = $cat,
                Description = $desc,
                Price = $price,
                Stock = $stock,
                ImagePath = $img
            WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", product.Id);
        Bind(command, product);
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteProduct(int id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Products WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn;
    }

    private static void Bind(SqliteCommand command, Product p)
    {
        command.Parameters.AddWithValue("$name", p.Name.Trim());
        command.Parameters.AddWithValue("$cat", p.Category.Trim());
        command.Parameters.AddWithValue("$desc", p.Description?.Trim() ?? string.Empty);
        command.Parameters.AddWithValue("$price", Convert.ToDouble(p.Price));
        command.Parameters.AddWithValue("$stock", p.Stock);
        command.Parameters.AddWithValue("$img", p.ImagePath ?? string.Empty);
    }

    private static Product MapProduct(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Name = r.GetString(1),
        Category = r.GetString(2),
        Description = r.GetString(3),
        Price = Convert.ToDecimal(r.GetDouble(4)),
        Stock = r.GetInt32(5),
        ImagePath = string.IsNullOrWhiteSpace(r.GetString(6)) ? null : r.GetString(6)
    };
}
