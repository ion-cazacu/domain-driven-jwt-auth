using Web.Api.Core.Dtos.Identity;

namespace Web.Api.Core.Interfaces.Services;

public interface IJwtFactory
{
    Task<AccessToken> GenerateEncodedToken(UserDto user);
}
