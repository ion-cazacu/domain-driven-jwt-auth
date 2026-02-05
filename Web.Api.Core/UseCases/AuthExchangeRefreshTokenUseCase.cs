using Web.Api.Core.Constants;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

public sealed class AuthExchangeRefreshTokenUseCase : IAuthExchangeRefreshTokenUseCase
{
    private readonly IJwtTokenValidator _jwtTokenValidator;
    private readonly IIdentityManager _identityManager;
    private readonly IJwtFactory _jwtFactory;
    private readonly ITokenFactory _tokenFactory;

    public AuthExchangeRefreshTokenUseCase(IJwtTokenValidator jwtTokenValidator,
                                           IIdentityManager identityManager,
                                           IJwtFactory jwtFactory,
                                           ITokenFactory tokenFactory)
    {
        _jwtTokenValidator = jwtTokenValidator;
        _identityManager = identityManager;
        _jwtFactory = jwtFactory;
        _tokenFactory = tokenFactory;
    }

    public async Task<bool> Handle(AuthExchangeRefreshTokenRequest message, IOutputPort<AuthExchangeRefreshTokenResponse> outputPort)
    {
        var claimPrincipal = _jwtTokenValidator.GetPrincipalFromToken(message.AccessToken, message.SigningKey);

        if (claimPrincipal == null)
        {
            outputPort.Handle(new AuthExchangeRefreshTokenResponse([], false, "Invalid Token"));
            return false;
        }

        var userId = claimPrincipal.Claims.First(c => c.Type == IdentityConstants.Claims.UserId);

        var validateResult = await _identityManager.ValidateUserRefreshTokenAsync(userId.Value, message.RefreshToken);

        if (!validateResult.Success)
        {
            outputPort.Handle(new AuthExchangeRefreshTokenResponse(validateResult.Errors));
            return false;
        }

        var jwtToken = await _jwtFactory.GenerateEncodedToken(validateResult.User, validateResult.Roles);
        
        var newRefreshToken = _tokenFactory.GenerateToken();

        var updateResult = await _identityManager.UpdateUserRefreshTokenAsync(
            validateResult.User,
            newRefreshToken,
            message.RefreshToken
        );

        if (!updateResult.Success)
        {
            outputPort.Handle(new AuthExchangeRefreshTokenResponse(updateResult.Errors));
            return false;
        }
        
        outputPort.Handle(new AuthExchangeRefreshTokenResponse(jwtToken, newRefreshToken, true));
        return true;
    }
}
