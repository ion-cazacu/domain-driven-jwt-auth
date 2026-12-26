using Microsoft.AspNetCore.Http;

namespace Web.Api.Infrastructure.Auth;

/// <summary>
/// Non-secret refresh token transport options exposed to presentation controllers.
/// </summary>
public sealed class RefreshTokenTransportOptions
{
    /// <summary>Name of the HttpOnly cookie carrying the refresh token.</summary>
    public string RefreshTokenCookieName { get; set; } = "refreshToken";

    /// <summary>Cookie path restricting transmission to auth endpoints.</summary>
    public string RefreshTokenCookiePath { get; set; } = "/api/auth";

    /// <summary>SameSite policy applied to the refresh token cookie.</summary>
    public SameSiteMode CookieSameSite { get; set; } = SameSiteMode.Strict;

    /// <summary>Lifetime of issued refresh tokens in days.</summary>
    public int RefreshTokenDays { get; set; } = 7;

    /// <summary>
    /// When <see langword="true"/>, refresh tokens may also be sent and returned in JSON request/response bodies.
    /// </summary>
    public bool EnableRefreshTokenInBody { get; set; }
}
