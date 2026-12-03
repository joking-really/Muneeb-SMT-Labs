using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Categories;

[Authorize(Policy = "RequireAdminOrManager")]
public class IndexModel : PageModel
{
    private readonly ICategoryRepository _categories;

    public IndexModel(ICategoryRepository categories) => _categories = categories;

    public List<Category> Categories { get; set; } = new();

    [BindProperty]
    public Category NewCategory { get; set; } = new();

    public async Task OnGetAsync() => Categories = await _categories.GetAllAsync();

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            Categories = await _categories.GetAllAsync();
            return Page();
        }
        await _categories.CreateAsync(NewCategory);
        TempData["SuccessMessage"] = $"Category '{NewCategory.CategoryName}' added.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var ok = await _categories.DeleteAsync(id);
        if (!ok)
        {
            TempData["ErrorMessage"] = "Cannot delete a category that still contains products.";
        }
        else
        {
            TempData["SuccessMessage"] = "Category deleted.";
        }
        return RedirectToPage();
    }
}
