using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Vouchers.Api.Data.Entities;

namespace Vouchers.Api.Data;

/// <summary>
/// Schema described in docs/database.md: snake_case names, UTC times as Unix milliseconds,
/// enums as text, and RESTRICT on every foreign key.
/// </summary>
public sealed class VouchersDbContext(DbContextOptions<VouchersDbContext> options) : DbContext(options)
{
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<AuthToken> AuthTokens => Set<AuthToken>();
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<Operation> Operations => Set<Operation>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<PlanVersion> PlanVersions => Set<PlanVersion>();
    public DbSet<Router> Routers => Set<Router>();
    public DbSet<RouterProfile> RouterProfiles => Set<RouterProfile>();
    public DbSet<Settings> Settings => Set<Settings>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTimeOffset>().HaveConversion<UnixMillisecondsConverter>();
        configurationBuilder.Properties<PasswordMode>().HaveConversion<string>();
        configurationBuilder.Properties<BatchState>().HaveConversion<string>();
        configurationBuilder.Properties<ProvisioningState>().HaveConversion<string>();
        configurationBuilder.Properties<VoucherStatus>().HaveConversion<string>();
        configurationBuilder.Properties<VoucherStatusReason>().HaveConversion<string>();
        configurationBuilder.Properties<OperationType>().HaveConversion<string>();
        configurationBuilder.Properties<OperationState>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(e =>
        {
            e.ToTable("admin");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Username).HasColumnName("username");
            e.Property(x => x.PasswordHash).HasColumnName("password_hash");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<AuthToken>(e =>
        {
            e.ToTable("auth_tokens");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.AdminId).HasColumnName("admin_id");
            e.Property(x => x.TokenHash).HasColumnName("token_hash");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.HasOne<Admin>().WithMany().HasForeignKey(x => x.AdminId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Batch>(e =>
        {
            e.ToTable("batches");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ClientRequestId).HasColumnName("client_request_id");
            e.Property(x => x.RouterId).HasColumnName("router_id");
            e.Property(x => x.PlanVersionId).HasColumnName("plan_version_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.Property(x => x.CodePrefix).HasColumnName("code_prefix");
            e.Property(x => x.CodeLength).HasColumnName("code_length");
            e.Property(x => x.Charset).HasColumnName("charset");
            e.Property(x => x.PasswordMode).HasColumnName("password_mode");
            e.Property(x => x.State).HasColumnName("state");
            e.Property(x => x.ErrorCode).HasColumnName("error_code");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.FinishedAt).HasColumnName("finished_at");
            e.HasIndex(x => x.ClientRequestId).IsUnique();
            e.HasIndex(x => new { x.RouterId, x.CreatedAt });
            e.HasOne<PlanVersion>().WithMany().HasForeignKey(x => x.PlanVersionId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Router>().WithMany().HasForeignKey(x => x.RouterId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Operation>(e =>
        {
            e.ToTable("operations");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.RouterId).HasColumnName("router_id");
            e.Property(x => x.Type).HasColumnName("type");
            e.Property(x => x.State).HasColumnName("state");
            e.Property(x => x.ResultJson).HasColumnName("result_json");
            e.Property(x => x.ErrorCode).HasColumnName("error_code");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.FinishedAt).HasColumnName("finished_at");
            e.HasOne<Router>().WithMany().HasForeignKey(x => x.RouterId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Plan>(e =>
        {
            e.ToTable("plans");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.IsImported).HasColumnName("is_imported");
            e.Property(x => x.CurrentVersionId).HasColumnName("current_version_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.ArchivedAt).HasColumnName("archived_at");
            e.HasOne<PlanVersion>().WithMany().HasForeignKey(x => x.CurrentVersionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PlanVersion>(e =>
        {
            e.ToTable("plan_versions");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PlanId).HasColumnName("plan_id");
            e.Property(x => x.VersionNo).HasColumnName("version_no");
            e.Property(x => x.DownloadBps).HasColumnName("download_bps");
            e.Property(x => x.UploadBps).HasColumnName("upload_bps");
            e.Property(x => x.ValiditySeconds).HasColumnName("validity_seconds");
            e.Property(x => x.DataLimitBytes).HasColumnName("data_limit_bytes");
            e.Property(x => x.UptimeLimitSeconds).HasColumnName("uptime_limit_seconds");
            e.Property(x => x.PriceMilli).HasColumnName("price_milli");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.HasIndex(x => new { x.PlanId, x.VersionNo }).IsUnique();
            e.HasOne<Plan>().WithMany().HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Router>(e =>
        {
            e.ToTable("routers");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.Host).HasColumnName("host");
            e.Property(x => x.Port).HasColumnName("port");
            e.Property(x => x.UseTls).HasColumnName("use_tls");
            e.Property(x => x.TlsFingerprint).HasColumnName("tls_fingerprint");
            e.Property(x => x.Username).HasColumnName("username");
            e.Property(x => x.PasswordEnc).HasColumnName("password_enc");
            e.Property(x => x.UmCustomer).HasColumnName("um_customer");
            e.Property(x => x.RosVersion).HasColumnName("ros_version");
            e.Property(x => x.ClockOffsetSeconds).HasColumnName("clock_offset_seconds");
            e.Property(x => x.LastConnectedAt).HasColumnName("last_connected_at");
            e.Property(x => x.LastErrorCode).HasColumnName("last_error_code");
            e.Property(x => x.LastRefreshAt).HasColumnName("last_refresh_at");
            e.Property(x => x.ArchivedAt).HasColumnName("archived_at");
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<RouterProfile>(e =>
        {
            e.ToTable("router_profiles");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.RouterId).HasColumnName("router_id");
            e.Property(x => x.PlanVersionId).HasColumnName("plan_version_id");
            e.Property(x => x.ProfileName).HasColumnName("profile_name");
            e.Property(x => x.LimitationName).HasColumnName("limitation_name");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.VerifiedAt).HasColumnName("verified_at");
            e.HasIndex(x => new { x.RouterId, x.PlanVersionId }).IsUnique();
            e.HasIndex(x => new { x.RouterId, x.ProfileName }).IsUnique();
            e.HasOne<PlanVersion>().WithMany().HasForeignKey(x => x.PlanVersionId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Router>().WithMany().HasForeignKey(x => x.RouterId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Settings>(e =>
        {
            e.ToTable("settings", t => t.HasCheckConstraint("CK_settings_single_row", "id = 1"));
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.NetworkName).HasColumnName("network_name");
            e.Property(x => x.CurrencyCode).HasColumnName("currency_code");
        });

        modelBuilder.Entity<Voucher>(e =>
        {
            e.ToTable("vouchers");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.RouterId).HasColumnName("router_id");
            e.Property(x => x.PlanVersionId).HasColumnName("plan_version_id");
            e.Property(x => x.BatchId).HasColumnName("batch_id");
            e.Property(x => x.Username).HasColumnName("username");
            e.Property(x => x.UsernameKey).HasColumnName("username_key");
            e.Property(x => x.PasswordEnc).HasColumnName("password_enc");
            e.Property(x => x.ProvisioningState).HasColumnName("provisioning_state");
            e.Property(x => x.SendAttemptedAt).HasColumnName("send_attempted_at");
            e.Property(x => x.FailureCode).HasColumnName("failure_code");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.StatusReason).HasColumnName("status_reason");
            e.Property(x => x.StatusReadAt).HasColumnName("status_read_at");
            e.Property(x => x.FirstLoginAt).HasColumnName("first_login_at");
            e.Property(x => x.UsedBytes).HasColumnName("used_bytes");
            e.Property(x => x.UsedSeconds).HasColumnName("used_seconds");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.HasIndex(x => new { x.BatchId, x.ProvisioningState });
            e.HasIndex(x => x.CreatedAt);
            e.HasIndex(x => x.PlanVersionId);
            e.HasIndex(x => new { x.RouterId, x.UsernameKey }).IsUnique().HasFilter("deleted_at IS NULL");
            e.HasIndex(x => new { x.RouterId, x.Status, x.Id });
            e.HasIndex(x => x.UsernameKey);
            e.HasOne<Batch>().WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<PlanVersion>().WithMany().HasForeignKey(x => x.PlanVersionId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Router>().WithMany().HasForeignKey(x => x.RouterId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private sealed class UnixMillisecondsConverter() : ValueConverter<DateTimeOffset, long>(
        value => value.ToUnixTimeMilliseconds(),
        value => DateTimeOffset.FromUnixTimeMilliseconds(value));
}
