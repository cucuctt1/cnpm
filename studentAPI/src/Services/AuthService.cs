using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Helpers;
using StudentAPI.Models.DTOs.Auth;
using StudentAPI.Models.Entities;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly JwtHelper _jwtHelper;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(AppDbContext context, JwtHelper jwtHelper, IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _jwtHelper = jwtHelper;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        User? user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user is null)
        {
            return null;
        }

        if (!IsPasswordValid(user, request.Password))
        {
            return null;
        }

        string token = _jwtHelper.GenerateToken(user);

        return new LoginResponse
        {
            Token = token,
            Username = user.Username,
            Role = user.Role,
            MustChangePassword = user.MustChangePassword
        };
    }

    public async Task<bool> ChangePasswordAsync(string username, ChangePasswordRequest request)
    {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user is null)
        {
            return false;
        }

        if (!IsPasswordValid(user, request.CurrentPassword))
        {
            return false;
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);
        user.MustChangePassword = false;

        await _context.SaveChangesAsync();
        return true;
    }

    private bool IsPasswordValid(User user, string password)
    {
        PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            return true;
        }

        return user.PasswordHash == password;
    }
}
