using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Presenters;

namespace Web.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddWebConfiguration();
        services.AddOpenApiConfiguration();
        services.AddPresenters();
        return services;
    }

    private static IServiceCollection AddWebConfiguration(this IServiceCollection services)
    {
        services.AddCors(o => o.AddPolicy("AllowedOrigins", b =>
        {
            b.WithOrigins("http://localhost:5173", "http://192.168.100.107:5173");
            b.AllowAnyHeader();
            b.AllowAnyMethod();
            b.AllowCredentials();
            b.WithExposedHeaders("Token-Expired");
        }));

        services
            .AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        return services;
    }

    private static IServiceCollection AddOpenApiConfiguration(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        var reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        };

        var securityScheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Description = "Please insert JWT with Bearer info field",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Reference = reference
        };

        var securityRequirement = new OpenApiSecurityRequirement
        {
            { securityScheme, new[] { "Bearer" } }
        };

        services.AddSwaggerGen(o =>
        {
            o.AddSecurityDefinition("Bearer", securityScheme);
            o.AddSecurityRequirement(securityRequirement);
        });

        return services;
    }

    private static IServiceCollection AddPresenters(this IServiceCollection services)
    {
        services.AddScoped<IOutputPort<AuthExchangeRefreshTokenResponse>, AuthExchangeRefreshTokenPresenter>();
        services.AddScoped<AuthExchangeRefreshTokenPresenter>();
        services.AddScoped<IOutputPort<AuthSignInResponse>, AuthSignInPresenter>();
        services.AddScoped<AuthSignInPresenter>();

        services.AddScoped<IOutputPort<EmployeeCreateResponse>, EmployeeCreatePresenter>();
        services.AddScoped<EmployeeCreatePresenter>();
        return services;
    }
}
