namespace Vouchers.Api.Data.Entities;

public sealed class Plan
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public bool IsImported { get; set; }
    public long? CurrentVersionId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

/// <summary>Never updated once a batch or voucher refers to it. Null limits mean unlimited.</summary>
public sealed class PlanVersion
{
    public long Id { get; set; }
    public long PlanId { get; set; }
    public int VersionNo { get; set; }
    public long? DownloadBps { get; set; }
    public long? UploadBps { get; set; }
    public long? ValiditySeconds { get; set; }
    public long? DataLimitBytes { get; set; }
    public long? UptimeLimitSeconds { get; set; }

    /// <summary>Thousandths of the currency unit.</summary>
    public long? PriceMilli { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
