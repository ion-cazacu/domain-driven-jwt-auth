using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Infrastructure.Identity;

namespace Web.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();

        await using (var scope = host.Services.CreateAsyncScope())
        {
            var services = scope.ServiceProvider;

            try
            {
                var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
                var options = services.GetRequiredService<IOptions<IdentitySeedOptions>>();
                await AppIdentityDbInitializer.SeedDataAsync(roleManager, options);
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred seeding the database.");
            }
        }

        await host.RunAsync();
    }

    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host
            .CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((_, b) =>
            {
                b.AddUserSecrets<Program>(optional: true).AddEnvironmentVariables();
                b.AddJsonFile("identity-seed.json", optional: false, reloadOnChange: true);
            })
            .ConfigureWebHostDefaults(b => b.UseStartup<Startup>());
    }
}
