using Microsoft.EntityFrameworkCore;
using Web.Api.Infrastructure.Shared;

namespace Web.Api.Infrastructure.Identity;

/// <summary>
/// Design-time factory enabling EF Core CLI migrations for <see cref="AppIdentityDbContext"/>.
/// </summary>
public sealed class AppIdentityDbContextFactory : DesignTimeDbContextFactoryBase<AppIdentityDbContext>
{
    /// <inheritdoc />
    protected override AppIdentityDbContext CreateNewInstance(DbContextOptions<AppIdentityDbContext> options)
    {
        return new AppIdentityDbContext(options);
    }
}
