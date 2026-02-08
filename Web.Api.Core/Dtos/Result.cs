namespace Web.Api.Core.Dtos;

public class Result<T>
{
    private readonly T? _value;

    private Result(bool isSuccess, T? value, Error error)
    {
        // Guard clauses to prevent invalid states
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException();
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException();
        }

        IsSuccess = isSuccess;
        Error = error;
        _value = value;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    // Value property is only accessible if the result is successful
    public T Value => IsSuccess 
        ? _value! 
        : throw new InvalidOperationException("Result has no value.");

    public static Result<T> Success(T value) => new(true, value, Error.None);
    public static Result<T> Failure(Error error) => new(false, default, error);

    // Implicit conversions
    // Allows returning a value directly without wrapping it in a Result<T>
    public static implicit operator Result<T>(T? value) => value is not null
        ? Success(value)
        : Failure(Error.NullValue);

    public static implicit operator Result<T>(Error error) => Failure(error);
}
