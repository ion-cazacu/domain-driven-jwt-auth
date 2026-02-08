using Microsoft.EntityFrameworkCore;
using Web.Api.Core.Domain.Entities;
using Web.Api.Infrastructure.Identity;

namespace Web.Api.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees => Set<Employee>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {   
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employee");
            entity.HasKey(e => e.Id);

            entity.HasOne<AppUser>()
                .WithOne()
                .HasForeignKey<Employee>(x => x.UserId);
        });
    }

    public override int SaveChanges()
    {
        AddAuditInfo();
        return base.SaveChanges();
    }

    public async Task<int> SaveChangesAsync()
    {
        AddAuditInfo();
        return await base.SaveChangesAsync();
    }

    private void AddAuditInfo()
    {
        var entries = ChangeTracker
            .Entries()
            .Where(x => x.Entity is BaseEntity && (x.State == EntityState.Added || x.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                ((BaseEntity)entry.Entity).Created = DateTime.UtcNow;
            }

            ((BaseEntity)entry.Entity).Modified = DateTime.UtcNow;
        }
    }
}
