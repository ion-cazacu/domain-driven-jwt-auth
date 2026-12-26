namespace Web.Api.Core.Dtos.UseCaseRequest;

/// <summary>
/// Input command for authenticating a user with email and password credentials.
/// </summary>
/// <param name="Email">User email address.</param>
/// <param name="Password">Plaintext password.</param>
/// <param name="RemoteIpAddress">Caller IP address recorded on the issued refresh token.</param>
public sealed record AuthSignInRequest(string Email, string Password, string? RemoteIpAddress);
