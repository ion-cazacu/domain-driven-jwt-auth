namespace Web.Api.Core.Dtos.Identity;

/// <summary>
/// Authentication token pair returned by sign-in and refresh operations.
/// </summary>
/// <param name="AccessToken">Short-lived signed JWT access token.</param>
/// <param name="RefreshToken">Opaque Base64Url refresh token (raw value, hashed at rest).</param>
/// <param name="RefreshTokenExpiresAtUtc">UTC expiration timestamp of the refresh token.</param>
public sealed record AuthDto(
    AccessToken AccessToken,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc);
