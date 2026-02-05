using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Web.Api.Core.Domain.Identity;

namespace Web.Api.Infrastructure.Identity;

public class AppIdentityDbContext : IdentityDbContext<AppUser, AppRole, Guid>
{
	public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppRole>();

        builder.Entity<AppUser>(entity =>
        {
            entity.OwnsMany(x => x.RefreshTokens, b => b.WithOwner().HasForeignKey("UserId"));
        });

        builder.Entity<AppUserClaim>();
        builder.Entity<AppUserLogin>();
        builder.Entity<AppUserRole>();
        builder.Entity<AppUserToken>();
    }
}
