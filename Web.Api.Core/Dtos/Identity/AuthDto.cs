namespace Web.Api.Core.Dtos.Identity;

public record AuthDto(AccessToken AccessToken, string RefreshToken);
