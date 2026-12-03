using System.Data.Common;
using AxovionPMS.Data;
using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly IDbConnectionFactory _factory;

    public ProductRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<List<Product>> GetAllAsync(string? search = null, int? categoryId = null)
    {
        var list = new List<Product>();
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();

        var sql = """
            SELECT p.ProductId, p.Name, p.CategoryId, c.CategoryName, p.Price, p.StockQuantity, p.Description, p.ImageUrl, p.CreatedAt, p.UpdatedAt
            FROM Products p
            INNER JOIN Categories c ON c.CategoryId = p.CategoryId
            WHERE 1 = 1
            """;

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (p.Name LIKE @q OR p.Description LIKE @q OR c.CategoryName LIKE @q)";
            _factory.AddParam(cmd, "@q", $"%{search.Trim()}%");
        }
        if (categoryId.HasValue && categoryId.Value > 0)
        {
            sql += " AND p.CategoryId = @catId";
            _factory.AddParam(cmd, "@catId", categoryId.Value);
        }
        sql += " ORDER BY p.ProductId DESC;";
        cmd.CommandText = sql;

        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(MapProduct(r));
        return list;
    }

    public async Task<List<Product>> GetRecentAsync(int count)
    {
        var list = new List<Product>();
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = _factory.IsSqlServer
            ? $"SELECT TOP ({count}) p.ProductId, p.Name, p.CategoryId, c.CategoryName, p.Price, p.StockQuantity, p.Description, p.ImageUrl, p.CreatedAt, p.UpdatedAt FROM Products p INNER JOIN Categories c ON c.CategoryId = p.CategoryId ORDER BY p.ProductId DESC;"
            : $"SELECT p.ProductId, p.Name, p.CategoryId, c.CategoryName, p.Price, p.StockQuantity, p.Description, p.ImageUrl, p.CreatedAt, p.UpdatedAt FROM Products p INNER JOIN Categories c ON c.CategoryId = p.CategoryId ORDER BY p.ProductId DESC LIMIT {count};";

        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(MapProduct(r));
        return list;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT p.ProductId, p.Name, p.CategoryId, c.CategoryName, p.Price, p.StockQuantity, p.Description, p.ImageUrl, p.CreatedAt, p.UpdatedAt
            FROM Products p
            INNER JOIN Categories c ON c.CategoryId = p.CategoryId
            WHERE p.ProductId = @id;
            """;
        _factory.AddParam(cmd, "@id", id);
        using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? MapProduct(r) : null;
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM Products),
                (SELECT COUNT(*) FROM Categories),
                (SELECT COUNT(*) FROM Products WHERE StockQuantity > 5),
                (SELECT COUNT(*) FROM Products WHERE StockQuantity <= 5),
                (SELECT COUNT(*) FROM Orders);
            """;
        using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return new DashboardStats();
        return new DashboardStats
        {
            TotalProducts = Convert.ToInt32(r.GetValue(0)),
            TotalCategories = Convert.ToInt32(r.GetValue(1)),
            InStockCount = Convert.ToInt32(r.GetValue(2)),
            LowStockCount = Convert.ToInt32(r.GetValue(3)),
            TotalOrders = Convert.ToInt32(r.GetValue(4))
        };
    }

    public async Task<int> CreateAsync(Product p)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"""
            INSERT INTO Products (Name, CategoryId, Price, StockQuantity, Description, ImageUrl, CreatedAt)
            VALUES (@name, @catId, @price, @stock, @desc, @img, @created);
            {_factory.LastInsertIdSql()}
            """;
        _factory.AddParam(cmd, "@name", p.Name.Trim());
        _factory.AddParam(cmd, "@catId", p.CategoryId);
        _factory.AddParam(cmd, "@price", Convert.ToDouble(p.Price));
        _factory.AddParam(cmd, "@stock", p.StockQuantity);
        _factory.AddParam(cmd, "@desc", p.Description?.Trim());
        _factory.AddParam(cmd, "@img", string.IsNullOrWhiteSpace(p.ImageUrl) ? "/images/products/default-product.svg" : p.ImageUrl);
        _factory.AddParam(cmd, "@created", DateTime.UtcNow.ToString("O"));
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateAsync(Product p)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE Products
            SET Name = @name, CategoryId = @catId, Price = @price, StockQuantity = @stock, Description = @desc, ImageUrl = @img, UpdatedAt = @updated
            WHERE ProductId = @id;
            """;
        _factory.AddParam(cmd, "@id", p.ProductId);
        _factory.AddParam(cmd, "@name", p.Name.Trim());
        _factory.AddParam(cmd, "@catId", p.CategoryId);
        _factory.AddParam(cmd, "@price", Convert.ToDouble(p.Price));
        _factory.AddParam(cmd, "@stock", p.StockQuantity);
        _factory.AddParam(cmd, "@desc", p.Description?.Trim());
        _factory.AddParam(cmd, "@img", p.ImageUrl ?? "/images/products/default-product.svg");
        _factory.AddParam(cmd, "@updated", DateTime.UtcNow.ToString("O"));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Products WHERE ProductId = @id;";
        _factory.AddParam(cmd, "@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static Product MapProduct(DbDataReader r) => new()
    {
        ProductId = r.GetInt32(0),
        Name = r.GetString(1),
        CategoryId = r.GetInt32(2),
        CategoryName = r.GetString(3),
        Price = Convert.ToDecimal(r.GetDouble(4)),
        StockQuantity = r.GetInt32(5),
        Description = r.IsDBNull(6) ? null : r.GetString(6),
        ImageUrl = r.IsDBNull(7) ? "/images/products/default-product.svg" : r.GetString(7),
        CreatedAt = DateTime.TryParse(r.GetValue(8)?.ToString(), out var c) ? c : DateTime.UtcNow,
        UpdatedAt = r.IsDBNull(9) ? null : (DateTime.TryParse(r.GetValue(9)?.ToString(), out var u) ? u : null)
    };
}
