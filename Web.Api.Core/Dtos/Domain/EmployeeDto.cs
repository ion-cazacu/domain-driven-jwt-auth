using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Core.Dtos.Domain;

/// <summary>
/// Read model representing an employee combined with their identity contact details.
/// </summary>
/// <param name="EmployeeId">Strongly-typed employee identifier.</param>
/// <param name="FirstName">Employee first name.</param>
/// <param name="LastName">Employee last name.</param>
/// <param name="Email">Employee email address.</param>
/// <param name="UserName">Employee identity username.</param>
public sealed record EmployeeDto(
    EmployeeId EmployeeId,
    string FirstName,
    string LastName,
    string Email,
    string UserName);
