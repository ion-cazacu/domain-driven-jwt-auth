using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;

namespace Web.Api.Core.Dtos.UseCaseRequest;

public class EmployeeCreateRequest : IUseCaseRequest<EmployeeCreateResponse>
{
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public string Password { get; }
    public IEnumerable<string> Roles { get; } = [];
    
    public EmployeeCreateRequest(string firstName, string lastName, string email, string password, IEnumerable<string> roles)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
        Roles = roles;
    }
}
