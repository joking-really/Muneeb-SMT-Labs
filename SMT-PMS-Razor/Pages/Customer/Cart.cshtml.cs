using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Models;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Customer;

[Authorize(Policy = "RequireCustomerOrAdmin")]
public class CartModel : PageModel
{
    private readonly ICartRepository _cart;

    public CartModel(ICartRepository cart) => _cart = cart;

    public List<CartItem> Items { get; set; } = new();
    public decimal Total => Items.Sum(i => i.SubTotal);

    public async Task OnGetAsync()
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            Items = await _cart.GetByUserIdAsync(uid);
        }
    }

    public async Task<IActionResult> OnPostUpdateAsync(int cartItemId, int quantity)
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            await _cart.UpdateQuantityAsync(uid, cartItemId, quantity);
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveAsync(int cartItemId)
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            await _cart.RemoveItemAsync(uid, cartItemId);
        }
        return RedirectToPage();
    }
}
