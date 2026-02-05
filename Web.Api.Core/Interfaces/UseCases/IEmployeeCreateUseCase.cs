using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Dtos.UseCaseRequest;

namespace Web.Api.Core.Interfaces.UseCases;

public interface IEmployeeCreateUseCase : IUseCaseRequestHandler<EmployeeCreateRequest, EmployeeCreateResponse>;
