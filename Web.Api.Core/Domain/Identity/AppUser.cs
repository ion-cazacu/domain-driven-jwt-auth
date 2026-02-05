using Microsoft.AspNetCore.Identity;
using Web.Api.Core.Domain.Entities;

namespace Web.Api.Core.Domain.Identity;

public class AppUser : IdentityUser<Guid>
{
    public virtual Employee? Employee { get; set; }
    
    public readonly List<RefreshToken> _refreshTokens = [];
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public bool HasValidRefreshToken(string refreshToken)
    {
        return RefreshTokens.Any(rt => rt.Token == refreshToken && rt.IsActive);
    }

    public void AddRefreshToken(string token, string remoteIdAddress, double daysToExpire = 5)
    {
        RemoveExpiredRefreshTokens();

        var refreshToken = new RefreshToken(token, DateTime.UtcNow.AddDays(daysToExpire), remoteIdAddress);
        _refreshTokens.Add(refreshToken);
    }

    public void RemoveRefreshTokens(string refreshToken)
    {
        var tokenToRemove = RefreshTokens.SingleOrDefault(x => x.Token == refreshToken);
        if (tokenToRemove != null)
        {
            _refreshTokens.Remove(tokenToRemove);
        }
    }

    public void RemoveRefreshTokens() => _refreshTokens.Clear();

    private void RemoveExpiredRefreshTokens()
    {
        var expiredRefreshTokens = RefreshTokens.Where(x => !x.IsActive).ToList();
        foreach (var token in expiredRefreshTokens)
        {
            _refreshTokens.Remove(token);
        }
    }
}
