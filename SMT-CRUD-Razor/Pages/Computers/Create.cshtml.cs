using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkstationInventory.Data;
using WorkstationInventory.Models;

namespace WorkstationInventory.Pages.Computers;

public class CreateModel : PageModel
{
    private readonly ComputerRepository _repo;

    public CreateModel(ComputerRepository repo)
    {
        _repo = repo;
    }

    [BindProperty]
    public Computer Computer { get; set; } = new() { Status = "In Stock" };

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _repo.Create(Computer);
        TempData["Notice"] = $"{Computer.Brand} {Computer.Model} was registered successfully.";
        return RedirectToPage("Index");
    }
}
