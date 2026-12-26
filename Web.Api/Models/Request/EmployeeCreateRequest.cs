using System.ComponentModel.DataAnnotations;
using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Models.Request;

/// <summary>
/// Request payload for creating a new employee and linked identity user account.
/// </summary>
public sealed class EmployeeCreateRequest
{
    /// <summary>Employee first name.</summary>
    [Required(AllowEmptyStrings = false), MaxLength(PersonName.FirstNameMaxLength)]
    public required string FirstName { get; init; }

    /// <summary>Employee last name.</summary>
    [Required(AllowEmptyStrings = false), MaxLength(PersonName.LastNameMaxLength)]
    public required string LastName { get; init; }

    /// <summary>Unique email address for the identity account.</summary>
    [Required, EmailAddress]
    public required string Email { get; init; }

    /// <summary>Initial password meeting the configured Identity password policy.</summary>
    [Required]
    public required string Password { get; init; }

    /// <summary>One or more existing role names to assign to the user.</summary>
    [Required, MinLength(1)]
    public required IReadOnlyCollection<string> Roles { get; init; }
}
