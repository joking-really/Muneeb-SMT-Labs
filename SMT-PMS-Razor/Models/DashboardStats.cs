namespace AxovionPMS.Models;

public sealed class DashboardStats
{
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public int InStockCount { get; set; }
    public int LowStockCount { get; set; }
    public int TotalOrders { get; set; }
}
