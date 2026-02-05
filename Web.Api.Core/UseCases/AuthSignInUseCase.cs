using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

public sealed class AuthSignInUseCase : IAuthSignInUseCase
{
    private readonly IIdentityManager _identityManager;
    private readonly IJwtFactory _jwtFactory;
    private readonly ITokenFactory _tokenFactory;

    public AuthSignInUseCase(IIdentityManager identityManager, IJwtFactory jwtFactory, ITokenFactory tokenFactory)
    {
        _identityManager = identityManager;
        _jwtFactory = jwtFactory;
        _tokenFactory = tokenFactory;
    }

    public async Task<bool> Handle(AuthSignInRequest message, IOutputPort<AuthSignInResponse> outputPort)
    {
        var validateResult = await _identityManager.ValidateUserCredentialsAsync(message.Email, message.Password);

        if (!validateResult.Success)
        {
            outputPort.Handle(new AuthSignInResponse(validateResult.Errors));
            return false;
        }

        var accessToken = await _jwtFactory.GenerateEncodedToken(validateResult.User, validateResult.Roles);
        var refreshToken = _tokenFactory.GenerateToken();

        var updateResult = await _identityManager.UpdateUserRefreshTokenAsync(validateResult.User, refreshToken, null);

        if (!updateResult.Success)
        {
            outputPort.Handle(new AuthSignInResponse(updateResult.Errors));
            return false;
        }

        outputPort.Handle(new AuthSignInResponse(accessToken, refreshToken, true));
        return true;
    }
}
