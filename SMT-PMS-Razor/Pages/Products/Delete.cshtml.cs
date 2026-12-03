using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;
using AxovionPMS.Services;

namespace AxovionPMS.Pages.Products;

[Authorize(Policy = "RequireAdminOrManager")]
public class DeleteModel : PageModel
{
    private readonly IProductRepository _products;
    private readonly IFileService _files;

    public DeleteModel(IProductRepository products, IFileService files)
    {
        _products = products;
        _files = files;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _products.GetByIdAsync(id);
        if (item is null) return NotFound();
        Product = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var existing = await _products.GetByIdAsync(Product.ProductId);
        if (existing is null) return NotFound();
        _files.DeleteImage(existing.ImageUrl);
        await _products.DeleteAsync(Product.ProductId);
        TempData["SuccessMessage"] = $"{existing.Name} deleted.";
        return RedirectToPage("Index");
    }
}
