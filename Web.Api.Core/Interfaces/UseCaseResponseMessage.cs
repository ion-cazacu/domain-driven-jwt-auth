namespace Web.Api.Core.Interfaces;

public abstract class UseCaseResponseMessage
{
    public bool Success { get; }
    public string Message { get; }

    protected UseCaseResponseMessage(bool success = false, string message = null)
    {
        Success = success;
        Message = message;
    }

    //public UseCaseResponseMessage Ok() => new(true);
    //public UseCaseResponseMessage Fail(string error) => new(false, error);
}
