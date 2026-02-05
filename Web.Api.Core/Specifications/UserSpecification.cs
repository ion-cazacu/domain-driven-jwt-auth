using System.Linq.Expressions;
using Web.Api.Core.Domain.Identity;

namespace Web.Api.Core.Specifications;

public sealed class UserSpecification : BaseSpecification<AppUser>
{
    private UserSpecification(Expression<Func<AppUser, bool>> criteria) : base(criteria)
    {
        // common includes for all constructors
    }

    public UserSpecification(Guid userId) : this(x => x.Id == userId)
    {
        AddInclude(x => x.RefreshTokens);
    }
}
