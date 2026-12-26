using Microsoft.EntityFrameworkCore;
using Web.Api.Infrastructure.Shared;

namespace Web.Api.Infrastructure.Data;

/// <summary>
/// Design-time factory enabling EF Core CLI migrations for <see cref="AppDbContext"/>.
/// </summary>
public sealed class AppDbContextFactory : DesignTimeDbContextFactoryBase<AppDbContext>
{
    /// <inheritdoc />
    protected override AppDbContext CreateNewInstance(DbContextOptions<AppDbContext> options)
    {
        return new AppDbContext(options);
    }
}
