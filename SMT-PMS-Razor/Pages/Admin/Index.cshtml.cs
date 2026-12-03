using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Admin;

[Authorize(Policy = "RequireAdminOrManager")]
public class IndexModel : PageModel
{
    private readonly IProductRepository _products;

    public IndexModel(IProductRepository products) => _products = products;

    public DashboardStats Stats { get; set; } = new();
    public List<Product> RecentProducts { get; set; } = new();

    public async Task OnGetAsync()
    {
        Stats = await _products.GetDashboardStatsAsync();
        RecentProducts = await _products.GetRecentAsync(6);
    }
}
