using Web.Api.Core.Domain.Identity;

namespace Web.Api.Core.Interfaces.Gateway.Repositories;

public interface IIdentityRepository
{
    Task<AppUser?> FindByEmailAsync(string email);
}
