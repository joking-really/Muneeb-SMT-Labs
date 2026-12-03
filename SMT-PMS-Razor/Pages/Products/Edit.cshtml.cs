using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;
using AxovionPMS.Services;

namespace AxovionPMS.Pages.Products;

[Authorize(Policy = "RequireAdminOrManager")]
public class EditModel : PageModel
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly IFileService _files;

    public EditModel(IProductRepository products, ICategoryRepository categories, IFileService files)
    {
        _products = products;
        _categories = categories;
        _files = files;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    [BindProperty]
    public IFormFile? ImageFile { get; set; }

    public List<Category> Categories { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _products.GetByIdAsync(id);
        if (item is null) return NotFound();
        Product = item;
        Categories = await _categories.GetAllAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Categories = await _categories.GetAllAsync();
        if (!ModelState.IsValid) return Page();

        var existing = await _products.GetByIdAsync(Product.ProductId);
        if (existing is null) return NotFound();

        Product.ImageUrl = existing.ImageUrl;
        if (ImageFile is { Length: > 0 })
        {
            var (ok, err, path) = await _files.SaveProductImageAsync(ImageFile);
            if (!ok)
            {
                ModelState.AddModelError("ImageFile", err ?? "Invalid image.");
                return Page();
            }
            _files.DeleteImage(existing.ImageUrl);
            Product.ImageUrl = path;
        }

        await _products.UpdateAsync(Product);
        TempData["SuccessMessage"] = $"{Product.Name} updated.";
        return RedirectToPage("Index");
    }
}
