using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public interface ICartRepository
{
    Task<List<CartItem>> GetByUserIdAsync(int userId);
    Task<int> GetCountAsync(int userId);
    Task AddOrIncrementAsync(int userId, int productId, int quantity = 1);
    Task UpdateQuantityAsync(int userId, int cartItemId, int quantity);
    Task RemoveItemAsync(int userId, int cartItemId);
    Task ClearUserCartAsync(int userId);
}
