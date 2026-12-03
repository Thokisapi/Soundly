using Core.Interfaces;
using Core.Models;
using Microsoft.AspNetCore.Identity;

namespace Core.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public void RegisterUser(string username, string email, string password)
    {
        var user = new User(username, email);
        user.SetPassword(password, _passwordHasher);
        _userRepository.CreateUser(user);
    }

    public User? Login(string email, string password)
    {
        var user = _userRepository.GetUserByEmail(email);

        if (user is null || !user.VerifyPassword(password, _passwordHasher))
        {
            return null;
        }

        return user;
    }
}
