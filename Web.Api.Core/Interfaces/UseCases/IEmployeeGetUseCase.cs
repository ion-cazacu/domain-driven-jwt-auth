using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Domain;
using Web.Api.Core.Dtos.UseCaseRequest;

namespace Web.Api.Core.Interfaces.UseCases;

/// <summary>Handles retrieving a single employee read model.</summary>
public interface IEmployeeGetUseCase
{
    /// <summary>Loads an employee by identifier together with identity contact details.</summary>
    Task<Result<EmployeeDto>> ExecuteAsync(EmployeeGetRequest request, CancellationToken cancellationToken = default);
}
