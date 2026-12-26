using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

/// <summary>
/// Rotates a refresh token into a new access/refresh token pair via hashed token lookup.
/// </summary>
public sealed class AuthExchangeRefreshTokenUseCase : IAuthExchangeRefreshTokenUseCase
{
    private readonly IIdentityManager _identityManager;

    /// <summary>Initializes a new instance of <see cref="AuthExchangeRefreshTokenUseCase"/>.</summary>
    public AuthExchangeRefreshTokenUseCase(IIdentityManager identityManager)
    {
        _identityManager = identityManager;
    }

    /// <inheritdoc />
    public async Task<Result<AuthDto>> ExecuteAsync(
        AuthExchangeRefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Error.Unauthorized("auth.refresh_token_missing", "Refresh token is required.");
        }

        return await _identityManager.RefreshTokenAsync(
            request.RefreshToken,
            request.RemoteIpAddress,
            cancellationToken);
    }
}
