using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Interfaces;

namespace Web.Api.Core.Dtos.UseCaseResponse;

public class AuthSignInResponse : UseCaseResponseMessage
{
    public AccessToken AccessToken { get; }
    public string RefreshToken { get; }
    public IEnumerable<Error> Errors { get; }

    public AuthSignInResponse(IEnumerable<Error> errors, bool success = false, string message = null)
        : base(success, message)
    {
        Errors = errors;
    }

    public AuthSignInResponse(AccessToken accessToken, string refreshToken, bool success = false, string message = null)
        : base(success, message)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }
}
