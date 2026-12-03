using System.Data.Common;
using AxovionPMS.Data;
using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly IDbConnectionFactory _factory;

    public OrderRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<(bool Success, string? Error, int OrderId)> PlaceOrderAsync(Order order, List<CartItem> items)
    {
        if (items.Count == 0)
        {
            return (false, "Your shopping cart is empty.", 0);
        }

        using var conn = await _factory.CreateOpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            foreach (var item in items)
            {
                using var stockCmd = conn.CreateCommand();
                stockCmd.Transaction = tx;
                stockCmd.CommandText = "SELECT StockQuantity FROM Products WHERE ProductId = @pid;";
                _factory.AddParam(stockCmd, "@pid", item.ProductId);
                var currentStock = Convert.ToInt32(await stockCmd.ExecuteScalarAsync() ?? 0);
                if (currentStock < item.Quantity)
                {
                    await tx.RollbackAsync();
                    return (false, $"Insufficient stock for {item.ProductName} (only {currentStock} remaining).", 0);
                }
            }

            decimal total = items.Sum(i => i.SubTotal);
            int orderId;

            using (var orderCmd = conn.CreateCommand())
            {
                orderCmd.Transaction = tx;
                orderCmd.CommandText = $"""
                    INSERT INTO Orders (UserId, CustomerName, CustomerEmail, OrderDate, TotalAmount, Status, PaymentMethod, ShippingAddress, City, PostalCode, Phone, Notes)
                    VALUES (@uid, @name, @email, @date, @total, @status, @pay, @addr, @city, @postal, @phone, @notes);
                    {_factory.LastInsertIdSql()}
                    """;
                _factory.AddParam(orderCmd, "@uid", order.UserId);
                _factory.AddParam(orderCmd, "@name", order.CustomerName.Trim());
                _factory.AddParam(orderCmd, "@email", order.CustomerEmail.Trim());
                _factory.AddParam(orderCmd, "@date", DateTime.UtcNow.ToString("O"));
                _factory.AddParam(orderCmd, "@total", Convert.ToDouble(total));
                _factory.AddParam(orderCmd, "@status", "Pending");
                _factory.AddParam(orderCmd, "@pay", order.PaymentMethod);
                _factory.AddParam(orderCmd, "@addr", order.ShippingAddress.Trim());
                _factory.AddParam(orderCmd, "@city", order.City.Trim());
                _factory.AddParam(orderCmd, "@postal", order.PostalCode?.Trim());
                _factory.AddParam(orderCmd, "@phone", order.Phone.Trim());
                _factory.AddParam(orderCmd, "@notes", order.Notes?.Trim());
                orderId = Convert.ToInt32(await orderCmd.ExecuteScalarAsync());
            }

            foreach (var item in items)
            {
                using var itemCmd = conn.CreateCommand();
                itemCmd.Transaction = tx;
                itemCmd.CommandText = """
                    INSERT INTO OrderItems (OrderId, ProductId, ProductName, UnitPrice, Quantity, SubTotal, ImageUrl)
                    VALUES (@oid, @pid, @pname, @price, @qty, @sub, @img);
                    """;
                _factory.AddParam(itemCmd, "@oid", orderId);
                _factory.AddParam(itemCmd, "@pid", item.ProductId);
                _factory.AddParam(itemCmd, "@pname", item.ProductName);
                _factory.AddParam(itemCmd, "@price", Convert.ToDouble(item.Price));
                _factory.AddParam(itemCmd, "@qty", item.Quantity);
                _factory.AddParam(itemCmd, "@sub", Convert.ToDouble(item.SubTotal));
                _factory.AddParam(itemCmd, "@img", item.ImageUrl);
                await itemCmd.ExecuteNonQueryAsync();

                using var decCmd = conn.CreateCommand();
                decCmd.Transaction = tx;
                decCmd.CommandText = "UPDATE Products SET StockQuantity = StockQuantity - @qty WHERE ProductId = @pid;";
                _factory.AddParam(decCmd, "@qty", item.Quantity);
                _factory.AddParam(decCmd, "@pid", item.ProductId);
                await decCmd.ExecuteNonQueryAsync();
            }

            using (var clearCmd = conn.CreateCommand())
            {
                clearCmd.Transaction = tx;
                clearCmd.CommandText = "DELETE FROM CartItems WHERE UserId = @uid;";
                _factory.AddParam(clearCmd, "@uid", order.UserId);
                await clearCmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            return (true, null, orderId);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, ex.Message, 0);
        }
    }

    public async Task<List<Order>> GetAllOrdersAsync() => await QueryOrdersAsync(null);
    public async Task<List<Order>> GetOrdersByUserIdAsync(int userId) => await QueryOrdersAsync(userId);

    public async Task UpdateOrderStatusAsync(int orderId, string status)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Orders SET Status = @status WHERE OrderId = @oid;";
        _factory.AddParam(cmd, "@status", status);
        _factory.AddParam(cmd, "@oid", orderId);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task<List<Order>> QueryOrdersAsync(int? userId)
    {
        var orders = new List<Order>();
        using var conn = await _factory.CreateOpenConnectionAsync();
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = userId.HasValue
                ? "SELECT OrderId, UserId, CustomerName, CustomerEmail, OrderDate, TotalAmount, Status, PaymentMethod, ShippingAddress, City, PostalCode, Phone, Notes FROM Orders WHERE UserId = @uid ORDER BY OrderId DESC;"
                : "SELECT OrderId, UserId, CustomerName, CustomerEmail, OrderDate, TotalAmount, Status, PaymentMethod, ShippingAddress, City, PostalCode, Phone, Notes FROM Orders ORDER BY OrderId DESC;";
            if (userId.HasValue) _factory.AddParam(cmd, "@uid", userId.Value);

            using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                orders.Add(MapOrder(r));
            }
        }

        foreach (var o in orders)
        {
            using var itemCmd = conn.CreateCommand();
            itemCmd.CommandText = "SELECT OrderItemId, OrderId, ProductId, ProductName, UnitPrice, Quantity, SubTotal, ImageUrl FROM OrderItems WHERE OrderId = @oid;";
            _factory.AddParam(itemCmd, "@oid", o.OrderId);
            using var ir = await itemCmd.ExecuteReaderAsync();
            while (await ir.ReadAsync())
            {
                o.Items.Add(new OrderItem
                {
                    OrderItemId = ir.GetInt32(0),
                    OrderId = ir.GetInt32(1),
                    ProductId = ir.GetInt32(2),
                    ProductName = ir.GetString(3),
                    UnitPrice = Convert.ToDecimal(ir.GetDouble(4)),
                    Quantity = ir.GetInt32(5),
                    SubTotal = Convert.ToDecimal(ir.GetDouble(6)),
                    ImageUrl = ir.IsDBNull(7) ? null : ir.GetString(7)
                });
            }
        }
        return orders;
    }

    private static Order MapOrder(DbDataReader r) => new()
    {
        OrderId = r.GetInt32(0),
        UserId = r.GetInt32(1),
        CustomerName = r.GetString(2),
        CustomerEmail = r.GetString(3),
        OrderDate = DateTime.TryParse(r.GetValue(4)?.ToString(), out var d) ? d : DateTime.UtcNow,
        TotalAmount = Convert.ToDecimal(r.GetDouble(5)),
        Status = r.GetString(6),
        PaymentMethod = r.GetString(7),
        ShippingAddress = r.GetString(8),
        City = r.GetString(9),
        PostalCode = r.IsDBNull(10) ? null : r.GetString(10),
        Phone = r.GetString(11),
        Notes = r.IsDBNull(12) ? null : r.GetString(12)
    };
}
