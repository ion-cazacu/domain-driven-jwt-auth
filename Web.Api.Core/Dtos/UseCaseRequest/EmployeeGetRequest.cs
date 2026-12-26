using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Core.Dtos.UseCaseRequest;

/// <summary>
/// Query for retrieving a single employee read model by identifier.
/// </summary>
/// <param name="EmployeeId">Strongly-typed employee identifier.</param>
public sealed record EmployeeGetRequest(EmployeeId EmployeeId);
