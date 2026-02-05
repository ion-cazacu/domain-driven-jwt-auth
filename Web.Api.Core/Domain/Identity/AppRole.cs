using Microsoft.AspNetCore.Identity;

namespace Web.Api.Core.Domain.Identity;

public class AppRole : IdentityRole<Guid>
{
    protected AppRole() : base() { }

    public AppRole(string roleName) : base(roleName) { }
}
