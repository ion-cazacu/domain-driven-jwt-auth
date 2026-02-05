using Web.Api.Core.Domain.Identity;
using Web.Api.Core.Dtos.GatewayResponses.Repositories;

namespace Web.Api.Core.Interfaces.Services;

public interface IIdentityManager
{
    Task<UserCreateResponse> CreateUserAsync(string email, string password, IEnumerable<string> roles);
    Task<UserValidateCredentialsResponse> ValidateUserCredentialsAsync(string email, string password);
    Task<UserUpdateRefreshTokenResponse> UpdateUserRefreshTokenAsync(AppUser user, string newRefreshToken, string? oldRefreshToken);
    Task<UserClearRefreshTokensResponse> RemoveUserRefreshTokensAsync(string userId);
    Task<UserValidateRefreshTokenResponse> ValidateUserRefreshTokenAsync(string userId, string refreshToken);
}
