using StudentAPI.Models.DTOs.Auth;

namespace StudentAPI.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<bool> ChangePasswordAsync(string username, ChangePasswordRequest request);
}
