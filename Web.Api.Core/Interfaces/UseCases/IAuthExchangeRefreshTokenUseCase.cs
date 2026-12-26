using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Dtos.UseCaseRequest;

namespace Web.Api.Core.Interfaces.UseCases;

/// <summary>Handles refresh token rotation and reuse detection.</summary>
public interface IAuthExchangeRefreshTokenUseCase
{
    /// <summary>Exchanges a valid refresh token for a newly issued access/refresh token pair.</summary>
    Task<Result<AuthDto>> ExecuteAsync(AuthExchangeRefreshTokenRequest request, CancellationToken cancellationToken = default);
}
