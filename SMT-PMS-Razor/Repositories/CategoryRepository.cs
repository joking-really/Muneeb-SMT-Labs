using AxovionPMS.Data;
using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly IDbConnectionFactory _factory;

    public CategoryRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<List<Category>> GetAllAsync()
    {
        var list = new List<Category>();
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT c.CategoryId, c.CategoryName, c.Description, c.ColorBadge, COUNT(p.ProductId) AS ProductCount
            FROM Categories c
            LEFT JOIN Products p ON p.CategoryId = c.CategoryId
            GROUP BY c.CategoryId, c.CategoryName, c.Description, c.ColorBadge
            ORDER BY c.CategoryName ASC;
            """;
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new Category
            {
                CategoryId = r.GetInt32(0),
                CategoryName = r.GetString(1),
                Description = r.IsDBNull(2) ? null : r.GetString(2),
                ColorBadge = r.GetString(3),
                ProductCount = Convert.ToInt32(r.GetValue(4))
            });
        }
        return list;
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT CategoryId, CategoryName, Description, ColorBadge FROM Categories WHERE CategoryId = @id;";
        _factory.AddParam(cmd, "@id", id);
        using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new Category
        {
            CategoryId = r.GetInt32(0),
            CategoryName = r.GetString(1),
            Description = r.IsDBNull(2) ? null : r.GetString(2),
            ColorBadge = r.GetString(3)
        };
    }

    public async Task<int> CreateAsync(Category category)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"""
            INSERT INTO Categories (CategoryName, Description, ColorBadge)
            VALUES (@name, @desc, @badge);
            {_factory.LastInsertIdSql()}
            """;
        _factory.AddParam(cmd, "@name", category.CategoryName.Trim());
        _factory.AddParam(cmd, "@desc", category.Description?.Trim());
        _factory.AddParam(cmd, "@badge", string.IsNullOrWhiteSpace(category.ColorBadge) ? "primary" : category.ColorBadge.Trim());
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var check = conn.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM Products WHERE CategoryId = @id;";
        _factory.AddParam(check, "@id", id);
        if (Convert.ToInt64(await check.ExecuteScalarAsync() ?? 0L) > 0)
        {
            return false;
        }

        using var del = conn.CreateCommand();
        del.CommandText = "DELETE FROM Categories WHERE CategoryId = @id;";
        _factory.AddParam(del, "@id", id);
        return await del.ExecuteNonQueryAsync() > 0;
    }
}
