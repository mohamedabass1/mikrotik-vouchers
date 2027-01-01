using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Extensions.Options;
using Vouchers.Api.Data;

namespace Vouchers.Api.Security;

/// <summary>Encrypts router and voucher passwords before they reach the database.</summary>
public interface ISecretProtector
{
    string Protect(string secret);
    string Unprotect(string protectedSecret);
}

public sealed class SecretProtector(IDataProtectionProvider provider) : ISecretProtector
{
    // Changing this string makes every stored secret unreadable.
    private readonly IDataProtector _protector = provider.CreateProtector("Vouchers.Secrets.v1");

    public string Protect(string secret) => _protector.Protect(secret);

    public string Unprotect(string protectedSecret) => _protector.Unprotect(protectedSecret);
}

public static class SecretProtectionServices
{
    public static IServiceCollection AddSecretProtection(this IServiceCollection services)
    {
        // A fixed application name: the default depends on the install path, which would break a restore elsewhere.
        services.AddDataProtection().SetApplicationName("Vouchers");

        // The key ring lives in the data folder, so one folder holds everything to back up.
        // Deliberately not DPAPI: machine-bound keys would make restore on a new machine fail.
        services.AddOptions<KeyManagementOptions>()
            .Configure<IOptions<DataOptions>, ILoggerFactory>((keys, data, loggers) =>
                keys.XmlRepository = new FileSystemXmlRepository(new DirectoryInfo(data.Value.KeysFolder), loggers));

        services.AddSingleton<ISecretProtector, SecretProtector>();
        return services;
    }
}
