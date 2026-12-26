using Web.Api.Core.Dtos;

namespace Web.Api.Core.Tests;

public sealed class ResultTests
{
    [Fact]
    public void Success_ExposesValue_AndIsSuccessTrue()
    {
        Result<int> result = 42;

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
        Assert.Equal(Error.None, result.Error);
    }

    [Fact]
    public void Failure_ThrowsWhenAccessingValue()
    {
        Result<int> result = Error.NotFound("item.missing", "Not found.");

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void Map_TransformsSuccessAndPreservesFailure()
    {
        var mapped = Result<int>.Success(5).Map(x => x * 2);
        Assert.Equal(10, mapped.Value);

        var failed = Result<int>.Failure(Error.Conflict("dup", "Already exists.")).Map(x => x * 2);
        Assert.True(failed.IsFailure);
        Assert.Equal(ErrorType.Conflict, failed.Error.Type);
    }

    [Fact]
    public void Match_InvokesCorrectBranch()
    {
        var ok = Result<string>.Success("hi").Match(v => v.ToUpperInvariant(), e => e.Code);
        var err = Result<string>.Failure(Error.Unauthorized("auth.fail", "Bad")).Match(v => v, e => e.Code);

        Assert.Equal("HI", ok);
        Assert.Equal("auth.fail", err);
    }
}
