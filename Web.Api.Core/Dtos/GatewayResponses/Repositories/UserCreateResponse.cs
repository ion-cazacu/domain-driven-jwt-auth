namespace Web.Api.Core.Dtos.GatewayResponses.Repositories;

public sealed class UserCreateResponse : BaseGatewayResponse
{
    public Guid UserId { get; }
    public string? ResetToken { get; }

    public UserCreateResponse(Guid userId, string? resetToken, bool success = false, IEnumerable<Error> errors = null)
        : base(success, errors)
    {
        UserId = userId;
        ResetToken = resetToken;
    }
}
