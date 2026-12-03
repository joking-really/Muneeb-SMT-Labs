using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AxovionPMS.Services;

namespace AxovionPMS.Pages.Account;

public class LogoutModel : PageModel
{
    private readonly IAuthService _auth;

    public LogoutModel(IAuthService auth) => _auth = auth;

    public async Task<IActionResult> OnGetAsync()
    {
        await _auth.SignOutCookieAsync(HttpContext);
        return RedirectToPage("/Account/Login");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _auth.SignOutCookieAsync(HttpContext);
        return RedirectToPage("/Account/Login");
    }
}
