using Microsoft.EntityFrameworkCore;
using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Interfaces.Gateway.Repositories;

namespace Web.Api.Infrastructure.Data.Repositories;

public abstract class EfRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _appDbContext;
    
    protected EfRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public virtual async Task<T?> GetById<TId>(TId id)
    {
        return await _appDbContext.Set<T>().FindAsync(id);
    }

    public async Task<List<T>> List()
    {
        return await _appDbContext.Set<T>().ToListAsync();
    }

    public async Task<T?> GetSingleBySpec(IQuerySpecification<T> specification)
    {
        var result = await ListBySpec(specification);
        return result.FirstOrDefault();
    }

    public async Task<List<T>> ListBySpec(IQuerySpecification<T> specification)
    {
        var queryableResultWithIncludes = specification.Includes
            .Aggregate(_appDbContext.Set<T>().AsQueryable(),
                (current, include) => current.Include(include));

        var secondaryResult = specification.IncludeStrings
            .Aggregate(queryableResultWithIncludes,
                (current, include) => current.Include(include));

        return await secondaryResult
            .Where(specification.Criteria)
            .ToListAsync();
    }

    public async Task<T> Add(T entity)
    {
        _appDbContext.Set<T>().Add(entity);
        await _appDbContext.SaveChangesAsync();
        return entity;
    }

    public async Task<T> Update(T entity)
    {
        _appDbContext.Entry(entity).State = EntityState.Modified;
        await _appDbContext.SaveChangesAsync();
        return entity;
    }

    public async Task Delete(T entity)
    {
        _appDbContext.Set<T>().Remove(entity);
        await _appDbContext.SaveChangesAsync();
    }
}
