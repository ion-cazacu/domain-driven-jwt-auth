using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Dtos.UseCaseResponse;

namespace Web.Api.Core.Interfaces.UseCases;

public interface IAuthExchangeRefreshTokenUseCase : IUseCaseRequestHandler<AuthExchangeRefreshTokenRequest, AuthExchangeRefreshTokenResponse>;
