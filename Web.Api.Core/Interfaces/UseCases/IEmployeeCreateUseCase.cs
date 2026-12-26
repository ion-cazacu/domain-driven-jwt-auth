using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.UseCaseRequest;

namespace Web.Api.Core.Interfaces.UseCases;

/// <summary>Handles creating a new employee aggregate and linked identity user.</summary>
public interface IEmployeeCreateUseCase
{
    /// <summary>Validates invariants and roles, creates the identity account and employee record, and assigns claims.</summary>
    Task<Result<EmployeeId>> ExecuteAsync(EmployeeCreateRequest request, CancellationToken cancellationToken = default);
}
