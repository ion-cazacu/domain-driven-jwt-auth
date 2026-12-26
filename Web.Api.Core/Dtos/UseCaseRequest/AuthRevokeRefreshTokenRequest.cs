namespace Web.Api.Core.Dtos.UseCaseRequest;

/// <summary>
/// Input command for revoking an active refresh token family (sign-out).
/// </summary>
/// <param name="RefreshToken">Opaque refresh token to revoke.</param>
/// <param name="RemoteIpAddress">Caller IP address recorded on revocation.</param>
public sealed record AuthRevokeRefreshTokenRequest(string RefreshToken, string? RemoteIpAddress);
