using AxovionPMS.Data;
using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public sealed class CartRepository : ICartRepository
{
    private readonly IDbConnectionFactory _factory;

    public CartRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<List<CartItem>> GetByUserIdAsync(int userId)
    {
        var items = new List<CartItem>();
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT ci.CartItemId, ci.UserId, ci.ProductId, p.Name, p.Price, ci.Quantity, p.ImageUrl, p.StockQuantity, c.CategoryName
            FROM CartItems ci
            INNER JOIN Products p ON p.ProductId = ci.ProductId
            INNER JOIN Categories c ON c.CategoryId = p.CategoryId
            WHERE ci.UserId = @uid
            ORDER BY ci.CartItemId DESC;
            """;
        _factory.AddParam(cmd, "@uid", userId);
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            items.Add(new CartItem
            {
                CartItemId = r.GetInt32(0),
                UserId = r.GetInt32(1),
                ProductId = r.GetInt32(2),
                ProductName = r.GetString(3),
                Price = Convert.ToDecimal(r.GetDouble(4)),
                Quantity = r.GetInt32(5),
                ImageUrl = r.IsDBNull(6) ? "/images/products/default-product.svg" : r.GetString(6),
                AvailableStock = r.GetInt32(7),
                CategoryName = r.GetString(8)
            });
        }
        return items;
    }

    public async Task<int> GetCountAsync(int userId)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(SUM(Quantity), 0) FROM CartItems WHERE UserId = @uid;";
        _factory.AddParam(cmd, "@uid", userId);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync() ?? 0);
    }

    public async Task AddOrIncrementAsync(int userId, int productId, int quantity = 1)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var check = conn.CreateCommand();
        check.CommandText = "SELECT CartItemId, Quantity FROM CartItems WHERE UserId = @uid AND ProductId = @pid;";
        _factory.AddParam(check, "@uid", userId);
        _factory.AddParam(check, "@pid", productId);

        using var r = await check.ExecuteReaderAsync();
        if (await r.ReadAsync())
        {
            var cartItemId = r.GetInt32(0);
            var existingQty = r.GetInt32(1);
            await r.CloseAsync();

            using var upd = conn.CreateCommand();
            upd.CommandText = "UPDATE CartItems SET Quantity = @qty WHERE CartItemId = @cid;";
            _factory.AddParam(upd, "@qty", existingQty + Math.Max(1, quantity));
            _factory.AddParam(upd, "@cid", cartItemId);
            await upd.ExecuteNonQueryAsync();
            return;
        }
        await r.CloseAsync();

        using var ins = conn.CreateCommand();
        ins.CommandText = "INSERT INTO CartItems (UserId, ProductId, Quantity) VALUES (@uid, @pid, @qty);";
        _factory.AddParam(ins, "@uid", userId);
        _factory.AddParam(ins, "@pid", productId);
        _factory.AddParam(ins, "@qty", Math.Max(1, quantity));
        await ins.ExecuteNonQueryAsync();
    }

    public async Task UpdateQuantityAsync(int userId, int cartItemId, int quantity)
    {
        if (quantity <= 0)
        {
            await RemoveItemAsync(userId, cartItemId);
            return;
        }
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE CartItems SET Quantity = @qty WHERE CartItemId = @cid AND UserId = @uid;";
        _factory.AddParam(cmd, "@qty", quantity);
        _factory.AddParam(cmd, "@cid", cartItemId);
        _factory.AddParam(cmd, "@uid", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task RemoveItemAsync(int userId, int cartItemId)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM CartItems WHERE CartItemId = @cid AND UserId = @uid;";
        _factory.AddParam(cmd, "@cid", cartItemId);
        _factory.AddParam(cmd, "@uid", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task ClearUserCartAsync(int userId)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM CartItems WHERE UserId = @uid;";
        _factory.AddParam(cmd, "@uid", userId);
        await cmd.ExecuteNonQueryAsync();
    }
}
