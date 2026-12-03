using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Products;

[Authorize(Policy = "RequireAdminOrManager")]
public class IndexModel : PageModel
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;

    public IndexModel(IProductRepository products, ICategoryRepository categories)
    {
        _products = products;
        _categories = categories;
    }

    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public async Task OnGetAsync()
    {
        Categories = await _categories.GetAllAsync();
        Products = await _products.GetAllAsync(Search, CategoryId);
    }
}
