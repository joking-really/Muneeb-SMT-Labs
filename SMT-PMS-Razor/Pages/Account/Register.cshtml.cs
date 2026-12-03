using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Services;

namespace AxovionPMS.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly IAuthService _auth;

    public RegisterModel(IAuthService auth) => _auth = auth;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public sealed class InputModel
    {
        [Required, StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "SECRET-CODE:")]
        public string? SecretCode { get; set; }

        [Display(Name = "House / Street Address")]
        public string? Address { get; set; }

        public string? City { get; set; }
        public string? Phone { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var (ok, error, user) = await _auth.RegisterAsync(
            Input.FullName, Input.Email, Input.Password, Input.SecretCode, Input.Address, Input.City, Input.Phone);

        if (!ok || user is null)
        {
            ErrorMessage = error ?? "Registration failed.";
            return Page();
        }

        await _auth.SignInCookieAsync(HttpContext, user);
        return (user.Role == "Admin" || user.Role == "Stock Manager")
            ? RedirectToPage("/Admin/Index")
            : RedirectToPage("/Customer/Index");
    }
}
