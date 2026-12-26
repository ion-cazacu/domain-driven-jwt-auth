namespace Web.Api.Core.Dtos;

/// <summary>
/// Categorizes expected application and domain failures so transport layers can map them to status codes.
/// </summary>
public enum ErrorType
{
    /// <summary>Request or domain invariant validation failure (HTTP 400).</summary>
    Validation = 0,

    /// <summary>Authentication failed or credentials/tokens are invalid (HTTP 401).</summary>
    Unauthorized = 1,

    /// <summary>Caller is authenticated but lacks permission to perform the operation (HTTP 403).</summary>
    Forbidden = 2,

    /// <summary>Requested resource was not found (HTTP 404).</summary>
    NotFound = 3,

    /// <summary>Operation conflicts with existing state (HTTP 409).</summary>
    Conflict = 4,

    /// <summary>Unexpected internal failure (HTTP 500).</summary>
    Unexpected = 5
}

/// <summary>
/// Describes a typed, machine-readable domain or application error.
/// </summary>
/// <param name="Code">Stable machine-readable error code.</param>
/// <param name="Description">Human-readable description safe to expose to API consumers.</param>
/// <param name="Type">Error category used for transport-layer mapping.</param>
public sealed record Error(string Code, string Description, ErrorType Type = ErrorType.Validation)
{
    /// <summary>Sentinel representing the absence of an error.</summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Unexpected);

    /// <summary>Error returned when a null value is implicitly converted to a result.</summary>
    public static readonly Error NullValue = new("error.null_value", "Value cannot be null.", ErrorType.Validation);

    /// <summary>Creates a validation error (HTTP 400).</summary>
    public static Error Validation(string code, string description) => new(code, description, ErrorType.Validation);

    /// <summary>Creates an authentication/authorization-token error (HTTP 401).</summary>
    public static Error Unauthorized(string code, string description) => new(code, description, ErrorType.Unauthorized);

    /// <summary>Creates a permission-denied error (HTTP 403).</summary>
    public static Error Forbidden(string code, string description) => new(code, description, ErrorType.Forbidden);

    /// <summary>Creates a resource-not-found error (HTTP 404).</summary>
    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);

    /// <summary>Creates a state-conflict error (HTTP 409).</summary>
    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);

    /// <summary>Creates an unexpected error safe to expose to clients (HTTP 500).</summary>
    public static Error Unexpected(string code, string description) => new(code, description, ErrorType.Unexpected);
}
