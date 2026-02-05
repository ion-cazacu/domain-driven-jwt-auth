using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;

namespace Web.Api.Core.Dtos.UseCaseRequest;

public class AuthExchangeRefreshTokenRequest : IUseCaseRequest<AuthExchangeRefreshTokenResponse>
{
    public string AccessToken { get; }
    public string RefreshToken { get; }
    public string SigningKey { get; }

    public AuthExchangeRefreshTokenRequest(string accessToken, string refreshToken, string signingKey)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        SigningKey = signingKey;
    }
}
