namespace Vouchers.Api.Data.Entities;

public sealed class Router
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public required string Host { get; set; }
    public int Port { get; set; }
    public bool UseTls { get; set; }
    public string? TlsFingerprint { get; set; }
    public required string Username { get; set; }

    /// <summary>Encrypted with <c>ISecretProtector</c>.</summary>
    public required string PasswordEnc { get; set; }

    public required string UmCustomer { get; set; }
    public string? RosVersion { get; set; }
    public long? ClockOffsetSeconds { get; set; }
    public DateTimeOffset? LastConnectedAt { get; set; }
    public string? LastErrorCode { get; set; }

    /// <summary>Last successful full status refresh.</summary>
    public DateTimeOffset? LastRefreshAt { get; set; }

    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class RouterProfile
{
    public long Id { get; set; }
    public long RouterId { get; set; }
    public long PlanVersionId { get; set; }
    public required string ProfileName { get; set; }
    public string? LimitationName { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? VerifiedAt { get; set; }
}
