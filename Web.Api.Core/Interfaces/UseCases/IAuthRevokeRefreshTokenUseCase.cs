using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.UseCaseRequest;

namespace Web.Api.Core.Interfaces.UseCases;

/// <summary>Handles sign-out by revoking a refresh token family.</summary>
public interface IAuthRevokeRefreshTokenUseCase
{
    /// <summary>Revokes the presented refresh token and its token family.</summary>
    Task<Result> ExecuteAsync(AuthRevokeRefreshTokenRequest request, CancellationToken cancellationToken = default);
}
