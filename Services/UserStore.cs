using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;

namespace LaptopStore.Services;

public record AppUser(string Email, string FullName, string PasswordHash);

/// <summary>Kho tài khoản đơn giản trong bộ nhớ (mất khi tắt ứng dụng). Mật khẩu được băm bằng PasswordHasher.</summary>
public class UserStore
{
    private readonly ConcurrentDictionary<string, AppUser> _users = new(StringComparer.OrdinalIgnoreCase);
    private readonly PasswordHasher<string> _hasher = new();

    public UserStore()
    {
        // Tài khoản demo
        Register(Pages.Account.LoginModel.DemoEmail, "Khách Demo", Pages.Account.LoginModel.DemoPassword);
    }

    public bool Register(string email, string fullName, string password)
    {
        var user = new AppUser(email, fullName, _hasher.HashPassword(email, password));
        return _users.TryAdd(email, user);
    }

    public AppUser? Validate(string email, string password)
    {
        if (!_users.TryGetValue(email, out var user)) return null;
        var result = _hasher.VerifyHashedPassword(email, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
