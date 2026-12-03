using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int userId);
    Task<int> CreateAsync(User user);
    Task UpdateProfileAsync(int userId, string fullName, string? address, string? city, string? postalCode, string? phone);
}
