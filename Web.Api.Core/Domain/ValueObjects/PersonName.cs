using Web.Api.Core.Dtos;

namespace Web.Api.Core.Domain.ValueObjects;

/// <summary>
/// Value object representing an employee's validated first and last name.
/// </summary>
public sealed record PersonName
{
    /// <summary>Maximum allowed length for a first name.</summary>
    public const int FirstNameMaxLength = 100;

    /// <summary>Maximum allowed length for a last name.</summary>
    public const int LastNameMaxLength = 100;

    /// <summary>Gets the normalized first name.</summary>
    public string FirstName { get; }

    /// <summary>Gets the normalized last name.</summary>
    public string LastName { get; }

    /// <summary>Gets the formatted full name.</summary>
    public string FullName => $"{FirstName} {LastName}";

    private PersonName(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    /// <summary>
    /// Validates and constructs a <see cref="PersonName"/> value object.
    /// </summary>
    /// <param name="firstName">First name to validate and trim.</param>
    /// <param name="lastName">Last name to validate and trim.</param>
    public static Result<PersonName> Create(string? firstName, string? lastName)
    {
        var trimmedFirst = firstName?.Trim();
        var trimmedLast = lastName?.Trim();

        if (string.IsNullOrWhiteSpace(trimmedFirst))
        {
            return Error.Validation("employee.first_name_required", "First name is required.");
        }

        if (trimmedFirst.Length > FirstNameMaxLength)
        {
            return Error.Validation("employee.first_name_too_long", $"First name cannot exceed {FirstNameMaxLength} characters.");
        }

        if (string.IsNullOrWhiteSpace(trimmedLast))
        {
            return Error.Validation("employee.last_name_required", "Last name is required.");
        }

        if (trimmedLast.Length > LastNameMaxLength)
        {
            return Error.Validation("employee.last_name_too_long", $"Last name cannot exceed {LastNameMaxLength} characters.");
        }

        return new PersonName(trimmedFirst, trimmedLast);
    }

    /// <inheritdoc />
    public override string ToString() => FullName;
}
