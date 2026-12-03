using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkstationInventory.Data;
using WorkstationInventory.Models;

namespace WorkstationInventory.Pages.Computers;

public class EditModel : PageModel
{
    private readonly ComputerRepository _repo;

    public EditModel(ComputerRepository repo)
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
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!_repo.Update(Computer))
        {
            return NotFound();
        }

        TempData["Notice"] = $"{Computer.Brand} {Computer.Model} was updated.";
        return RedirectToPage("Index");
    }
}
