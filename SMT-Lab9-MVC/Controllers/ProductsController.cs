using Microsoft.AspNetCore.Mvc;
using AxovionHardwareMvc.Data;
using AxovionHardwareMvc.Models;

namespace AxovionHardwareMvc.Controllers;

public class ProductsController : Controller
{
    private const long MaxImageSize = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp"
    };

    private readonly StoreDatabase _database;
    private readonly IWebHostEnvironment _environment;

    public ProductsController(StoreDatabase database, IWebHostEnvironment environment)
    {
        _database = database;
        _environment = environment;
    }

    public IActionResult Index(string? search, string? category)
    {
        ViewBag.Search = search;
        ViewBag.SelectedCategory = category;
        ViewBag.Categories = _database.GetCategories();
        return View(_database.GetProducts(search, category));
    }

    public IActionResult Details(int id)
    {
        var product = _database.GetProduct(id);
        return product is null ? NotFound() : View(product);
    }

    public IActionResult Create()
    {
        return View(new Product());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product, IFormFile? image)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        product.ImagePath = await SaveImageAsync(image);
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _database.CreateProduct(product);
        TempData["Notice"] = $"{product.Name} was added to Axovion Hardware Store.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var product = _database.GetProduct(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product, IFormFile? image)
    {
        if (id != product.Id)
        {
            return BadRequest();
        }

        var existing = _database.GetProduct(id);
        if (existing is null)
        {
            return NotFound();
        }

        product.ImagePath = existing.ImagePath;
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        if (image is { Length: > 0 })
        {
            var newPath = await SaveImageAsync(image);
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            DeleteUploadedFile(existing.ImagePath);
            product.ImagePath = newPath;
        }

        _database.UpdateProduct(product);
        TempData["Notice"] = $"{product.Name} was updated.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var product = _database.GetProduct(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var existing = _database.GetProduct(id);
        if (existing is null)
        {
            return NotFound();
        }

        DeleteUploadedFile(existing.ImagePath);
        _database.DeleteProduct(id);
        TempData["Notice"] = $"{existing.Name} was deleted from the catalog.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string?> SaveImageAsync(IFormFile? image)
    {
        if (image is null || image.Length == 0)
        {
            return null;
        }

        if (image.Length > MaxImageSize)
        {
            ModelState.AddModelError("image", "Image size must not exceed 5 MB.");
            return null;
        }

        var ext = Path.GetExtension(image.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            ModelState.AddModelError("image", "Only JPG, PNG, GIF, and WEBP images are supported.");
            return null;
        }

        var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(uploadsDir);
        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadsDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await image.CopyToAsync(stream);
        return $"/uploads/products/{fileName}";
    }

    private void DeleteUploadedFile(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath) || !imagePath.StartsWith("/uploads/products/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fullPath = Path.Combine(_environment.WebRootPath, imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}
