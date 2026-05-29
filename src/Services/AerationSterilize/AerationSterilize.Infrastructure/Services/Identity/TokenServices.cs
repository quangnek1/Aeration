using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AerationSterilize.Application.Abstractions.Identity;
using AerationSterilize.Application.Features.V1.Auth.Common;
using AerationSterilize.Domain.Entities.Identity;
using Microsoft.IdentityModel.Tokens;
using Shared.Configurations;

namespace AerationSterilize.Infrastructure.Services.Identity;
public class TokenServices : ITokenServices
{
    private readonly JwtSettings _jwtSettings;
    public TokenServices(JwtSettings jwtSettings)
    {
        _jwtSettings = jwtSettings;
    }
    public Response.TokenResponse GetToken(AppUser user, IList<string> roles)
    {
        var accessToken = GenerateJwtToken(user, roles);
        var refreshToken = GenerateRefreshToken();
        var result = new Response.TokenResponse(ExpiresIn: 10000, AccessToken: accessToken, RefreshToken: refreshToken);

        return result;
    }

    private string GenerateJwtToken(AppUser user, IList<string> roles)
    {
        var authClaims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // ID duy nhất của token
        };

        // Nhồi Roles vào Token để Frontend biết đường hiển thị menu Admin hay Customer
        foreach (var role in roles)
            authClaims.Add(new Claim(ClaimTypes.Role, role));

        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.ValidIssuer,
            audience: _jwtSettings.ValidAudience,
            expires: DateTime.UtcNow.AddMinutes(5), // Access token sống 5 phút
            claims: authClaims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];

        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);

        return Convert.ToBase64String(randomNumber);
    }
}
