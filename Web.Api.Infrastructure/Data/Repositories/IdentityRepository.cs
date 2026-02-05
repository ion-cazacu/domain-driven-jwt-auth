using Microsoft.EntityFrameworkCore;
using Web.Api.Core.Domain.Identity;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Infrastructure.Identity;

namespace Web.Api.Infrastructure.Data.Repositories;

public sealed class IdentityRepository : IIdentityRepository
{
    private AppIdentityDbContext AppIdentityDbContext { get; }

    public IdentityRepository(AppIdentityDbContext context)
    {
        AppIdentityDbContext = context;
    }

    public async Task<AppUser?> FindByEmailAsync(string email)
    {
        return await AppIdentityDbContext.Users
            .Include(u => u.RefreshTokens)
            .Include(u => u.Employee)
            .SingleOrDefaultAsync(u => u.Email == email);
    }
}
