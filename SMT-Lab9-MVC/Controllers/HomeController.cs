using Microsoft.AspNetCore.Mvc;
using AxovionHardwareMvc.Data;

namespace AxovionHardwareMvc.Controllers;

public class HomeController : Controller
{
    private readonly StoreDatabase _database;

    public HomeController(StoreDatabase database)
    {
        _database = database;
    }

    public IActionResult Index()
    {
        var products = _database.GetProducts();
        ViewBag.TotalProducts = products.Count;
        ViewBag.TotalUnits = products.Sum(p => p.Stock);
        ViewBag.Categories = _database.GetCategories();
        return View(products.Take(4).ToList());
    }
}
