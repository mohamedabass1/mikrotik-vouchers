namespace Vouchers.Api.Data.Entities;

public sealed class Admin
{
    public long Id { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class AuthToken
{
    public long Id { get; set; }
    public long AdminId { get; set; }
    public required string TokenHash { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class Settings
{
    public const long SingleRowId = 1;

    public long Id { get; set; } = SingleRowId;
    public required string NetworkName { get; set; }
    public required string CurrencyCode { get; set; }
}
