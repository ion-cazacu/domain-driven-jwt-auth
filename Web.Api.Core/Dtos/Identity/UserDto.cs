using System.Security.Claims;

namespace Web.Api.Core.Dtos.Identity;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public IList<Claim> UserClaims { get; set; } = [];
    public IList<Claim> RoleClaims { get; set; } = [];
};
