using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Dtos.UseCaseRequest;

namespace Web.Api.Core.Interfaces.UseCases;

/// <summary>Handles user credential sign-in and token issuance.</summary>
public interface IAuthSignInUseCase
{
    /// <summary>Authenticates credentials and returns an access/refresh token pair.</summary>
    Task<Result<AuthDto>> ExecuteAsync(AuthSignInRequest request, CancellationToken cancellationToken = default);
}
