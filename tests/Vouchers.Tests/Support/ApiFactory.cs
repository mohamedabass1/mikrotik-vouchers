using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Vouchers.Api.Data;
using Vouchers.Api.Features.Auth;

namespace Vouchers.Tests.Support;

/// <summary>The real application on a temporary SQLite file, with a controllable clock and captured logs.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string Username = "admin";
    public const string Password = "correct-horse-battery";

    private readonly bool _ownsFolder;

    public ApiFactory() : this(null) { }

    internal ApiFactory(string? dataFolder)
    {
        _ownsFolder = dataFolder is null;
        DataFolder = dataFolder ?? Path.Combine(Path.GetTempPath(), "vouchers-tests", Guid.NewGuid().ToString("N"));
    }

    public string DataFolder { get; }
    public ManualTimeProvider Clock { get; } = new();
    public CapturingLoggerProvider Logs { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Data:Path", DataFolder);
        builder.UseSetting("Auth:LoginPermitLimit", "1000");
        builder.ConfigureLogging(logging =>
        {
            logging.AddProvider(Logs);
            logging.AddFilter<CapturingLoggerProvider>(null, LogLevel.Trace);
        });
        builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(Clock));
    }

    public async Task<T> WithDbAsync<T>(Func<VouchersDbContext, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<VouchersDbContext>());
    }

    public async Task CreateAdminAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AuthService>()
            .CreateAdminAsync(Username, Password, CancellationToken.None);
    }

    public static Task<HttpResponseMessage> LoginAsync(HttpClient client, string password = Password) =>
        client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(Username, password));

    /// <summary>A client holding a fresh token. The admin must already exist.</summary>
    public async Task<HttpClient> CreateSignedInClientAsync()
    {
        var client = CreateClient();
        var response = await LoginAsync(client);
        response.EnsureSuccessStatusCode();
        var login = (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
        return client;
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
