namespace Web.Api.Core.Dtos.UseCaseRequest;

/// <summary>
/// Input command for creating a new employee aggregate and its linked identity account.
/// </summary>
/// <param name="FirstName">Employee first name.</param>
/// <param name="LastName">Employee last name.</param>
/// <param name="Email">Unique email address used for the identity account.</param>
/// <param name="Password">Initial password validated against the configured identity policy.</param>
/// <param name="Roles">Role names to assign to the created user.</param>
public sealed record EmployeeCreateRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    IReadOnlyCollection<string> Roles);
