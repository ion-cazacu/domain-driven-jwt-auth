using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

/// <summary>
/// Revokes an active refresh token family during sign-out.
/// </summary>
public sealed class AuthRevokeRefreshTokenUseCase : IAuthRevokeRefreshTokenUseCase
{
    private readonly IIdentityManager _identityManager;

    /// <summary>Initializes a new instance of <see cref="AuthRevokeRefreshTokenUseCase"/>.</summary>
    public AuthRevokeRefreshTokenUseCase(IIdentityManager identityManager)
    {
        _identityManager = identityManager;
    }

    /// <inheritdoc />
    public async Task<Result> ExecuteAsync(
        AuthRevokeRefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Error.Validation("auth.refresh_token_missing", "Refresh token is required.");
        }

        return await _identityManager.RevokeRefreshTokenAsync(
            request.RefreshToken,
            request.RemoteIpAddress,
            cancellationToken);
    }
}
