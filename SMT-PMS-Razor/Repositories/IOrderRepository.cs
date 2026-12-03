using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public interface IOrderRepository
{
    Task<(bool Success, string? Error, int OrderId)> PlaceOrderAsync(Order order, List<CartItem> items);
    Task<List<Order>> GetAllOrdersAsync();
    Task<List<Order>> GetOrdersByUserIdAsync(int userId);
    Task UpdateOrderStatusAsync(int orderId, string status);
}
