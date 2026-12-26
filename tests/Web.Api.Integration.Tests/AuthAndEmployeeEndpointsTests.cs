using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Web.Api.Core.Constants;
using Web.Api.Models.Response;

namespace Web.Api.Integration.Tests;

public sealed class AuthAndEmployeeEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AuthAndEmployeeEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task SignIn_DefaultCookieMode_SetsHttpOnlyCookie_AndOmitsBodyRefreshToken()
    {
        using var client = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });

        var response = await client.PostAsJsonAsync("/api/auth/sign-in", new
        {
            email = ApiFactory.AdminEmail,
            password = ApiFactory.AdminPassword
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<AuthTokenResponse>();
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload.AccessToken));
        Assert.Null(payload.RefreshToken);

        var setCookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("refreshToken=", setCookie, StringComparison.Ordinal);
        Assert.Contains("httponly", setCookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", setCookie, StringComparison.OrdinalIgnoreCase);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(payload.AccessToken);
        Assert.Contains(jwt.Claims, c => c.Type == IdentityConstants.Claims.Role && c.Value == IdentityConstants.Roles.Admin);
        Assert.Contains(jwt.Claims, c => c.Type == IdentityConstants.PermissionClaimType && c.Value == IdentityConstants.Permissions.Employees.Create);
        Assert.Contains(jwt.Claims, c => c.Type == IdentityConstants.Claims.EmployeeId);
    }

    [Fact]
    public async Task RefreshToken_RotatesAndRevokesFamilyOnReuse()
    {
        using var client = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), HandleCookies = false });

        var signIn = await client.PostAsJsonAsync("/api/auth/sign-in", new
        {
            email = ApiFactory.AdminEmail,
            password = ApiFactory.AdminPassword
        });
        var originalCookie = ExtractCookiePair(signIn);

        using var refreshReq1 = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh-token");
        refreshReq1.Headers.Add("Cookie", originalCookie);
        var refresh1 = await client.SendAsync(refreshReq1);
        Assert.Equal(HttpStatusCode.OK, refresh1.StatusCode);
        var rotatedCookie = ExtractCookiePair(refresh1);
        Assert.NotEqual(originalCookie, rotatedCookie);

        // Replay the already-rotated cookie -> reuse detection must revoke entire family
        using var replayReq = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh-token");
        replayReq.Headers.Add("Cookie", originalCookie);
        var replay = await client.SendAsync(replayReq);
        Assert.Equal(HttpStatusCode.Unauthorized, replay.StatusCode);

        // Rotated sibling token in the same family must now also fail
        using var revokedSiblingReq = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh-token");
        revokedSiblingReq.Headers.Add("Cookie", rotatedCookie);
        var revokedSibling = await client.SendAsync(revokedSiblingReq);
        Assert.Equal(HttpStatusCode.Unauthorized, revokedSibling.StatusCode);
    }

    [Fact]
    public async Task Revoke_InvalidatesRefreshTokenFamily()
    {
        using var client = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), HandleCookies = false });

        var signIn = await client.PostAsJsonAsync("/api/auth/sign-in", new
        {
            email = ApiFactory.AdminEmail,
            password = ApiFactory.AdminPassword
        });
        var cookie = ExtractCookiePair(signIn);

        using var revokeReq = new HttpRequestMessage(HttpMethod.Post, "/api/auth/revoke");
        revokeReq.Headers.Add("Cookie", cookie);
        var revoke = await client.SendAsync(revokeReq);
        Assert.Equal(HttpStatusCode.NoContent, revoke.StatusCode);

        using var refreshReq = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh-token");
        refreshReq.Headers.Add("Cookie", cookie);
        var refresh = await client.SendAsync(refreshReq);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    [Fact]
    public async Task Employees_CreateAndGet_EnforcesPermissions()
    {
        using var client = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });

        var adminSignIn = await client.PostAsJsonAsync("/api/auth/sign-in", new
        {
            email = ApiFactory.AdminEmail,
            password = ApiFactory.AdminPassword
        });
        var adminTokens = await adminSignIn.Content.ReadFromJsonAsync<AuthTokenResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminTokens!.AccessToken);

        var protectedResponse = await client.GetAsync("/api/protected");
        Assert.Equal(HttpStatusCode.OK, protectedResponse.StatusCode);

        var uniqueEmail = $"hr.{Guid.NewGuid():N}@test.local";
        var createResponse = await client.PostAsJsonAsync("/api/employees", new
        {
            firstName = "Helen",
            lastName = "Reed",
            email = uniqueEmail,
            password = "Strong!Password123",
            roles = new[] { IdentityConstants.Roles.Hr }
        });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);

        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var createdId = created.GetProperty("id").GetGuid();

        var getResponse = await client.GetAsync($"/api/employees/{createdId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var missingResponse = await client.GetAsync($"/api/employees/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Fact]
    public async Task RefreshToken_BodyModeEnabled_AcceptsAndReturnsBodyToken()
    {
        await using var bodyFactory = new ApiFactory(enableRefreshTokenInBody: true);
        await bodyFactory.InitializeAsync();
        using var client = bodyFactory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), HandleCookies = false });

        var signIn = await client.PostAsJsonAsync("/api/auth/sign-in", new
        {
            email = ApiFactory.AdminEmail,
            password = ApiFactory.AdminPassword
        });
        var tokens = await signIn.Content.ReadFromJsonAsync<AuthTokenResponse>();
        Assert.NotNull(tokens?.RefreshToken);

        var refresh = await client.PostAsJsonAsync("/api/auth/refresh-token", new { refreshToken = tokens.RefreshToken });
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        var rotated = await refresh.Content.ReadFromJsonAsync<AuthTokenResponse>();
        Assert.NotNull(rotated?.RefreshToken);
        Assert.NotEqual(tokens.RefreshToken, rotated.RefreshToken);
    }

    private static string ExtractCookiePair(HttpResponseMessage response)
    {
        var setCookie = response.Headers.GetValues("Set-Cookie")
            .Single(v => v.StartsWith("refreshToken=", StringComparison.Ordinal));
        return setCookie.Split(';')[0];
    }
}
