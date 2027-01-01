using Microsoft.EntityFrameworkCore;
using Vouchers.Api.Data.Entities;
using Vouchers.Tests.Support;

namespace Vouchers.Tests;

public sealed class SchemaTests : IDisposable
{
    private readonly ApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public Task Migration_applies_to_an_empty_file() => _factory.WithDbAsync(async db =>
    {
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        Assert.Equal(0, await db.Vouchers.CountAsync());
        return true;
    });

    // The first migration was written by hand. If this fails, see README "Regenerate the first migration".
    [Fact]
    public Task Model_matches_the_migrations() => _factory.WithDbAsync(db =>
    {
        Assert.False(db.Database.HasPendingModelChanges());
        return Task.FromResult(true);
    });

    [Fact]
    public Task Unique_indexes_are_enforced() => _factory.WithDbAsync(async db =>
    {
        db.Routers.Add(NewRouter("main"));
        await db.SaveChangesAsync();
        db.Routers.Add(NewRouter("main"));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        return true;
    });

    [Fact]
    public Task Deleting_a_referenced_row_is_restricted() => _factory.WithDbAsync(async db =>
    {
        var (router, version) = await SeedAsync(db);
        db.Vouchers.Add(NewVoucher(router, version, "abc"));
        await db.SaveChangesAsync();

        // Bypass change tracking so that the database itself has to refuse.
        await Assert.ThrowsAnyAsync<Exception>(() => db.Routers.Where(r => r.Id == router).ExecuteDeleteAsync());
        return true;
    });

    [Fact]
    public Task Missing_parent_is_refused() => _factory.WithDbAsync(async db =>
    {
        db.Vouchers.Add(NewVoucher(router: 999, version: 999, "abc"));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        return true;
    });

    [Fact]
    public Task Username_is_unique_per_router_until_the_voucher_is_deleted() => _factory.WithDbAsync(async db =>
    {
        var (router, version) = await SeedAsync(db);
        var first = NewVoucher(router, version, "abc");
        db.Vouchers.Add(first);
        await db.SaveChangesAsync();

        var second = NewVoucher(router, version, "abc");
        db.Vouchers.Add(second);
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        // The refused row is still tracked; free the name before adding another one.
        db.ChangeTracker.Clear();
        await db.Vouchers.Where(v => v.Id == first.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.DeletedAt, (DateTimeOffset?)DateTimeOffset.UtcNow));
        db.Vouchers.Add(NewVoucher(router, version, "abc"));
        await db.SaveChangesAsync();
        Assert.Equal(2, await db.Vouchers.CountAsync());
        return true;
    });

    [Fact]
    public Task Settings_has_a_single_row() => _factory.WithDbAsync(async db =>
    {
        db.Settings.Add(new Settings { Id = 2, NetworkName = "x", CurrencyCode = "YER" });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        return true;
    });

    private static async Task<(long Router, long Version)> SeedAsync(Vouchers.Api.Data.VouchersDbContext db)
    {
        var router = NewRouter("main");
        var plan = new Plan { Name = "Day", CreatedAt = DateTimeOffset.UtcNow };
        db.AddRange(router, plan);
        await db.SaveChangesAsync();

        var version = new PlanVersion { PlanId = plan.Id, VersionNo = 1, ValiditySeconds = 86400, CreatedAt = DateTimeOffset.UtcNow };
        db.Add(version);
        await db.SaveChangesAsync();
        return (router.Id, version.Id);
    }

    private static Router NewRouter(string name) => new()
    {
        Name = name, Host = "192.0.2.1", Port = 8729, Username = "api", PasswordEnc = "x", UmCustomer = "admin",
    };

    private static Voucher NewVoucher(long router, long version, string username) => new()
    {
        RouterId = router, PlanVersionId = version, Username = username, UsernameKey = username,
        CreatedAt = DateTimeOffset.UtcNow,
    };
}
