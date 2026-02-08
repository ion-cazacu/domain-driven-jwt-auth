using Microsoft.EntityFrameworkCore;
using Web.Api.Core.Domain.Entities;

namespace Web.Api.Infrastructure.Identity;

[Owned]
public class RefreshToken : BaseEntity
{
    public string? Token { get; set; }
    public DateTime Expires { get; set; }
    public string? RemoteIpAddress { get; set; }
    public DateTime? Revoked { get; set; }
    public string? RevokedByIpAddress { get; set; }
    public string? ReplacedByToken { get; set; }
    public string? ReasonRevoked { get; set; }
    public bool IsExpired => DateTime.UtcNow >= Expires;
    public bool IsRevoked => Revoked != null;
    public bool IsActive => !IsRevoked && !IsExpired;

    protected RefreshToken() { }

    public RefreshToken(string token, DateTime expires, string remoteIpAddress)
    {
        Token = token;
        Expires = expires;
        RemoteIpAddress = remoteIpAddress;
    }

    public void Revoke(string revokedByIpAddress, string? reasonRevoked = null, string? replacedByToken = null)
    {
        Revoked = DateTime.UtcNow;
        RevokedByIpAddress = revokedByIpAddress;
        ReasonRevoked = reasonRevoked;
        ReplacedByToken = replacedByToken;
    }
}
