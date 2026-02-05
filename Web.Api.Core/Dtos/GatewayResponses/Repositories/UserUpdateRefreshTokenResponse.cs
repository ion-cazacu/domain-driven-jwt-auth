namespace Web.Api.Core.Dtos.GatewayResponses.Repositories;

public sealed class UserUpdateRefreshTokenResponse : BaseGatewayResponse
{
    public UserUpdateRefreshTokenResponse(bool success = false, IEnumerable<Error> errors = null)
        : base(success, errors)
    {
    }
}
