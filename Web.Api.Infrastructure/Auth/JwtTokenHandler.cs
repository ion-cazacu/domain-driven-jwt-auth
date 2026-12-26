using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Web.Api.Infrastructure.Interfaces;

namespace Web.Api.Infrastructure.Auth;

/// <summary>
/// Serializes and validates HS256 JWT tokens using <see cref="JwtSecurityTokenHandler"/>.
/// </summary>
public sealed class JwtTokenHandler : IJwtTokenHandler
{
    private readonly JwtSecurityTokenHandler _handler = new() { MapInboundClaims = false };
    private readonly ILogger<JwtTokenHandler> _logger;

    /// <summary>Initializes a new instance of <see cref="JwtTokenHandler"/>.</summary>
    public JwtTokenHandler(ILogger<JwtTokenHandler> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public string WriteToken(JwtSecurityToken jwt)
    {
        ArgumentNullException.ThrowIfNull(jwt);
        return _handler.WriteToken(jwt);
    }

    /// <inheritdoc />
    public ClaimsPrincipal? ValidateToken(string token, TokenValidationParameters validationParameters)
    {
        try
        {
            var principal = _handler.ValidateToken(token, validationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !string.Equals(
                    jwtSecurityToken.Header.Alg,
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.Ordinal))
            {
                _logger.LogWarning("Rejected JWT with unexpected signing algorithm.");
                return null;
            }

            return principal;
        }
        catch (SecurityTokenException ex)
        {
            _logger.LogWarning(ex, "JWT validation failed.");
            return null;
        }
    }
}
