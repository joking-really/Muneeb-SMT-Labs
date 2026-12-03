using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkstationInventory.Data;
using WorkstationInventory.Models;

namespace WorkstationInventory.Pages.Computers;

public class DeleteModel : PageModel
{
    private readonly ComputerRepository _repo;

    public DeleteModel(ComputerRepository repo)
    {
        _repo = repo;
    }

    [BindProperty]
    public Computer Computer { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var item = _repo.GetById(id);
        if (item is null)
        {
            return NotFound();
        }
        Computer = item;
        return Page();
    }

    public IActionResult OnPost()
    {
        var existing = _repo.GetById(Computer.Id);
        if (existing is null)
        {
            return NotFound();
        }

        _repo.Delete(Computer.Id);
        TempData["Notice"] = $"{existing.Brand} {existing.Model} was removed from inventory.";
        return RedirectToPage("Index");
    }
}
