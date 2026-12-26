using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = _postgres.GetConnectionString(),
                ["AuthOptions:SecretKey"] = TestSigningKey,
                ["AuthOptions:RequireHttpsMetadata"] = "false",
                ["AuthOptions:EnableRefreshTokenInBody"] = _enableRefreshTokenInBody.ToString(),
                ["JwtIssuerOptions:Issuer"] = "https://tests.local",
                ["JwtIssuerOptions:Audience"] = "https://tests-app.local",
                ["JwtIssuerOptions:ValidForMinutes"] = "15",
                ["IdentitySeed:RunOnStartup"] = "false",
                ["IdentitySeed:BootstrapAdmin:Enabled"] = "true",
                ["IdentitySeed:BootstrapAdmin:Email"] = AdminEmail,
                ["IdentitySeed:BootstrapAdmin:Password"] = AdminPassword,
                ["IdentitySeed:BootstrapAdmin:FirstName"] = "Admin",
                ["IdentitySeed:BootstrapAdmin:LastName"] = "Tester"
            });
        });
    }
}
