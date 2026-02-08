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

    public AuthExchangeRefreshTokenUseCase(IJwtTokenValidator jwtTokenValidator,
                                           IIdentityManager identityManager)
    {
        _jwtTokenValidator = jwtTokenValidator;
        _identityManager = identityManager;
    }

    public async Task<bool> Handle(AuthExchangeRefreshTokenRequest message, IOutputPort<AuthExchangeRefreshTokenResponse> outputPort)
    {
        var claimPrincipal = _jwtTokenValidator.GetPrincipalFromToken(message.AccessToken, message.SigningKey);
        if (claimPrincipal == null)
        {
            outputPort.Handle(new AuthExchangeRefreshTokenResponse([], false, "Invalid Token."));
            return false;
        }

        var userId = claimPrincipal.FindFirst(IdentityConstants.Claims.UserId);
        //var userId = claimPrincipal.Claims.First(c => c.Type == IdentityConstants.Claims.UserId);

        var result = await _identityManager.ExchangeRefreshTokenAsync(userId.Value, message.RefreshToken);
        if (result.IsFailure)
        {
            outputPort.Handle(new AuthExchangeRefreshTokenResponse(new[] { result.Error }));
            return false;
        }
        
        outputPort.Handle(new AuthExchangeRefreshTokenResponse(result.Value.AccessToken, result.Value.RefreshToken, true));
        return true;
    }
}
