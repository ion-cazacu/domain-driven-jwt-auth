using Microsoft.Extensions.DependencyInjection;
using Web.Api.Core.Interfaces.UseCases;
using Web.Api.Core.UseCases;

namespace Web.Api.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddScoped<IAuthExchangeRefreshTokenUseCase, AuthExchangeRefreshTokenUseCase>();
        services.AddScoped<IAuthSignInUseCase, AuthSignInUseCase>();
        services.AddScoped<IEmployeeCreateUseCase, EmployeeCreateUseCase>();
        services.AddScoped<IEmployeeGetUseCase, EmployeeGetUseCase>();
        return services;
    }
}
