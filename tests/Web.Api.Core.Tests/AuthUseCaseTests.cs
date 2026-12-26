using Moq;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.UseCases;

namespace Web.Api.Core.Tests;

public sealed class AuthUseCaseTests
{
    private readonly Mock<IIdentityManager> _identityManager = new();

    [Fact]
    public async Task SignIn_WhenCredentialsEmpty_ReturnsValidationError()
    {
        var useCase = new AuthSignInUseCase(_identityManager.Object);

        var result = await useCase.ExecuteAsync(new AuthSignInRequest(" ", "", "127.0.0.1"));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        _identityManager.Verify(
            x => x.SignInAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SignIn_ValidRequest_DelegatesTrimmedEmailToIdentityManager()
    {
        var expected = new AuthDto(new AccessToken("jwt", 900), "refresh", DateTimeOffset.UtcNow.AddDays(7));
        _identityManager
            .Setup(x => x.SignInAsync("user@example.com", "Pass!12345678", "127.0.0.1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var useCase = new AuthSignInUseCase(_identityManager.Object);
        var result = await useCase.ExecuteAsync(new AuthSignInRequest("  user@example.com ", "Pass!12345678", "127.0.0.1"));

        Assert.True(result.IsSuccess);
        Assert.Equal("jwt", result.Value.AccessToken.Token);
    }

    [Fact]
    public async Task RefreshToken_WhenEmpty_ReturnsUnauthorized()
    {
        var useCase = new AuthExchangeRefreshTokenUseCase(_identityManager.Object);

        var result = await useCase.ExecuteAsync(new AuthExchangeRefreshTokenRequest("", "127.0.0.1"));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
    }

    [Fact]
    public async Task RevokeToken_WhenValid_DelegatesToIdentityManager()
    {
        _identityManager
            .Setup(x => x.RevokeRefreshTokenAsync("tok", "127.0.0.1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var useCase = new AuthRevokeRefreshTokenUseCase(_identityManager.Object);
        var result = await useCase.ExecuteAsync(new AuthRevokeRefreshTokenRequest("tok", "127.0.0.1"));

        Assert.True(result.IsSuccess);
    }
}
