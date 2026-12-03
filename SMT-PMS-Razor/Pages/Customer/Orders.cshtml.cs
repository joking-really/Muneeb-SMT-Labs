using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Customer;

[Authorize(Policy = "RequireCustomerOrAdmin")]
public class OrdersModel : PageModel
{
    private readonly IOrderRepository _orders;

    public OrdersModel(IOrderRepository orders) => _orders = orders;

    public List<Order> Orders { get; set; } = new();

    public async Task OnGetAsync()
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            Orders = await _orders.GetOrdersByUserIdAsync(uid);
        }
    }
}
