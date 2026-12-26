using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Models.Response;

/// <summary>
/// Response payload returned when a new employee aggregate is created.
/// </summary>
/// <param name="Id">Strongly-typed identifier of the created employee.</param>
public sealed record EmployeeCreatedResponse(EmployeeId Id);
