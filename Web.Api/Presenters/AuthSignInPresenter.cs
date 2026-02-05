using System.Net;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Serialization;

namespace Web.Api.Presenters;

public sealed class AuthSignInPresenter : IOutputPort<AuthSignInResponse>
{
    public JsonContentResult ContentResult { get; }
    public AuthSignInResponse AuthSignResponse { get; private set; }

    public AuthSignInPresenter()
    {
        ContentResult = new JsonContentResult();
    }

    public void Handle(AuthSignInResponse response)
    {
        AuthSignResponse = response;
        ContentResult.StatusCode = (int)(response.Success ? HttpStatusCode.OK : HttpStatusCode.Unauthorized);
        ContentResult.Content = response.Success
            ? JsonSerializer.SerializeObject(
                new Models.Response.AuthSignInResponse(response.AccessToken, response.RefreshToken))
            : JsonSerializer.SerializeObject(response.Errors);
    }
}
