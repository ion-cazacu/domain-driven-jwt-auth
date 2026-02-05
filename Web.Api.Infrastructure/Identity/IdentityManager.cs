using Microsoft.AspNetCore.Identity;
using Web.Api.Core.Domain.Identity;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.GatewayResponses.Repositories;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Interfaces.Services;

namespace Web.Api.Infrastructure.Identity;

public sealed class IdentityManager : IIdentityManager
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly IIdentityRepository _identityRepository;

    public IdentityManager(UserManager<AppUser> userManager,
                           SignInManager<AppUser> signInManager,
                           IIdentityRepository identityRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _identityRepository = identityRepository;
    }

    public static void ConfigureIdentityOptions(IdentityOptions options)
    {
        // User settings
        options.User.RequireUniqueEmail = true;

        // SignIn settings
        // options.SignIn.RequireConfirmedEmail = true;

        // Password settings
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;

        // Lockout settings
        // options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    }

    public async Task<UserCreateResponse> CreateUserAsync(string email, string password, IEnumerable<string> roles)
    {
        var appUser = new AppUser { Email = email, UserName = email };

        var createUserResult = await _userManager.CreateAsync(appUser, password);

        if (!createUserResult.Succeeded)
        {
            return new UserCreateResponse(appUser.Id, null, false,
                createUserResult.Errors.Select(e => new Error(e.Code, e.Description)));
        }

        var addRolesResult = await _userManager.AddToRolesAsync(appUser, roles);
        
        if (!addRolesResult.Succeeded)
        {
            return new UserCreateResponse(appUser.Id, null, false,
                addRolesResult.Errors.Select(e => new Error(e.Code, e.Description)));
        }

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(appUser);

        return new UserCreateResponse(appUser.Id, resetToken, true);
    }

    public async Task<UserValidateCredentialsResponse> ValidateUserCredentialsAsync(string email, string password)
    {
        var user = await _identityRepository.FindByEmailAsync(email);

        if (user == null)
        {
            return new UserValidateCredentialsResponse(false,
                new[] { new Error("auth_fail", "Invalid email or password.") });
        }

        // required if using SignInManager's features like TwoFactor
        //if (!await _signInManager.CanSignInAsync(user))
        //{
        //    return new UserValidateCredentialsResponse(false,
        //        new[] { new Error("auth_disabled", "User account is disabled.") });
        //}

        if (_userManager.SupportsUserLockout && await _userManager.IsLockedOutAsync(user))
        {
            return new UserValidateCredentialsResponse(false,
                new[] { new Error("auth_locked", "User account is locked.") });
        }

        var checkPassworkResult = await _signInManager.CheckPasswordSignInAsync(user, password, false);

        if (!checkPassworkResult.Succeeded)
        {
            return new UserValidateCredentialsResponse(false,
                new[] { new Error("auth_fail", "Invalid email or password.") });
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new UserValidateCredentialsResponse(user, roles, true);
    }

    public async Task<UserUpdateRefreshTokenResponse> UpdateUserRefreshTokenAsync(AppUser user, string newRefreshToken, string? oldRefreshToken)
    {
        if (!string.IsNullOrEmpty(oldRefreshToken))
        {
            user.RemoveRefreshTokens(oldRefreshToken);
        }

        user.AddRefreshToken(newRefreshToken, "");
        
        var updateUserResult = await _userManager.UpdateAsync(user);

        if (!updateUserResult.Succeeded)
        {
            return new UserUpdateRefreshTokenResponse(false,
                updateUserResult.Errors.Select(e => new Error(e.Code, e.Description)));
        }

        return new UserUpdateRefreshTokenResponse(true);
    }

    public async Task<UserClearRefreshTokensResponse> RemoveUserRefreshTokensAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return new UserClearRefreshTokensResponse(false,
                new[] { new Error("user_not_found", "User not found.") });
        }

        user.RemoveRefreshTokens();

        var updateUserResult = await _userManager.UpdateAsync(user);

        if (!updateUserResult.Succeeded)
        {
            return new UserClearRefreshTokensResponse(false,
                updateUserResult.Errors.Select(e => new Error(e.Code, e.Description)));
        }

        return new UserClearRefreshTokensResponse(true);
    }

    public async Task<UserValidateRefreshTokenResponse> ValidateUserRefreshTokenAsync(string userId, string refreshToken)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null || !user.HasValidRefreshToken(refreshToken))
        {
            return new UserValidateRefreshTokenResponse(false,
                new[] { new Error("user_not_found", "User not found.") });
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new UserValidateRefreshTokenResponse(user, roles, true);
    }
}
