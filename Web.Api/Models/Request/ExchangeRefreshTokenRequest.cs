using System.ComponentModel.DataAnnotations;

namespace Web.Api.Models.Request;

public class ExchangeRefreshTokenRequest
{
    [Required] public required string AccessToken { get; set; }
    // public string RefreshToken { get; set; }
}
