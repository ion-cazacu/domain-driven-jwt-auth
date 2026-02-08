using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Interfaces.Services;

namespace Web.Api.Infrastructure.Identity;

public sealed class IdentityManager : IIdentityManager
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IMapper _mapper;
    private readonly IJwtFactory _jwtFactory;
    private readonly ITokenFactory _tokenFactory;

    public IdentityManager(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IMapper mapper, IJwtFactory jwtFactory, ITokenFactory tokenFactory)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _mapper = mapper;
        _jwtFactory = jwtFactory;
        _tokenFactory = tokenFactory;
    }

    public async Task<Result<Guid>> CreateUserAsync(string email, string password, IEnumerable<string> roles)
    {
        var user = new AppUser { Email = email, UserName = email };

        var userResult = await _userManager.CreateAsync(user, password);
        if (!userResult.Succeeded)
        {
            var error = userResult.Errors.First();
            return new Error(error.Code, error.Description);
        }

        var rolesResult = await _userManager.AddToRolesAsync(user, roles);
        if (!rolesResult.Succeeded)
        {
            var error = rolesResult.Errors.First();
            return new Error(error.Code, error.Description);
        }

        return user.Id;
    }

    public async Task<Result<bool>> AddUserClaimsAsync(string userId, IEnumerable<Claim> claims)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return new Error("user_not_found", "User not found.");

        var identityResult = await _userManager.AddClaimsAsync(user, claims);
        if (!identityResult.Succeeded)
        {
            var error = identityResult.Errors.First();
            return new Error(error.Code, error.Description);
        }

        return true;
    }

    public async Task<Result<UserDto>> GetUserByIdAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return new Error("user_not_found", "User not found.");

        var userDto = _mapper.Map<UserDto>(user);
        //userDto.UserClaims = await _userManager.GetRolesAsync(user);

        return userDto;
    }

    public async Task<Result<AuthDto>> SignInAsync(string email, string password)
    {
        var user = await _userManager.Users
            .Include(u => u.RefreshTokens)
            .SingleOrDefaultAsync(x => x.Email == email);

        if (user == null)
            return new Error("auth_failed", "Invalid credentials.");

        bool isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!isPasswordValid)
            return new Error("auth_failed", "Invalid credentials.");

        var userDto = _mapper.Map<UserDto>(user);
        userDto.UserClaims = await _userManager.GetClaimsAsync(user);
        userDto.RoleClaims = (await GetRoleClaimsAsync(user)).Value;

        // Generate access token and refresh token
        var accessToken = await _jwtFactory.GenerateEncodedToken(userDto);
        var refreshToken = _tokenFactory.GenerateToken();

        await UpdateRefreshTokenAsync(user, refreshToken, null);

        return new AuthDto(accessToken, refreshToken);
    }

    public async Task<Result<AuthDto>> ExchangeRefreshTokenAsync(string userId, string oldRefreshToken)
    {
        var user = await _userManager.Users
            .Include(u => u.RefreshTokens)
            .SingleOrDefaultAsync(x => x.Id == Guid.Parse(userId));

        if (user == null || !user.HasValidRefreshToken(oldRefreshToken))
        {
            return new Error("user_not_found", "User not found.");
        }

        var userDto = _mapper.Map<UserDto>(user);
        userDto.UserClaims = await _userManager.GetClaimsAsync(user);
        userDto.RoleClaims = (await GetRoleClaimsAsync(user)).Value;

        // Generate access token and refresh token
        var accessToken = await _jwtFactory.GenerateEncodedToken(userDto);
        var refreshToken = _tokenFactory.GenerateToken();

        await UpdateRefreshTokenAsync(user, refreshToken, oldRefreshToken);

        return new AuthDto(accessToken, refreshToken);
    }

    private async Task<Result<IList<Claim>>> GetRoleClaimsAsync(AppUser user)
    {
        var roleName = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
        if (roleName == null)
            return Array.Empty<Claim>();

        var role = await _roleManager.FindByNameAsync(roleName);
        if (role == null)
            return Array.Empty<Claim>();

        var claims = await _roleManager.GetClaimsAsync(role);

        return Result<IList<Claim>>.Success(claims);
    }

    private async Task<Result<bool>> UpdateRefreshTokenAsync(AppUser user, string refreshToken, string? oldRefreshToken)
    {
        user.RemoveRefreshTokens(oldRefreshToken);
        user.AddRefreshToken(refreshToken, "");
        
        var identityResult = await _userManager.UpdateAsync(user);
        if (!identityResult.Succeeded)
        {
            var error = identityResult.Errors.First();
            return new Error(error.Code, error.Description);
        }

        return true;
    }
}
