using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

public sealed class AuthSignInUseCase : IAuthSignInUseCase
{
    private readonly IIdentityManager _identityManager;

    public AuthSignInUseCase(IIdentityManager identityManager)
    {
        _identityManager = identityManager;
    }

    public async Task<bool> Handle(AuthSignInRequest message, IOutputPort<AuthSignInResponse> outputPort)
    {
        var signInResult = await _identityManager.SignInAsync(message.Email, message.Password);
        if (signInResult.IsFailure)
        {
            outputPort.Handle(new AuthSignInResponse(new[] { signInResult.Error }));
            return false;
        }

        // get employeeId

        outputPort.Handle(new AuthSignInResponse(signInResult.Value.AccessToken, signInResult.Value.RefreshToken, true));
        return true;
    }
}
