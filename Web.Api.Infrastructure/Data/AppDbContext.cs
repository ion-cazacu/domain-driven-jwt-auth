using Microsoft.EntityFrameworkCore;
using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Infrastructure.Data.Configurations;

namespace Web.Api.Infrastructure.Data;

/// <summary>
/// EF Core database context dedicated exclusively to domain aggregates (decoupled from Identity).
/// </summary>
public sealed class AppDbContext : DbContext
{
    private readonly TimeProvider _timeProvider;

    /// <summary>Employees aggregate set.</summary>
    public DbSet<Employee> Employees => Set<Employee>();

    /// <summary>Initializes a new instance of <see cref="AppDbContext"/>.</summary>
    public AppDbContext(DbContextOptions<AppDbContext> options, TimeProvider? timeProvider = null)
        : base(options)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
    }

    /// <inheritdoc />
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    /// <inheritdoc />
    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditTimestamps();
        var affected = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        ClearDomainEvents();
        return affected;
    }

    private void ApplyAuditTimestamps()
    {
        var now = _timeProvider.GetUtcNow();

        foreach (var entry in ChangeTracker.Entries<BaseEntity<EmployeeId>>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = now;
                entry.Entity.ModifiedAtUtc = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifiedAtUtc = now;
            }
        }
    }

    private void ClearDomainEvents()
    {
        foreach (var entry in ChangeTracker.Entries<AggregateRoot<EmployeeId>>())
        {
            if (entry.Entity.DomainEvents.Count > 0)
            {
                entry.Entity.ClearDomainEvents();
            }
        }
    }
}
