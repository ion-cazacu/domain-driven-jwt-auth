using System.ComponentModel.DataAnnotations;

namespace Web.Api.Models.Request;

public class AuthSignInRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }
    
    [Required]
    public required string Password { get; set; }
}
