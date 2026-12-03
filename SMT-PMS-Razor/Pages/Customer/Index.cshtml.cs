using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Customer;

[Authorize(Policy = "RequireCustomerOrAdmin")]
public class IndexModel : PageModel
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly ICartRepository _cart;

    public IndexModel(IProductRepository products, ICategoryRepository categories, ICartRepository cart)
    {
        _products = products;
        _categories = categories;
        _cart = cart;
    }

    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int CartCount { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public async Task OnGetAsync()
    {
        Categories = await _categories.GetAllAsync();
        Products = await _products.GetAllAsync(Search, CategoryId);
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            CartCount = await _cart.GetCountAsync(uid);
        }
    }

    public async Task<IActionResult> OnPostAddToCartAsync(int productId, int quantity = 1)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            return Challenge();
        }
        await _cart.AddOrIncrementAsync(uid, productId, quantity);
        TempData["SuccessMessage"] = "Added item to your cart.";
        return RedirectToPage();
    }
}
