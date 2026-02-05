using System.ComponentModel.DataAnnotations;

namespace Web.Api.Models.Request;

public class EmployeeCreateRequest
{
    [Required(AllowEmptyStrings = false)]
    public required string FirstName { get; set; }
    
    [Required(AllowEmptyStrings = false)]
    public required string LastName { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }

    [Required]
    public required IEnumerable<string> Roles { get; set; }
}
