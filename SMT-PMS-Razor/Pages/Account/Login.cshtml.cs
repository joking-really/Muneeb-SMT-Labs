using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Services;

namespace AxovionPMS.Pages.Account;

public class LoginModel : PageModel
{
    private readonly IAuthService _auth;

    public LoginModel(IAuthService auth) => _auth = auth;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public sealed class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var (ok, error, user) = await _auth.LoginAsync(Input.Email, Input.Password);
        if (!ok || user is null)
        {
            ErrorMessage = error ?? "Invalid login attempt.";
            return Page();
        }

        await _auth.SignInCookieAsync(HttpContext, user);
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return (user.Role == "Admin" || user.Role == "Stock Manager")
            ? RedirectToPage("/Admin/Index")
            : RedirectToPage("/Customer/Index");
    }
}
