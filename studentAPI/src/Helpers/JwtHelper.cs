using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentAPI.Models.Entities;

namespace StudentAPI.Helpers;

public class JwtHelper
{
    private readonly IConfiguration _configuration;

    public JwtHelper(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        string key = _configuration["Jwt:Key"] ?? "dev_only_super_secret_key_change_me_2026";
        string issuer = _configuration["Jwt:Issuer"] ?? "StudentAPI";
        string audience = _configuration["Jwt:Audience"] ?? "StudentAPIClients";
        string? envExpires = Environment.GetEnvironmentVariable("JWT_EXPIRES_MINUTES");
        int expiresMinutes = int.TryParse(envExpires, out int envMinutes)
            ? envMinutes
            : (int.TryParse(_configuration["Jwt:ExpiresMinutes"], out int minutes) ? minutes : 120);

        SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(key));
        SigningCredentials credentials = new(securityKey, SecurityAlgorithms.HmacSha256);

        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role)
        ];

        JwtSecurityToken token = new(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
