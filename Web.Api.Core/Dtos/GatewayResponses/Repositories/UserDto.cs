namespace Web.Api.Core.Dtos.GatewayResponses.Repositories;

public sealed class UserDto
{
    public string? Email { get; }
    public Guid Id { get; }
    public Guid? EmployeeId { get; }
    public IEnumerable<string> Roles { get; }

    public UserDto(string? email, Guid id, Guid? employeeId, IEnumerable<string> roles)
    {
        Email = email;
        Id = id;
        EmployeeId = employeeId;
        Roles = roles;
    }
}
