using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Principal;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Infrastructure.Interfaces;

namespace Web.Api.Infrastructure.Auth;

public sealed class JwtFactory : IJwtFactory
{
    private readonly IJwtTokenHandler _jwtTokenHandler;
    private readonly JwtIssuerOptions _jwtOptions;

    public JwtFactory(IJwtTokenHandler jwtTokenHandler, IOptions<JwtIssuerOptions> jwtOptions)
    {
        _jwtTokenHandler = jwtTokenHandler;
        _jwtOptions = jwtOptions.Value;
        ThrowIfInvalidOptions(_jwtOptions);
    }

    public async Task<AccessToken> GenerateEncodedToken(UserDto user)
    {
        var claimsIdentity = GenerateClaimsIdentity(user);

        var claims = claimsIdentity.Claims.Concat([
            new(JwtRegisteredClaimNames.Sub, user.Email),
            new(JwtRegisteredClaimNames.Jti, await _jwtOptions.JtiGenerator()),
            new(JwtRegisteredClaimNames.Iat, ToUnixEpochDate(_jwtOptions.IssuedAt).ToString(), ClaimValueTypes.Integer64)
        ]);

        var jwt = new JwtSecurityToken(
            _jwtOptions.Issuer,
            _jwtOptions.Audience,
            claims,
            _jwtOptions.NotBefore,
            _jwtOptions.Expiration,
            _jwtOptions.SigningCredentials
        );

        return new AccessToken(_jwtTokenHandler.WriteToken(jwt), (int)_jwtOptions.ValidFor.TotalSeconds);
    }

    private static void ThrowIfInvalidOptions(JwtIssuerOptions jwtOptions)
    {
        ArgumentNullException.ThrowIfNull(jwtOptions);

        if (jwtOptions.ValidFor <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(JwtIssuerOptions.ValidFor), "Must be a positive TimeSpan.");
        }

        ArgumentNullException.ThrowIfNull(jwtOptions.SigningCredentials);
        ArgumentNullException.ThrowIfNull(jwtOptions.JtiGenerator);
    }

    private static ClaimsIdentity GenerateClaimsIdentity(UserDto user)
    {
        var claims = user.UserClaims;

        foreach (var roleClaim in user.RoleClaims)
        {
            claims.Add(new(roleClaim.Type, roleClaim.Value));
        }

        return new ClaimsIdentity(new GenericIdentity(user.Email, "Token"), claims);
    }

    private static long ToUnixEpochDate(DateTime dateTime)
    {
        return (long)Math
            .Round((dateTime.ToUniversalTime() - new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero)).TotalSeconds);
    }
}
