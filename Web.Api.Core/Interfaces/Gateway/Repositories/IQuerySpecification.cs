using System.Linq.Expressions;

namespace Web.Api.Core.Interfaces.Gateway.Repositories;

public interface IQuerySpecification<T>
{
    Expression<Func<T, bool>> Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    List<string> IncludeStrings { get; }
}
