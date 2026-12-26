namespace Web.Api.Core.Dtos.UseCaseRequest;

/// <summary>
/// Input command for rotating a refresh token into a new access/refresh token pair.
/// </summary>
/// <param name="RefreshToken">Opaque refresh token presented by the client.</param>
/// <param name="RemoteIpAddress">Caller IP address recorded on rotation/revocation.</param>
public sealed record AuthExchangeRefreshTokenRequest(string RefreshToken, string? RemoteIpAddress);
