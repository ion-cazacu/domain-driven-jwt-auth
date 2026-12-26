namespace Web.Api.Core.Constants;

/// <summary>
/// Canonical identity role names, claim types, and permission policy identifiers shared across layers.
/// </summary>
public static class IdentityConstants
{
    /// <summary>
    /// Claim type used to carry permission identifiers in issued JWTs and role claims.
    /// </summary>
    public const string PermissionClaimType = "permission";

    /// <summary>
    /// Prefix used by all dynamic permission authorization policies.
    /// </summary>
    public const string PermissionPrefix = "Permissions.";

    /// <summary>
    /// Built-in application role names.
    /// </summary>
    public static class Roles
    {
        /// <summary>Administrator role with full employee management permissions.</summary>
        public const string Admin = "Admin";

        /// <summary>Human Resources role with read access to employee records.</summary>
        public const string Hr = "Hr";
    }

    /// <summary>
    /// Permission identifiers used both in role seeding and authorization policies.
    /// </summary>
    public static class Permissions
    {
        /// <summary>Permissions governing the employee domain.</summary>
        public static class Employees
        {
            /// <summary>Allows viewing employee records.</summary>
            public const string View = "Permissions.Employees.View";

            /// <summary>Allows creating new employee records and linked user accounts.</summary>
            public const string Create = "Permissions.Employees.Create";

            /// <summary>Allows updating existing employee records.</summary>
            public const string Edit = "Permissions.Employees.Edit";

            /// <summary>Allows deleting employee records.</summary>
            public const string Delete = "Permissions.Employees.Delete";
        }
    }

    /// <summary>
    /// Custom JWT claim type names issued by this service.
    /// </summary>
    public static class Claims
    {
        /// <summary>The authenticated identity user identifier (GUID).</summary>
        public const string UserId = "user_id";

        /// <summary>The linked employee aggregate identifier (GUID).</summary>
        public const string EmployeeId = "employee_id";

        /// <summary>Role claim type emitted into JWTs.</summary>
        public const string Role = "role";
    }
}
