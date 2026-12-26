namespace Web.Api.Core.Dtos.Identity;

/// <summary>
/// Encoded JWT access token and its lifetime in seconds.
/// </summary>
/// <param name="Token">Signed compact JWT string.</param>
/// <param name="ExpiresIn">Token lifetime in seconds.</param>
public sealed record AccessToken(string Token, int ExpiresIn);
