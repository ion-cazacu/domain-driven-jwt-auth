using System.Net;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Serialization;

namespace Web.Api.Presenters;

public sealed class AuthExchangeRefreshTokenPresenter : IOutputPort<AuthExchangeRefreshTokenResponse>
{
    public JsonContentResult ContentResult { get; }
    public AuthExchangeRefreshTokenResponse AuthExchangeRefreshTokenResponse { get; private set; }

    public AuthExchangeRefreshTokenPresenter()
    {
        ContentResult = new JsonContentResult();
    }

    public void Handle(AuthExchangeRefreshTokenResponse response)
    {
        AuthExchangeRefreshTokenResponse = response;
        ContentResult.StatusCode = (int)(response.Success ? HttpStatusCode.OK : HttpStatusCode.Unauthorized);
        ContentResult.Content = response.Success
            ? JsonSerializer.SerializeObject(
                new Models.Response.ExchangeRefreshTokenResponse(response.AccessToken, response.RefreshToken))
            : JsonSerializer.SerializeObject(response.Message);
    }
}
