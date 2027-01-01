namespace Vouchers.Api.Data.Entities;

public enum OperationType { Refresh, Import }

public enum OperationState { Pending, Running, Completed, Failed }

public sealed class Operation
{
    public long Id { get; set; }
    public long RouterId { get; set; }
    public OperationType Type { get; set; }
    public OperationState State { get; set; }

    /// <summary>Must never contain passwords.</summary>
    public string? ResultJson { get; set; }

    public string? ErrorCode { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
}
