namespace Web.Api.Models.Request;

/// <summary>
/// Optional request body carrying a refresh token when dual-mode body transport is enabled.
/// </summary>
public sealed class RefreshTokenRequest
{
    /// <summary>Opaque refresh token (used only when <c>AuthOptions:EnableRefreshTokenInBody</c> is enabled).</summary>
    public string? RefreshToken { get; init; }
}
