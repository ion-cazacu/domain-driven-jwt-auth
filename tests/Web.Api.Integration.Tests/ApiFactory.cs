using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Web.Api.Infrastructure.Data;
using Web.Api.Infrastructure.Identity;

namespace Web.Api.Integration.Tests;

/// <summary>
/// Spins up an isolated PostgreSQL Testcontainer and hosts <see cref="Program"/> via <see cref="WebApplicationFactory{TEntryPoint}"/>.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string TestSigningKey = "integration-test-signing-key-with-at-least-32-utf8-bytes!";
    public const string AdminEmail = "admin@test.local";
    public const string AdminPassword = "Admin!StrongPassword123";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("domain_driven_jwt_auth_tests")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private readonly bool _enableRefreshTokenInBody;

    public ApiFactory() : this(enableRefreshTokenInBody: false)
    {
    }

    private ApiFactory(bool enableRefreshTokenInBody)
    {
        _enableRefreshTokenInBody = enableRefreshTokenInBody;
    }

    public static ApiFactory WithBodyRefreshToken() => new(enableRefreshTokenInBody: true);

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        await using var scope = Services.CreateAsyncScope();
        var identityDb = scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();
        var appDb = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await identityDb.Database.MigrateAsync();
        await appDb.Database.MigrateAsync();
        await Services.SeedIdentityAsync();
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:DefaultConnection", _postgres.GetConnectionString());
        builder.UseSetting("AuthOptions:SecretKey", TestSigningKey);
        builder.UseSetting("AuthOptions:RequireHttpsMetadata", "false");
        builder.UseSetting("AuthOptions:EnableRefreshTokenInBody", _enableRefreshTokenInBody.ToString());
        builder.UseSetting("JwtIssuerOptions:Issuer", "https://tests.local");
        builder.UseSetting("JwtIssuerOptions:Audience", "https://tests-app.local");
        builder.UseSetting("JwtIssuerOptions:ValidForMinutes", "15");
        builder.UseSetting("IdentitySeed:RunOnStartup", "false");
        builder.UseSetting("IdentitySeed:BootstrapAdmin:Enabled", "true");
        builder.UseSetting("IdentitySeed:BootstrapAdmin:Email", AdminEmail);
        builder.UseSetting("IdentitySeed:BootstrapAdmin:Password", AdminPassword);
        builder.UseSetting("IdentitySeed:BootstrapAdmin:FirstName", "Admin");
        builder.UseSetting("IdentitySeed:BootstrapAdmin:LastName", "Tester");
    }
}
