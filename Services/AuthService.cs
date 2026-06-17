using LibraryBlazor.Data;
using LibraryBlazor.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace LibraryBlazor.Services;

public class AuthService
{
    private readonly LibraryContext _context;
    public User? CurrentUser { get; private set; }

    public AuthService(LibraryContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(string name, string email, string password)
    {
        bool exists = await _context.Users.AnyAsync(u => u.Email == email);
        if (exists)
            return (false, "An account with that email already exists.");

        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = HashPassword(password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        CurrentUser = user;
        return (true, "Account created successfully.");
    }

    public async Task<(bool Success, string Message)> LoginAsync(string email, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || !VerifyPassword(user.PasswordHash, password))
            return (false, "Invalid email or password.");

        CurrentUser = user;
        return (true, $"Welcome back, {user.Name}!");
    }

    public void Logout() => CurrentUser = null;

    public bool IsLoggedIn => CurrentUser != null;
    public bool IsAdmin => CurrentUser?.Role == "Admin";
    private static string HashPassword(string password)
    {
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        return hasher.HashPassword(null!, password);
    }

    private static bool VerifyPassword(string hashedPassword, string inputPassword)
    {
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(null!, hashedPassword, inputPassword);
        return result == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Success;
    }
}