using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Web.Api.Core.Constants;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Infrastructure.Interfaces;

namespace Web.Api.Infrastructure.Auth;

/// <summary>
/// Issues HS256-signed JWT access tokens with deterministic <see cref="TimeProvider"/> timestamps.
/// </summary>
public sealed class JwtFactory : IJwtFactory
{
    private readonly IJwtTokenHandler _jwtTokenHandler;
    private readonly JwtIssuerOptions _jwtOptions;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initializes a new instance of <see cref="JwtFactory"/>.</summary>
    public JwtFactory(
        IJwtTokenHandler jwtTokenHandler,
        IOptions<JwtIssuerOptions> jwtOptions,
        TimeProvider timeProvider)
    {
        _jwtTokenHandler = jwtTokenHandler;
        _jwtOptions = jwtOptions.Value;
        _timeProvider = timeProvider;
        ThrowIfInvalidOptions(_jwtOptions);
    }

    /// <inheritdoc />
    public AccessToken GenerateEncodedToken(
        Guid userId,
        string email,
        IReadOnlyCollection<Claim> userClaims,
        IReadOnlyCollection<string> roles,
        IReadOnlyCollection<string> permissions)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var now = _timeProvider.GetUtcNow();
        var expires = now.Add(_jwtOptions.ValidFor);

        var claims = new List<Claim>(userClaims.Count + roles.Count + permissions.Count + 4)
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64),
            new(IdentityConstants.Claims.UserId, userId.ToString())
        };

        // Copy user claims without mutating caller collection, avoiding duplicates of reserved claims
        foreach (var claim in userClaims)
        {
            if (claim.Type is JwtRegisteredClaimNames.Sub
                or JwtRegisteredClaimNames.Email
                or JwtRegisteredClaimNames.Jti
                or JwtRegisteredClaimNames.Iat
                or IdentityConstants.Claims.UserId
                or IdentityConstants.Claims.Role
                or IdentityConstants.PermissionClaimType)
            {
                continue;
            }

            claims.Add(new Claim(claim.Type, claim.Value));
        }

        foreach (var role in roles.Distinct(StringComparer.Ordinal))
        {
            claims.Add(new Claim(IdentityConstants.Claims.Role, role));
        }

        foreach (var permission in permissions.Distinct(StringComparer.Ordinal))
        {
            claims.Add(new Claim(IdentityConstants.PermissionClaimType, permission));
        }

        var jwt = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expires.UtcDateTime,
            signingCredentials: _jwtOptions.SigningCredentials);

        return new AccessToken(
            _jwtTokenHandler.WriteToken(jwt),
            (int)_jwtOptions.ValidFor.TotalSeconds);
    }

    private static void ThrowIfInvalidOptions(JwtIssuerOptions jwtOptions)
    {
        ArgumentNullException.ThrowIfNull(jwtOptions);
        ArgumentException.ThrowIfNullOrWhiteSpace(jwtOptions.Issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(jwtOptions.Audience);

        if (jwtOptions.ValidFor <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(jwtOptions), "Token lifetime must be positive.");
        }

        ArgumentNullException.ThrowIfNull(jwtOptions.SigningCredentials);
    }
}
