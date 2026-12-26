using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Web.Api.Infrastructure.Interfaces;

/// <summary>
/// Thin wrapper around JWT serialization and validation for testability.
/// </summary>
public interface IJwtTokenHandler
{
    /// <summary>Serializes a <see cref="JwtSecurityToken"/> to compact JWS format.</summary>
    string WriteToken(JwtSecurityToken jwt);

    /// <summary>Validates a compact JWT string against <paramref name="validationParameters"/>.</summary>
    ClaimsPrincipal? ValidateToken(string token, TokenValidationParameters validationParameters);
}
