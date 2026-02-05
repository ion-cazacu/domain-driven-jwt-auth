using Web.Api.Core.Domain.Identity;

namespace Web.Api.Core.Dtos.GatewayResponses.Repositories;

public sealed class UserValidateRefreshTokenResponse : BaseGatewayResponse
{
    public AppUser User { get; }
    public IList<string> Roles { get; }

    public UserValidateRefreshTokenResponse(bool success = false, IEnumerable<Error> errors = null)
        : base(success, errors)
    {
    }

    public UserValidateRefreshTokenResponse(AppUser user, IList<string> roles, bool success = false, IEnumerable<Error> errors = null)
        : base(success, errors)
    {
        User = user;
        Roles = roles;
    }
}
