using Web.Api.Core.Domain.Identity;

namespace Web.Api.Core.Domain.Entities;

public class Employee : BaseEntity
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public virtual AppUser User { get; set; }
    
    protected Employee() { }

    public Employee(Guid userId, string firstName, string lastName)
    {
        UserId = userId;
        FirstName = firstName;
        LastName = lastName;
    }
}
