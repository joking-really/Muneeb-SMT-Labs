using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AxovionPMS.Pages;

public class IndexModel : PageModel
{
    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/Account/Login");
        }
        if (User.IsInRole("Admin") || User.IsInRole("Stock Manager"))
        {
            return RedirectToPage("/Admin/Index");
        }
        return RedirectToPage("/Customer/Index");
    }
}
