using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkstationInventory.Data;

namespace WorkstationInventory.Pages;

public class IndexModel : PageModel
{
    private readonly ComputerRepository _repo;

    public IndexModel(ComputerRepository repo)
    {
        _repo = repo;
    }

    public int Total { get; set; }
    public int InStock { get; set; }
    public int InUse { get; set; }
    public int Maintenance { get; set; }
    public decimal TotalValue { get; set; }

    public void OnGet()
    {
        var summary = _repo.GetSummary();
        Total = summary.Total;
        InStock = summary.InStock;
        InUse = summary.InUse;
        Maintenance = summary.Maintenance;
        TotalValue = summary.TotalValue;
    }
}
