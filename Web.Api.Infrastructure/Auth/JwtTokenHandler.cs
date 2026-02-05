using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Web.Api.Infrastructure.Interfaces;

namespace Web.Api.Infrastructure.Auth;

public sealed class JwtTokenHandler : IJwtTokenHandler
{
    private readonly JwtSecurityTokenHandler _jwtSecurityTokenHandler;
    private readonly ILogger<JwtTokenHandler> _logger;

    public JwtTokenHandler(ILogger<JwtTokenHandler> logger)
    {
        _jwtSecurityTokenHandler ??= new JwtSecurityTokenHandler();
        _logger = logger;
    }

    public string WriteToken(JwtSecurityToken jwt)
    {
        return _jwtSecurityTokenHandler.WriteToken(jwt);
    }

    public ClaimsPrincipal? ValidateToken(string token, TokenValidationParameters tokenValidationParameters)
    {
        try
        {
            var principal = _jwtSecurityTokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
                    StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");
            }

            return principal;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Token validation failed: {ex.Message}");
            return null;
        }
    }
}
