using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

/// <summary>
/// Authenticates a user by email and password and issues an access/refresh token pair.
/// </summary>
public sealed class AuthSignInUseCase : IAuthSignInUseCase
{
    private readonly IIdentityManager _identityManager;

    /// <summary>Initializes a new instance of <see cref="AuthSignInUseCase"/>.</summary>
    public AuthSignInUseCase(IIdentityManager identityManager)
    {
        _identityManager = identityManager;
    }

    /// <inheritdoc />
    public async Task<Result<AuthDto>> ExecuteAsync(
        AuthSignInRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Error.Validation("auth.credentials_required", "Email and password are required.");
        }

        return await _identityManager.SignInAsync(
            request.Email.Trim(),
            request.Password,
            request.RemoteIpAddress,
            cancellationToken);
    }
}
