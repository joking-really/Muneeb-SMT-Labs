using System.Data.Common;
using AxovionPMS.Data;
using AxovionPMS.Models;

namespace AxovionPMS.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _factory;

    public UserRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT UserId, FullName, Email, PasswordHash, Role, Address, City, PostalCode, Phone, CreatedAt FROM Users WHERE LOWER(Email) = LOWER(@email);";
        _factory.AddParam(cmd, "@email", email.Trim());

        using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? MapUser(r) : null;
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT UserId, FullName, Email, PasswordHash, Role, Address, City, PostalCode, Phone, CreatedAt FROM Users WHERE UserId = @id;";
        _factory.AddParam(cmd, "@id", userId);

        using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? MapUser(r) : null;
    }

    public async Task<int> CreateAsync(User user)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"""
            INSERT INTO Users (FullName, Email, PasswordHash, Role, Address, City, PostalCode, Phone, CreatedAt)
            VALUES (@name, @email, @hash, @role, @addr, @city, @postal, @phone, @created);
            {_factory.LastInsertIdSql()}
            """;
        _factory.AddParam(cmd, "@name", user.FullName.Trim());
        _factory.AddParam(cmd, "@email", user.Email.Trim().ToLowerInvariant());
        _factory.AddParam(cmd, "@hash", user.PasswordHash);
        _factory.AddParam(cmd, "@role", user.Role);
        _factory.AddParam(cmd, "@addr", user.Address);
        _factory.AddParam(cmd, "@city", user.City);
        _factory.AddParam(cmd, "@postal", user.PostalCode);
        _factory.AddParam(cmd, "@phone", user.Phone);
        _factory.AddParam(cmd, "@created", user.CreatedAt.ToString("O"));
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task UpdateProfileAsync(int userId, string fullName, string? address, string? city, string? postalCode, string? phone)
    {
        using var conn = await _factory.CreateOpenConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE Users
            SET FullName = @name,
                Address = @addr,
                City = @city,
                PostalCode = @postal,
                Phone = @phone
            WHERE UserId = @id;
            """;
        _factory.AddParam(cmd, "@id", userId);
        _factory.AddParam(cmd, "@name", fullName.Trim());
        _factory.AddParam(cmd, "@addr", address?.Trim());
        _factory.AddParam(cmd, "@city", city?.Trim());
        _factory.AddParam(cmd, "@postal", postalCode?.Trim());
        _factory.AddParam(cmd, "@phone", phone?.Trim());
        await cmd.ExecuteNonQueryAsync();
    }

    private static User MapUser(DbDataReader r) => new()
    {
        UserId = r.GetInt32(0),
        FullName = r.GetString(1),
        Email = r.GetString(2),
        PasswordHash = r.GetString(3),
        Role = r.GetString(4),
        Address = r.IsDBNull(5) ? null : r.GetString(5),
        City = r.IsDBNull(6) ? null : r.GetString(6),
        PostalCode = r.IsDBNull(7) ? null : r.GetString(7),
        Phone = r.IsDBNull(8) ? null : r.GetString(8),
        CreatedAt = DateTime.TryParse(r.GetValue(9)?.ToString(), out var dt) ? dt : DateTime.UtcNow
    };
}
