using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;
using AxovionPMS.Services;

namespace AxovionPMS.Pages.Products;

[Authorize(Policy = "RequireAdminOrManager")]
public class CreateModel : PageModel
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly IFileService _files;

    public CreateModel(IProductRepository products, ICategoryRepository categories, IFileService files)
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

    public async Task OnGetAsync() => Categories = await _categories.GetAllAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        Categories = await _categories.GetAllAsync();
        if (!ModelState.IsValid) return Page();

        var (ok, err, path) = await _files.SaveProductImageAsync(ImageFile);
        if (!ok)
        {
            ModelState.AddModelError("ImageFile", err ?? "Invalid image.");
            return Page();
        }
        if (!string.IsNullOrEmpty(path)) Product.ImageUrl = path;

        await _products.CreateAsync(Product);
        TempData["SuccessMessage"] = $"{Product.Name} created.";
        return RedirectToPage("Index");
    }
}
