using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Admin;

[Authorize(Policy = "RequireAdminOrManager")]
public class OrdersModel : PageModel
{
    private readonly IOrderRepository _orders;

    public OrdersModel(IOrderRepository orders) => _orders = orders;

    public List<Order> Orders { get; set; } = new();

    public async Task OnGetAsync() => Orders = await _orders.GetAllOrdersAsync();

    public async Task<IActionResult> OnPostUpdateStatusAsync(int orderId, string status)
    {
        await _orders.UpdateOrderStatusAsync(orderId, status);
        TempData["SuccessMessage"] = $"Order #{orderId} updated to {status}.";
        return RedirectToPage();
    }
}
