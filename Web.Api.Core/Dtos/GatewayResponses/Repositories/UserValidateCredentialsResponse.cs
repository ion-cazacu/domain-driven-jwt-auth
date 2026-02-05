using Web.Api.Core.Domain.Identity;

namespace Web.Api.Core.Dtos.GatewayResponses.Repositories;

public sealed class UserValidateCredentialsResponse : BaseGatewayResponse
{
    public AppUser User { get; }
    public IList<string> Roles { get; }

    public UserValidateCredentialsResponse(bool success = false, IEnumerable<Error> errors = null)
        : base(success, errors)
    {
    }

    public UserValidateCredentialsResponse(AppUser user, IList<string> roles, bool success = false, IEnumerable<Error> errors = null)
        : base(success, errors)
    {
        User = user;
        Roles = roles;
    }
}
