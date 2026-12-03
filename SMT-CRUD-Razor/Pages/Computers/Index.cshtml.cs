using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkstationInventory.Data;
using WorkstationInventory.Models;

namespace WorkstationInventory.Pages.Computers;

public class IndexModel : PageModel
{
    private readonly ComputerRepository _repo;

    public IndexModel(ComputerRepository repo)
    {
        _repo = repo;
    }

    public List<Computer> Computers { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    public void OnGet()
    {
        Computers = _repo.GetAll(SearchTerm, StatusFilter);
    }
}
