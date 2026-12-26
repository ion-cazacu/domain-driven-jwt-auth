using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Web.Api.Infrastructure.Auth;

/// <summary>
/// Centralizes symmetric key creation and JWT validation parameters so encoding and rules never diverge.
/// </summary>
internal static class JwtKeyProvider
{
    public static SymmetricSecurityKey CreateSigningKey(string secretKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(secretKey);
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
    }

    public static TokenValidationParameters CreateValidationParameters(
        AuthOptions authOptions,
        JwtIssuerOptions jwtOptions)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = CreateSigningKey(authOptions.SecretKey),
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(authOptions.ClockSkewSeconds),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = Core.Constants.IdentityConstants.Claims.Role
        };
    }
}
