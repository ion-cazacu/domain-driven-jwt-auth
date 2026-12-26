namespace Web.Api.Core.Dtos;

/// <summary>
/// Represents the outcome of an operation that produces no value.
/// </summary>
public class Result
{
    /// <summary>Initializes a new <see cref="Result"/> instance.</summary>
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException("A successful result cannot carry an error.");
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException("A failed result must carry an error.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>Gets a value indicating whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets a value indicating whether the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>Gets the error associated with a failed operation, or <see cref="Error.None"/> on success.</summary>
    public Error Error { get; }

    /// <summary>Creates a successful result.</summary>
    public static Result Success() => new(true, Error.None);

    /// <summary>Creates a failed result carrying <paramref name="error"/>.</summary>
    public static Result Failure(Error error) => new(false, error);

    /// <summary>Implicitly converts an <see cref="Error"/> into a failed <see cref="Result"/>.</summary>
    public static implicit operator Result(Error error) => Failure(error);
}

/// <summary>
/// Represents the outcome of an operation that returns a value of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">Type of the value returned on success.</typeparam>
public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(bool isSuccess, T? value, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>
    /// Gets the success value. Throws <see cref="InvalidOperationException"/> if accessed on a failed result.
    /// </summary>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access Value on a failed result.");

    /// <summary>Creates a successful result wrapping <paramref name="value"/>.</summary>
    public static Result<T> Success(T value) => new(true, value, Error.None);

    /// <summary>Creates a failed result carrying <paramref name="error"/>.</summary>
    public new static Result<T> Failure(Error error) => new(false, default, error);

    /// <summary>Projects the success value using <paramref name="mapper"/> while preserving failures.</summary>
    public Result<TNext> Map<TNext>(Func<T, TNext> mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        return IsSuccess ? Result<TNext>.Success(mapper(Value)) : Result<TNext>.Failure(Error);
    }

    /// <summary>Matches either the success value or the failure error into a single result.</summary>
    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);
        return IsSuccess ? onSuccess(Value) : onFailure(Error);
    }

    /// <summary>Implicitly converts a nullable value into a success or null-value failure result.</summary>
    public static implicit operator Result<T>(T? value) => value is not null
        ? Success(value)
        : Failure(Error.NullValue);

    /// <summary>Implicitly converts an <see cref="Error"/> into a failed <see cref="Result{T}"/>.</summary>
    public static implicit operator Result<T>(Error error) => Failure(error);
}
