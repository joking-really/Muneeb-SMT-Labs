using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Repositories;

namespace AxovionPMS.Pages.Customer;

[Authorize(Policy = "RequireCustomerOrAdmin")]
public class ProfileModel : PageModel
{
    private readonly IUserRepository _users;

    public ProfileModel(IUserRepository users) => _users = users;

    [BindProperty]
    public ProfileInput Input { get; set; } = new();

    public sealed class ProfileInput
    {
        [Required] public string FullName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
    }

    public async Task OnGetAsync()
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            var user = await _users.GetByIdAsync(uid);
            if (user is not null)
            {
                Input.FullName = user.FullName;
                Input.Address = user.Address;
                Input.City = user.City;
                Input.PostalCode = user.PostalCode;
                Input.Phone = user.Phone;
            }
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            await _users.UpdateProfileAsync(uid, Input.FullName, Input.Address, Input.City, Input.PostalCode, Input.Phone);
            TempData["SuccessMessage"] = "Shipping profile updated.";
        }
        return RedirectToPage();
    }
}
