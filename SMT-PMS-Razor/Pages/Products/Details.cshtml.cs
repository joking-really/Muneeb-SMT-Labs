using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Products;

[Authorize(Policy = "RequireAdminOrManager")]
public class DetailsModel : PageModel
{
    private readonly IProductRepository _products;

    public DetailsModel(IProductRepository products) => _products = products;
    public Product Product { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _products.GetByIdAsync(id);
        if (item is null) return NotFound();
        Product = item;
        return Page();
    }
}
