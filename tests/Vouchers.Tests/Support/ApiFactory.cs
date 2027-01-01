using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Vouchers.Api.Data;

namespace Vouchers.Tests.Support;

/// <summary>The real application on a temporary SQLite file.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly bool _ownsFolder;

    public ApiFactory() : this(null) { }

    public ApiFactory(string? dataFolder)
    {
        _ownsFolder = dataFolder is null;
        DataFolder = dataFolder ?? Path.Combine(Path.GetTempPath(), "vouchers-tests", Guid.NewGuid().ToString("N"));
    }

    public string DataFolder { get; }

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("Data:Path", DataFolder);

    public async Task<T> WithDbAsync<T>(Func<VouchersDbContext, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<VouchersDbContext>());
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing || !_ownsFolder || !Directory.Exists(DataFolder))
            return;

        SqliteConnection.ClearAllPools();
        Directory.Delete(DataFolder, recursive: true);
    }
}
