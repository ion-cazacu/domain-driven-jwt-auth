using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Web.Api.Core.Domain.Identity;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Infrastructure.Auth;
using Web.Api.Infrastructure.Data;
using Web.Api.Infrastructure.Data.Repositories;
using Web.Api.Infrastructure.Identity;
using Web.Api.Infrastructure.Interfaces;

namespace Web.Api.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistenceConfiguration(configuration);
        services.AddIdentityConfiguration();
        services.AddAuthConfiguration(configuration);
        return services;
    }

    private static IServiceCollection AddPersistenceConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        services.AddDbContext<AppIdentityDbContext>(o => o.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IIdentityRepository, IdentityRepository>();
        return services;
    }

    private static IServiceCollection AddIdentityConfiguration(this IServiceCollection services)
    {
        services.AddIdentity<AppUser, AppRole>()
            .AddEntityFrameworkStores<AppIdentityDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<IdentityOptions>(IdentityManager.ConfigureIdentityOptions);

        services.AddScoped<IIdentityManager, IdentityManager>();
        return services;
    }

    private static IServiceCollection AddAuthConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var authSettingsSection = configuration.GetSection(nameof(AuthOptions));
        var jwtSettingsSection = configuration.GetSection(nameof(JwtIssuerOptions));

        services.Configure<AuthOptions>(authSettingsSection);

        var authOptions = authSettingsSection.Get<AuthOptions>();
        var jwtOptions = jwtSettingsSection.Get<JwtIssuerOptions>();

        services.Configure<JwtIssuerOptions>(o =>
        {
            o.Issuer = jwtOptions.Issuer;
            o.Audience = jwtOptions.Audience;
            o.SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.ASCII.GetBytes(authOptions.Secretkey)), 
                SecurityAlgorithms.HmacSha256);
        });

        var tokenValidationParameters = JwtTokenValidator.GetTokenValidationParameters(authOptions, jwtOptions);

        services
            .AddAuthentication(o =>
            {
                o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(o =>
            {
                o.ClaimsIssuer = jwtOptions.Issuer;
                o.TokenValidationParameters = tokenValidationParameters;
                o.SaveToken = true;
                o.RequireHttpsMetadata = false;
                o.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Append("Token-Expired", "true");
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(RoleConstants.Admin, p => p.RequireRole(RoleConstants.Admin))
            .AddPolicy(RoleConstants.Hr, p => p.RequireRole(RoleConstants.Hr));

        services.AddScoped<IJwtFactory, JwtFactory>();
        services.AddScoped<IJwtTokenHandler, JwtTokenHandler>();
        services.AddScoped<IJwtTokenValidator, JwtTokenValidator>();
        services.AddScoped<ITokenFactory, TokenFactory>();
        return services;
    }
}
