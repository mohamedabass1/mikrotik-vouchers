using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vouchers.Api.Data.Entities;
using Vouchers.Api.Security;
using Vouchers.Tests.Support;

namespace Vouchers.Tests;

public sealed class SecretProtectionTests : IDisposable
{
    private const string Secret = "router-p4ssword-that-must-not-leak";
    private readonly ApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public void Secrets_survive_a_restart()
    {
        var encrypted = _factory.Services.GetRequiredService<ISecretProtector>().Protect(Secret);
        Assert.DoesNotContain(Secret, encrypted);

        using var restarted = new ApiFactory(_factory.DataFolder);

        Assert.Equal(Secret, restarted.Services.GetRequiredService<ISecretProtector>().Unprotect(encrypted));
        Assert.NotEmpty(Directory.GetFiles(Path.Combine(_factory.DataFolder, "keys"), "*.xml"));
    }

    [Fact]
    public async Task The_raw_database_and_logs_hold_no_plaintext_secret()
    {
        var protector = _factory.Services.GetRequiredService<ISecretProtector>();
        await _factory.WithDbAsync(async db =>
        {
            db.Routers.Add(new Router
            {
                Name = "main", Host = "192.0.2.1", Port = 8729, Username = "api",
                PasswordEnc = protector.Protect(Secret), UmCustomer = "admin",
            });
            await db.SaveChangesAsync();
            return await db.Database.ExecuteSqlRawAsync("PRAGMA wal_checkpoint(TRUNCATE);");
        });

        foreach (var file in Directory.GetFiles(_factory.DataFolder, "vouchers.db*"))
        {
            using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var bytes = new MemoryStream();
            await stream.CopyToAsync(bytes);
            Assert.DoesNotContain(Secret, Encoding.Latin1.GetString(bytes.ToArray()));
        }

        Assert.DoesNotContain(Secret, _factory.Logs.Text);
    }
}
