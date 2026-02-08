using System.Security.Claims;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;

namespace Web.Api.Core.Interfaces.Services;

public interface IIdentityManager
{
    Task<Result<Guid>> CreateUserAsync(string email, string password, IEnumerable<string> roles);
    Task<Result<bool>> AddUserClaimsAsync(string userId, IEnumerable<Claim> claims);
    Task<Result<UserDto>> GetUserByIdAsync(string userId);
    Task<Result<AuthDto>> SignInAsync(string email, string password);
    Task<Result<AuthDto>> ExchangeRefreshTokenAsync(string userId, string oldRefreshToken);
}
