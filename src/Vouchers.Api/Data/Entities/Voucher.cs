namespace Vouchers.Api.Data.Entities;

public enum PasswordMode { SameAsUsername, Random, Empty }

public enum BatchState { Pending, Running, Interrupted, Completed, CompletedWithFailures, Cancelled }

public enum ProvisioningState { Pending, Provisioned, Failed, Cancelled }

public enum VoucherStatus { Unknown, Unused, Active, Expired, Disabled, Missing }

public enum VoucherStatusReason { Validity, Data, Uptime }

public sealed class Batch
{
    public long Id { get; set; }
    public required string ClientRequestId { get; set; }
    public long RouterId { get; set; }
    public long PlanVersionId { get; set; }
    public int Quantity { get; set; }
    public required string CodePrefix { get; set; }
    public int CodeLength { get; set; }
    public required string Charset { get; set; }
    public PasswordMode PasswordMode { get; set; }
    public BatchState State { get; set; }
    public string? ErrorCode { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
}

public sealed class Voucher
{
    /// <summary>Also the printed serial number.</summary>
    public long Id { get; set; }

    public long RouterId { get; set; }
    public long PlanVersionId { get; set; }

    /// <summary>Null for imported vouchers.</summary>
    public long? BatchId { get; set; }

    public required string Username { get; set; }
    public required string UsernameKey { get; set; }

    /// <summary>Null means unknown; an empty password is an encrypted empty string.</summary>
    public string? PasswordEnc { get; set; }

    public ProvisioningState ProvisioningState { get; set; }

    /// <summary>Committed before the first command for this voucher is sent.</summary>
    public DateTimeOffset? SendAttemptedAt { get; set; }

    public string? FailureCode { get; set; }
    public VoucherStatus Status { get; set; }
    public VoucherStatusReason? StatusReason { get; set; }
    public DateTimeOffset? StatusReadAt { get; set; }
    public DateTimeOffset? FirstLoginAt { get; set; }
    public long? UsedBytes { get; set; }
    public long? UsedSeconds { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
