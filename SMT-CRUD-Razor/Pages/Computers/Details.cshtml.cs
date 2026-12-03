using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkstationInventory.Data;
using WorkstationInventory.Models;

namespace WorkstationInventory.Pages.Computers;

public class DetailsModel : PageModel
{
    private readonly ComputerRepository _repo;

    public DetailsModel(ComputerRepository repo)
    {
        _repo = repo;
    }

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
}
