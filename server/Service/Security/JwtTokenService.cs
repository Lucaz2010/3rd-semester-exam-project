using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Infrastructure.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Service.Security;

public class JwtTokenService(IConfiguration configuration) : ITokenService
{
    private readonly string _issuer =
        configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer is missing.");

    private readonly string _audience =
        configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience is missing.");

    private readonly int _expirationMinutes =
        int.TryParse(configuration["Jwt:ExpirationMinutes"], out var minutes) ? minutes : 60;

    private readonly SymmetricSecurityKey _key = new(
        Encoding.UTF8.GetBytes(
            configuration["JwtSecret"] ?? throw new InvalidOperationException("JwtSecret is missing.")));

    public string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expirationMinutes),
            signingCredentials: new SigningCredentials(_key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}