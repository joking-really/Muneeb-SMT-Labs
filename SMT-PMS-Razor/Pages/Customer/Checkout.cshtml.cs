using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Customer;

[Authorize(Policy = "RequireCustomerOrAdmin")]
public class CheckoutModel : PageModel
{
    private readonly ICartRepository _cart;
    private readonly IOrderRepository _orders;
    private readonly IUserRepository _users;

    public CheckoutModel(ICartRepository cart, IOrderRepository orders, IUserRepository users)
    {
        _cart = cart;
        _orders = orders;
        _users = users;
    }

    public List<CartItem> Items { get; set; } = new();
    public decimal Total => Items.Sum(i => i.SubTotal);

    [BindProperty]
    public CheckoutInput Input { get; set; } = new();

    public sealed class CheckoutInput
    {
        [Required] public string CustomerName { get; set; } = string.Empty;
        [Required, Phone] public string Phone { get; set; } = string.Empty;
        [Required, StringLength(250)] public string ShippingAddress { get; set; } = string.Empty;
        [Required, StringLength(100)] public string City { get; set; } = string.Empty;
        public string? PostalCode { get; set; }
        [Required] public string PaymentMethod { get; set; } = "Cash on Delivery";
        public string? Notes { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)) return Challenge();
        Items = await _cart.GetByUserIdAsync(uid);
        if (!Items.Any()) return RedirectToPage("/Customer/Cart");

        var user = await _users.GetByIdAsync(uid);
        if (user is not null)
        {
            Input.CustomerName = user.FullName;
            Input.Phone = user.Phone ?? string.Empty;
            Input.ShippingAddress = user.Address ?? string.Empty;
            Input.City = user.City ?? string.Empty;
            Input.PostalCode = user.PostalCode;
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)) return Challenge();
        Items = await _cart.GetByUserIdAsync(uid);
        if (!ModelState.IsValid) return Page();

        var order = new Order
        {
            UserId = uid,
            CustomerName = Input.CustomerName,
            CustomerEmail = User.FindFirstValue(ClaimTypes.Email) ?? "",
            ShippingAddress = Input.ShippingAddress,
            City = Input.City,
            PostalCode = Input.PostalCode,
            Phone = Input.Phone,
            PaymentMethod = Input.PaymentMethod,
            Notes = Input.Notes
        };

        var (ok, err, orderId) = await _orders.PlaceOrderAsync(order, Items);
        if (!ok)
        {
            TempData["ErrorMessage"] = err ?? "Checkout failed.";
            return Page();
        }

        TempData["SuccessMessage"] = $"Order #{orderId} placed successfully!";
        return RedirectToPage("/Customer/Orders");
    }
}
