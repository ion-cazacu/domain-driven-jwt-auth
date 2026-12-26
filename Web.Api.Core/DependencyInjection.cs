using Microsoft.Extensions.DependencyInjection;
using Web.Api.Core.Interfaces.UseCases;
using Web.Api.Core.UseCases;

namespace Web.Api.Core;

/// <summary>
/// Dependency injection registration extensions for <c>Web.Api.Core</c>.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers core application use cases into the service collection.
    /// </summary>
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddScoped<IAuthSignInUseCase, AuthSignInUseCase>();
        services.AddScoped<IAuthExchangeRefreshTokenUseCase, AuthExchangeRefreshTokenUseCase>();
        services.AddScoped<IAuthRevokeRefreshTokenUseCase, AuthRevokeRefreshTokenUseCase>();
        services.AddScoped<IEmployeeCreateUseCase, EmployeeCreateUseCase>();
        services.AddScoped<IEmployeeGetUseCase, EmployeeGetUseCase>();
        return services;
    }
}
