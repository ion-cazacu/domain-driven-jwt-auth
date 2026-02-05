using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;

namespace Web.Api.Core.Dtos.UseCaseRequest;

public class AuthSignInRequest : IUseCaseRequest<AuthSignInResponse>
{
    public string Email { get; }
    public string Password { get; }
    public string RemoteIpAddress { get; }

    public AuthSignInRequest(string email, string password, string remoteIpAddress)
    {
        Email = email;
        Password = password;
        RemoteIpAddress = remoteIpAddress;
    }
}
