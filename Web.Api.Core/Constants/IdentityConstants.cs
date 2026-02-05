using System.Security.Claims;

namespace Web.Api.Core.Constants;

public static class IdentityConstants
{
    public static class Claims
    {
        public const string UserId = "user_id";
        public const string Email = ClaimTypes.Name;
        public const string EmployeeId = "employee_id";
        public const string Role = ClaimTypes.Role;
    }
}
