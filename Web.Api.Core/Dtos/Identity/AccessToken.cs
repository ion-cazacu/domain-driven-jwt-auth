namespace Web.Api.Core.Dtos.Identity;

public sealed class AccessToken
{
    public string Token { get; set; }
    public int ExpiresIn { get; set; }

    public AccessToken(string token, int expiresIn)
    {
        Token = token;
        ExpiresIn = expiresIn;
    }
}
