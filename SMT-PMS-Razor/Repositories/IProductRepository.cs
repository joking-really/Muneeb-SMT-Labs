using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(string? search = null, int? categoryId = null);
    Task<List<Product>> GetRecentAsync(int count);
    Task<Product?> GetByIdAsync(int id);
    Task<DashboardStats> GetDashboardStatsAsync();
    Task<int> CreateAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
