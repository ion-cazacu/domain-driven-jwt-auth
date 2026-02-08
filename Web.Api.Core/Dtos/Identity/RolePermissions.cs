namespace Web.Api.Core.Dtos.Identity;

public class RolePermissions
{
    public string Name { get; set; }
    public List<string> Permissions { get; set; } = [];
}
