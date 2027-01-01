using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Vouchers.Api.Data;
using Vouchers.Api.Data.Entities;

namespace Vouchers.Api.Features.Auth;

/// <summary>The single admin account and its opaque bearer tokens. Only token hashes are stored.</summary>
public sealed class AuthService(
    VouchersDbContext db,
    IPasswordHasher<Admin> hasher,
    TimeProvider time,
    IOptions<AuthOptions> options)
{
    // Verified when the username is wrong, so that both failures take similar time.
    private static readonly Lazy<string> DummyHash = new(() =>
        new PasswordHasher<Admin>().HashPassword(null!, Guid.NewGuid().ToString()));

    public async Task<LoginResponse?> LoginAsync(string username, string password, CancellationToken ct)
    {
        var admin = await db.Admins.SingleOrDefaultAsync(ct);
        var nameMatches = admin is not null && string.Equals(admin.Username, username, StringComparison.OrdinalIgnoreCase);
        var result = hasher.VerifyHashedPassword(admin!, nameMatches ? admin!.PasswordHash : DummyHash.Value, password);
        if (!nameMatches || result == PasswordVerificationResult.Failed)
            return null;

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
            admin!.PasswordHash = hasher.HashPassword(admin, password);

        var now = time.GetUtcNow();
        await db.AuthTokens.Where(t => t.ExpiresAt <= now).ExecuteDeleteAsync(ct);

        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
        var expiresAt = now.AddHours(options.Value.TokenLifetimeHours);
        db.AuthTokens.Add(new AuthToken
        {
            AdminId = admin!.Id,
            TokenHash = Hash(token),
            CreatedAt = now,
            ExpiresAt = expiresAt,
        });
        await db.SaveChangesAsync(ct);
        return new LoginResponse(token, expiresAt);
    }

    public Task<AuthToken?> FindValidTokenAsync(string token, CancellationToken ct)
    {
        var hash = Hash(token);
        var now = time.GetUtcNow();
        return db.AuthTokens.AsNoTracking()
            .SingleOrDefaultAsync(t => t.TokenHash == hash && t.RevokedAt == null && t.ExpiresAt > now, ct);
    }

    public Task RevokeAsync(long tokenId, CancellationToken ct)
    {
        DateTimeOffset? now = time.GetUtcNow();
        return db.AuthTokens.Where(t => t.Id == tokenId)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);
    }

    /// <returns>False when an admin already exists.</returns>
    public async Task<bool> CreateAdminAsync(string username, string password, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        if (await db.Admins.AnyAsync(ct))
            return false;

        var admin = new Admin { Username = username, PasswordHash = "", CreatedAt = time.GetUtcNow() };
        admin.PasswordHash = hasher.HashPassword(admin, password);
        db.Admins.Add(admin);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return true;
    }

    /// <returns>False when the current password is wrong.</returns>
    public async Task<bool> ChangePasswordAsync(long adminId, string currentPassword, string newPassword, CancellationToken ct)
    {
        var admin = await db.Admins.SingleAsync(a => a.Id == adminId, ct);
        if (hasher.VerifyHashedPassword(admin, admin.PasswordHash, currentPassword) == PasswordVerificationResult.Failed)
            return false;

        await SetPasswordAsync(admin, newPassword, ct);
        return true;
    }

    /// <summary>Console-only reset. Returns false when there is no admin.</summary>
    public async Task<bool> ResetPasswordAsync(string newPassword, CancellationToken ct)
    {
        var admin = await db.Admins.SingleOrDefaultAsync(ct);
        if (admin is null)
            return false;

        await SetPasswordAsync(admin, newPassword, ct);
        return true;
    }

    private async Task SetPasswordAsync(Admin admin, string password, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        admin.PasswordHash = hasher.HashPassword(admin, password);
        await db.SaveChangesAsync(ct);

        DateTimeOffset? now = time.GetUtcNow();
        await db.AuthTokens.Where(t => t.AdminId == admin.Id && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);
        await transaction.CommitAsync(ct);
    }

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
