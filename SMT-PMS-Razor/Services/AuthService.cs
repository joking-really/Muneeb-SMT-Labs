using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using AxovionPMS.Models;
using AxovionPMS.Repositories;
using AxovionPMS.Security;

namespace AxovionPMS.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;

    public AuthService(IUserRepository users) => _users = users;

    public async Task<(bool Success, string? Error, User? User)> RegisterAsync(string fullName, string email, string password, string? secretCode, string? address, string? city, string? phone)
    {
        var existing = await _users.GetByEmailAsync(email);
        if (existing is not null)
        {
            return (false, "An account with that email already exists.", null);
        }

        string role = "Customer";
        if (!string.IsNullOrWhiteSpace(secretCode))
        {
            var code = secretCode.Trim().ToUpperInvariant();
            if (code == "ANYONEUSEIT" || code == "AXOVION-ADMIN")
            {
                role = "Admin";
            }
            else if (code == "STOCKMANAGER")
            {
                role = "Stock Manager";
            }
        }

        var user = new User
        {
            FullName = fullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = PasswordHasher.HashPassword(password),
            Role = role,
            Address = address?.Trim(),
            City = city?.Trim(),
            Phone = phone?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        user.UserId = await _users.CreateAsync(user);
        return (true, null, user);
    }

    public async Task<(bool Success, string? Error, User? User)> LoginAsync(string email, string password)
    {
        var user = await _users.GetByEmailAsync(email);
        if (user is null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
        {
            return (false, "Invalid email or password.", null);
        }
        return (true, null, user);
    }

    public async Task SignInCookieAsync(HttpContext httpContext, User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7) });
    }

    public Task SignOutCookieAsync(HttpContext httpContext)
        => httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}
