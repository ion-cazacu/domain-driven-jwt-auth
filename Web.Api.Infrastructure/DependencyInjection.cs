using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Infrastructure.Auth;
using Web.Api.Infrastructure.Auth.Authz;
using Web.Api.Infrastructure.Data;
using Web.Api.Infrastructure.Data.Repositories;
using Web.Api.Infrastructure.Identity;
using Web.Api.Infrastructure.Identity.Options;
using Web.Api.Infrastructure.Interfaces;

namespace Web.Api.Infrastructure;

/// <summary>
/// Dependency injection registration extensions for <c>Web.Api.Infrastructure</c>.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence, ASP.NET Core Identity, JWT authentication, and authorization services.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddPersistenceConfiguration();
        services.AddIdentityConfiguration(configuration);
        services.AddAuthConfiguration(configuration, environment);
        return services;
    }

    private static void AddPersistenceConfiguration(this IServiceCollection services)
    {
        services.AddOptions<DatabaseOptions>()
            .Configure<IConfiguration>((options, config) =>
                options.DefaultConnection = config.GetConnectionString("DefaultConnection") ?? string.Empty)
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.DefaultConnection),
                "ConnectionStrings:DefaultConnection must be configured via appsettings, user secrets, or environment variables.")
            .ValidateOnStart();

        services.AddDbContext<AppDbContext>((sp, options) =>
            options.UseNpgsql(sp.GetRequiredService<IOptions<DatabaseOptions>>().Value.DefaultConnection));

        services.AddDbContext<AppIdentityDbContext>((sp, options) =>
            options.UseNpgsql(sp.GetRequiredService<IOptions<DatabaseOptions>>().Value.DefaultConnection));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }

    private sealed class DatabaseOptions
    {
        public string DefaultConnection { get; set; } = string.Empty;
    }

    private static void AddIdentityConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<IdentitySeedOptions>()
            .Bind(configuration.GetSection(IdentitySeedOptions.SectionName));

        services.AddIdentityCore<AppUser>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 12;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<AppIdentityDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IIdentityManager, IdentityManager>();
    }

    private static void AddAuthConfiguration(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddSingleton<IValidateOptions<AuthOptions>, AuthOptionsValidator>();

        services.AddOptions<AuthOptions>()
            .Bind(configuration.GetSection(AuthOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<RefreshTokenTransportOptions>()
            .Bind(configuration.GetSection(AuthOptions.SectionName));

        services.AddOptions<JwtIssuerOptions>()
            .Bind(configuration.GetSection(JwtIssuerOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<JwtIssuerOptions>()
            .Configure<IOptions<AuthOptions>>((jwtOptions, authOptionsAccessor) =>
            {
                var signingKey = JwtKeyProvider.CreateSigningKey(authOptionsAccessor.Value.SecretKey);
                jwtOptions.SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
            });

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<AuthOptions>, IOptions<JwtIssuerOptions>>((bearerOptions, authAccessor, jwtAccessor) =>
            {
                var authOptions = authAccessor.Value;
                var jwtOptions = jwtAccessor.Value;

                bearerOptions.MapInboundClaims = false;
                bearerOptions.SaveToken = false;
                bearerOptions.RequireHttpsMetadata = !environment.IsDevelopment() && authOptions.RequireHttpsMetadata;
                bearerOptions.TokenValidationParameters = JwtKeyProvider.CreateValidationParameters(authOptions, jwtOptions);
                bearerOptions.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception is SecurityTokenExpiredException)
                        {
                            context.Response.Headers.Append("Token-Expired", "true");
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer();

        services.AddAuthorization();

        services.AddScoped<IJwtFactory, JwtFactory>();
        services.AddSingleton<IJwtTokenHandler, JwtTokenHandler>();
        services.AddSingleton<ITokenFactory, TokenFactory>();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationHandler, EmployeeAccessAuthorizationHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
    }
}
