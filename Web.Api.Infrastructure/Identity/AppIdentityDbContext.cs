using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Web.Api.Infrastructure.Identity;

/// <summary>
/// Dedicated EF Core context for ASP.NET Core Identity entities and hashed refresh tokens.
/// </summary>
public sealed class AppIdentityDbContext
    : IdentityDbContext<
        AppUser,
        AppRole,
        Guid,
        AppUserClaim,
        AppUserRole,
        AppUserLogin,
        IdentityRoleClaim<Guid>,
        AppUserToken>
{
    /// <summary>Persisted hashed refresh tokens.</summary>
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    /// <summary>Initializes a new instance of <see cref="AppIdentityDbContext"/>.</summary>
    public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options)
        : base(options)
    {
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(rt => rt.Id);

            entity.Property(rt => rt.TokenHash)
                .IsRequired()
                .HasMaxLength(64);

            entity.Property(rt => rt.ReplacedByTokenHash)
                .HasMaxLength(64);

            entity.Property(rt => rt.CreatedByIp)
                .HasMaxLength(45);

            entity.Property(rt => rt.RevokedByIp)
                .HasMaxLength(45);

            entity.Property(rt => rt.ReasonRevoked)
                .HasMaxLength(200);

            entity.HasIndex(rt => rt.TokenHash)
                .IsUnique();

            entity.HasIndex(rt => rt.FamilyId);
            entity.HasIndex(rt => rt.UserId);

            entity.HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
