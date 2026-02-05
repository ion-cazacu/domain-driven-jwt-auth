using Web.Api.Core.Domain.Identity;
using Web.Api.Core.Dtos;

namespace Web.Api.Core.Interfaces.Services;

public interface IJwtFactory
{
    Task<AccessToken> GenerateEncodedToken(AppUser user, IList<string> roles);
}
