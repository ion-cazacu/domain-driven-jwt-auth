using Web.Api.Core.Dtos;

namespace Web.Api.Core.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for an <see cref="Entities.Employee"/> aggregate, backed by UUID v7.
/// </summary>
/// <param name="Value">Underlying GUID value.</param>
public readonly record struct EmployeeId(Guid Value)
{
    /// <summary>
    /// Represents an empty (uninitialized) employee identifier.
    /// </summary>
    public static readonly EmployeeId Empty = new(Guid.Empty);

    /// <summary>
    /// Gets a value indicating whether this identifier is empty.
    /// </summary>
    public bool IsEmpty => Value == Guid.Empty;

    /// <summary>
    /// Creates a new time-ordered <see cref="EmployeeId"/> using <see cref="Guid.CreateVersion7()"/>.
    /// </summary>
    public static EmployeeId New() => new(Guid.CreateVersion7());

    /// <summary>
    /// Attempts to parse a string representation into an <see cref="EmployeeId"/>.
    /// </summary>
    public static Result<EmployeeId> Parse(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Guid.TryParse(value, out var guid) || guid == Guid.Empty)
        {
            return Error.Validation("employee.invalid_id", "A valid non-empty employee identifier is required.");
        }

        return new EmployeeId(guid);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}
