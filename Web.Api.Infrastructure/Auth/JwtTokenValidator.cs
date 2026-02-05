using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Infrastructure.Interfaces;

namespace Web.Api.Infrastructure.Auth;

public sealed class JwtTokenValidator : IJwtTokenValidator
{
    private readonly IJwtTokenHandler _jwtTokenHandler;

    public JwtTokenValidator(IJwtTokenHandler jwtTokenHandler)
    {
        _jwtTokenHandler = jwtTokenHandler;
    }

    public static TokenValidationParameters GetTokenValidationParameters(AuthOptions authOptions, JwtIssuerOptions jwtIssuerOptions)
    {
        return new TokenValidationParameters
        {
            ClockSkew = TimeSpan.Zero,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(authOptions.Secretkey)),
            RequireExpirationTime = false,
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidAudience = jwtIssuerOptions.Audience,
            ValidIssuer = jwtIssuerOptions.Issuer,
        };
    }

    public ClaimsPrincipal? GetPrincipalFromToken(string token, string issuerSigningKey)
    {
        return _jwtTokenHandler.ValidateToken(token, new TokenValidationParameters()
        {
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(issuerSigningKey)),
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = false
        });
    }
}
