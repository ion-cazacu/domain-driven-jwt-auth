using Web.Api.Core.Dtos.Identity;

namespace Web.Api.Models.Response;

public class AuthSignInResponse
{
    public AccessToken AccessToken { get; }
    public string RefreshToken { get; }
    // public User User { get; }

    public AuthSignInResponse(AccessToken accessToken, string refreshToken) // User user
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        // User = user;
    }
}
