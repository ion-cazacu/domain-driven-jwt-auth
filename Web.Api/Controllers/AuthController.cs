using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.UseCases;
using Web.Api.Infrastructure.Auth;
using Web.Api.Presenters;

namespace Web.Api.Controllers;

[Route("api/[controller]/")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthSignInUseCase _authSignInUseCase;
    private readonly AuthSignInPresenter _authSignInPresenter;
    private readonly IAuthExchangeRefreshTokenUseCase _authExchangeRefreshTokenUseCase;
    private readonly AuthExchangeRefreshTokenPresenter _authExchangeRefreshTokenPresenter;
    private readonly AuthOptions _authSettings;

    public AuthController(
        IAuthSignInUseCase authSignInUseCase,
        AuthSignInPresenter authSignInPresenter,
        IAuthExchangeRefreshTokenUseCase authExchangeRefreshTokenUseCase,
        AuthExchangeRefreshTokenPresenter authExchangeRefreshTokenPresenter,
        IOptions<AuthOptions> authSettings)
    {
        _authSignInUseCase = authSignInUseCase;
        _authSignInPresenter = authSignInPresenter;
        _authExchangeRefreshTokenUseCase = authExchangeRefreshTokenUseCase;
        _authExchangeRefreshTokenPresenter = authExchangeRefreshTokenPresenter;
        _authSettings = authSettings.Value;
    }

    [HttpPost("sign-in")]
    public async Task<ActionResult> SignIn([FromBody] Models.Request.AuthSignInRequest request)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        var handlerResponse = await _authSignInUseCase.Handle(
            new AuthSignInRequest(request.Email, request.Password, ipAddress), 
            _authSignInPresenter);

        if (!handlerResponse)
        {
            return _authSignInPresenter.ContentResult;
        }

        var presenterResponse = _authSignInPresenter.AuthSignResponse;
        
        if (presenterResponse.Success)
        {
            SetTokenCookie(presenterResponse.RefreshToken);
        }

        return _authSignInPresenter.ContentResult;
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult> RefreshToken()
    {
        if (!HttpContext.Request.Headers.TryGetValue("Authorization", out var authorizationHeader))
        {
            return BadRequest("Authorization header not found");
        }

        var accessToken = authorizationHeader.ToString().Split()[1];

        if (!HttpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
        {
            return BadRequest("Refresh token not found in cookies");
        }

        var handlerResponse = await _authExchangeRefreshTokenUseCase.Handle(
            new AuthExchangeRefreshTokenRequest(accessToken, refreshToken, _authSettings.Secretkey),
            _authExchangeRefreshTokenPresenter);

        if (!handlerResponse)
        {
            return _authExchangeRefreshTokenPresenter.ContentResult;
        }

        var presenterResponse = _authExchangeRefreshTokenPresenter.AuthExchangeRefreshTokenResponse;
        
        if (presenterResponse.Success)
        {
            SetTokenCookie(presenterResponse.RefreshToken);
        }

        return _authExchangeRefreshTokenPresenter.ContentResult;
    }

    private void SetTokenCookie(string token)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            Expires = DateTime.UtcNow.AddDays(5)
        };

        Response.Cookies.Append("refreshToken", token, cookieOptions);
    }
}
