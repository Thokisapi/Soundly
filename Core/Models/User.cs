using Microsoft.AspNetCore.Identity;
namespace Core.Models;

public class User
{
    public const string UserRole = "user";
    public const string AdminRole = "admin";
    private const int MinPasswordLength = 6;
    
    public bool IsAdmin => Role == "admin";
    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string HashedPassword { get; private set; } = string.Empty;
    public string Role { get; private set; } 
    
    public User(string username, string email)
        : this(0, username, email, string.Empty, UserRole)
    {
    }
    
    private User(int id, string username, string email, string hashedPassword, string role)
    {
        Id = id;
        Username = username;
        Email = email;
        HashedPassword = hashedPassword;
        Role = role;
    }
    
    public static User Restore(int id, string username, string email, string hashedPassword, string role)
    {
        return new User(id, username, email, hashedPassword, role);
    }
    
    public void SetPassword(string password, IPasswordHasher<User> hasher)
    {
        if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
            throw new ArgumentException($"Password must be at least {MinPasswordLength} characters.", nameof(password));

        HashedPassword = hasher.HashPassword(this, password);
    }
    
    public bool VerifyPassword(string password, IPasswordHasher<User> hasher)
    {
        return hasher.VerifyHashedPassword(this, HashedPassword, password)
               != PasswordVerificationResult.Failed;
    }
}
