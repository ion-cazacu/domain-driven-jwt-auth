namespace Web.Api.Core.Dtos.Domain;

public class EmployeeDto
{
    public Guid EmployeeId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }

    public EmployeeDto(Guid employeeId, string firstName, string lastName, string email, string userName)
    {
        EmployeeId = employeeId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        UserName = userName;
    }
};
