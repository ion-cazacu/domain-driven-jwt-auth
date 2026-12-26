using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.UseCases;
using Web.Api.Extensions;
using Web.Api.Infrastructure.Auth;
using Web.Api.Models.Response;
using ApiAuthSignInRequest = Web.Api.Models.Request.AuthSignInRequest;
using ApiRefreshTokenRequest = Web.Api.Models.Request.RefreshTokenRequest;

namespace Web.Api.Controllers;

/// <summary>
/// Authentication endpoints supporting JWT issuance, refresh token rotation, and session revocation.
/// </summary>
[Route("api/auth")]
[ApiController]
[AllowAnonymous]
[EnableRateLimiting("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthSignInUseCase _signInUseCase;
    private readonly IAuthExchangeRefreshTokenUseCase _refreshTokenUseCase;
    private readonly IAuthRevokeRefreshTokenUseCase _revokeTokenUseCase;
    private readonly RefreshTokenTransportOptions _transportOptions;

    /// <summary>Initializes a new instance of <see cref="AuthController"/>.</summary>
    public AuthController(
        IAuthSignInUseCase signInUseCase,
        IAuthExchangeRefreshTokenUseCase refreshTokenUseCase,
        IAuthRevokeRefreshTokenUseCase revokeTokenUseCase,
        IOptions<RefreshTokenTransportOptions> transportOptions)
    {
        _signInUseCase = signInUseCase;
        _refreshTokenUseCase = refreshTokenUseCase;
        _revokeTokenUseCase = revokeTokenUseCase;
        _transportOptions = transportOptions.Value;
    }

    /// <summary>
    /// Authenticates a user with email and password and issues a JWT access token plus a refresh token.
    /// </summary>
    [HttpPost("sign-in")]
    [ProducesResponseType<AuthTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthTokenResponse>> SignIn(
        [FromBody] ApiAuthSignInRequest request,
        CancellationToken cancellationToken)
    {
        var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _signInUseCase.ExecuteAsync(
            new AuthSignInRequest(request.Email, request.Password, remoteIp),
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.ToProblemResult(HttpContext);
        }

        return Ok(BuildTokenResponseAndSetCookie(result.Value));
    }

    /// <summary>
    /// Rotates a valid refresh token (from HttpOnly cookie or optional body when enabled) into a new token pair.
    /// </summary>
    [HttpPost("refresh-token")]
    [ProducesResponseType<AuthTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthTokenResponse>> RefreshToken(
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)]
        ApiRefreshTokenRequest? request,
        CancellationToken cancellationToken)
    {
        var rawToken = ResolveRefreshToken(request);
        if (string.IsNullOrWhiteSpace(rawToken))
        {
            return Error.Unauthorized("auth.refresh_token_missing", "Refresh token is required.")
                .ToProblemResult(HttpContext);
        }

        var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _refreshTokenUseCase.ExecuteAsync(
            new AuthExchangeRefreshTokenRequest(rawToken, remoteIp),
            cancellationToken);

        if (result.IsFailure)
        {
            ClearRefreshTokenCookie();
            return result.Error.ToProblemResult(HttpContext);
        }

        return Ok(BuildTokenResponseAndSetCookie(result.Value));
    }

    /// <summary>
    /// Revokes the active refresh token family (sign-out) and clears the refresh cookie.
    /// </summary>
    [HttpPost("revoke")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Revoke(
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)]
        ApiRefreshTokenRequest? request,
        CancellationToken cancellationToken)
    {
        var rawToken = ResolveRefreshToken(request);
        if (!string.IsNullOrWhiteSpace(rawToken))
        {
            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _revokeTokenUseCase.ExecuteAsync(
                new AuthRevokeRefreshTokenRequest(rawToken, remoteIp),
                cancellationToken);
        }

        ClearRefreshTokenCookie();
        return NoContent();
    }

    private string? ResolveRefreshToken(ApiRefreshTokenRequest? request)
    {
        if (Request.Cookies.TryGetValue(_transportOptions.RefreshTokenCookieName, out var cookieToken) &&
            !string.IsNullOrWhiteSpace(cookieToken))
        {
            return cookieToken;
        }

        if (_transportOptions.EnableRefreshTokenInBody &&
            !string.IsNullOrWhiteSpace(request?.RefreshToken))
        {
            return request.RefreshToken;
        }

        return null;
    }

    private AuthTokenResponse BuildTokenResponseAndSetCookie(AuthDto tokens)
    {
        Response.Cookies.Append(
            _transportOptions.RefreshTokenCookieName,
            tokens.RefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = _transportOptions.CookieSameSite,
                Path = _transportOptions.RefreshTokenCookiePath,
                Expires = tokens.RefreshTokenExpiresAtUtc
            });

        return new AuthTokenResponse(
            tokens.AccessToken.Token,
            tokens.AccessToken.ExpiresIn,
            _transportOptions.EnableRefreshTokenInBody ? tokens.RefreshToken : null);
    }

    private void ClearRefreshTokenCookie()
    {
        Response.Cookies.Delete(
            _transportOptions.RefreshTokenCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = _transportOptions.CookieSameSite,
                Path = _transportOptions.RefreshTokenCookiePath
            });
    }
}
