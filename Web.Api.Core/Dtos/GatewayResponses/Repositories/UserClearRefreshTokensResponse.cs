namespace Web.Api.Core.Dtos.GatewayResponses.Repositories;

public sealed class UserClearRefreshTokensResponse : BaseGatewayResponse
{
    public UserClearRefreshTokensResponse(bool success = false, IEnumerable<Error> errors = null)
        : base(success, errors)
    {
    }
}
