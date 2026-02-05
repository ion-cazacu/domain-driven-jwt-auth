using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Dtos.UseCaseResponse;

namespace Web.Api.Core.Interfaces.UseCases;

public interface IAuthSignInUseCase : IUseCaseRequestHandler<AuthSignInRequest, AuthSignInResponse>;
