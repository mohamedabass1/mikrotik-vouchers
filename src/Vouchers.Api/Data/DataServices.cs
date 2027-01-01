using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Vouchers.Api.Data;

public static class DataServices
{
    public static IServiceCollection AddVouchersData(this IServiceCollection services)
    {
        services.AddOptions<DataOptions>()
            .BindConfiguration(DataOptions.Section)
            .PostConfigure<IHostEnvironment>((options, environment) =>
                options.Path = System.IO.Path.GetFullPath(options.Path, environment.ContentRootPath));

        services.AddDbContext<VouchersDbContext>((provider, db) =>
        {
            var options = provider.GetRequiredService<IOptions<DataOptions>>().Value;
            db.UseSqlite(new SqliteConnectionStringBuilder
            {
                DataSource = options.DatabaseFile,
                ForeignKeys = true,
            }.ToString());
        });

        return services;
    }

    /// <summary>Creates the data folder, backs up an existing database, applies migrations and enables WAL.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<DataOptions>>().Value;
        var db = scope.ServiceProvider.GetRequiredService<VouchersDbContext>();

        Directory.CreateDirectory(options.Path);
        var existed = File.Exists(options.DatabaseFile);

        if ((await db.Database.GetPendingMigrationsAsync()).Any())
        {
            if (existed)
                await BackupAsync(db, options);
            await db.Database.MigrateAsync();
        }

        // Persistent: stored in the database file.
        await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");
    }

    // SQLite's online backup; copying a live database file is not safe.
    private static async Task BackupAsync(VouchersDbContext db, DataOptions options)
    {
        Directory.CreateDirectory(options.BackupsFolder);
        var file = System.IO.Path.Combine(options.BackupsFolder,
            $"pre-migration-{DateTime.UtcNow:yyyyMMdd-HHmmssfff}.db");

        await db.Database.OpenConnectionAsync();
        await using var target = new SqliteConnection(
            new SqliteConnectionStringBuilder { DataSource = file, Pooling = false }.ToString());
        await target.OpenAsync();
        ((SqliteConnection)db.Database.GetDbConnection()).BackupDatabase(target);
        await db.Database.CloseConnectionAsync();
    }
}
