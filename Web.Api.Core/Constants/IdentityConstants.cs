using System.Security.Claims;

namespace Web.Api.Core.Constants;

public static class IdentityConstants
{
    public const string PermissionClaimType = "permission";

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Hr = "Hr";
    }

    public static class Permissions
    {
        public static class Employee
        {
            public const string View = "Permissions.Employees.View";
            public const string Create = "Permissions.Employees.Create";
            public const string Edit = "Permissions.Employees.Edit";
            public const string Delete = "Permissions.Employees.Delete";
        }

        public static class Hr
        {
            public const string View = "Permissions.Some.View";
        }
    }

    public static class Claims
    {
        public const string UserId = "user_id";
        public const string EmployeeId = "employee_id";
        public const string Role = ClaimTypes.Role;
    }
}
