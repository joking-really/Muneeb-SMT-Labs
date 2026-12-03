using AxovionPMS.Models;

namespace AxovionPMS.Services;

public interface IAuthService
{
    Task<(bool Success, string? Error, User? User)> RegisterAsync(string fullName, string email, string password, string? secretCode, string? address, string? city, string? phone);
    Task<(bool Success, string? Error, User? User)> LoginAsync(string email, string password);
    Task SignInCookieAsync(HttpContext httpContext, User user);
    Task SignOutCookieAsync(HttpContext httpContext);
}
