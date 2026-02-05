using Web.Api.Core.Domain.Entities;

namespace Web.Api.Core.Interfaces.Gateway.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetById<TId>(TId id);
    Task<List<T>> List();
    Task<T?> GetSingleBySpec(IQuerySpecification<T> specification);
    Task<List<T>> ListBySpec(IQuerySpecification<T> specification);
    Task<T> Add(T entity);
    Task<T> Update(T entity);
    Task Delete(T entity);
}
