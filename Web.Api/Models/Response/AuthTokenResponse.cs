namespace Web.Api.Models.Response;

/// <summary>
/// Access token response payload returned after sign-in or refresh rotation.
/// </summary>
/// <param name="AccessToken">Signed compact JWT access token.</param>
/// <param name="ExpiresIn">Access token lifetime in seconds.</param>
/// <param name="RefreshToken">
/// Refresh token returned only when <c>AuthOptions:EnableRefreshTokenInBody</c> is enabled;
/// otherwise omitted because the token is delivered via HttpOnly cookie.
/// </param>
public sealed record AuthTokenResponse(
    string AccessToken,
    int ExpiresIn,
    string? RefreshToken = null);
