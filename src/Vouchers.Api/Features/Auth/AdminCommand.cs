using System.Text;

namespace Vouchers.Api.Features.Auth;

/// <summary>
/// Console commands run on the server: <c>admin create &lt;username&gt;</c> and <c>admin reset-password</c>.
/// There is deliberately no setup endpoint that anyone on the network could claim first.
/// </summary>
public static class AdminCommand
{
    private const string Usage = "Usage: admin create <username> | admin reset-password";

    public static bool Matches(string[] args) => args.Length > 0 && args[0] == "admin";

    public static async Task<int> RunAsync(
        IServiceProvider services, string[] args, TextWriter output, Func<string, string?> readPassword)
    {
        var create = args is ["admin", "create", _];
        if (!create && args is not ["admin", "reset-password"])
        {
            output.WriteLine(Usage);
            return 2;
        }

        if (create && (string.IsNullOrWhiteSpace(args[2]) || args[2].Length > 64))
        {
            output.WriteLine("The username must be 1 to 64 characters.");
            return 1;
        }

        var password = readPassword("New password: ");
        if (password is null || password.Length is < AuthOptions.MinPasswordLength or > AuthOptions.MaxPasswordLength)
        {
            output.WriteLine($"The password must be {AuthOptions.MinPasswordLength} to {AuthOptions.MaxPasswordLength} characters.");
            return 1;
        }

        if (readPassword("Repeat password: ") != password)
        {
            output.WriteLine("The passwords do not match.");
            return 1;
        }

        await using var scope = services.CreateAsyncScope();
        var auth = scope.ServiceProvider.GetRequiredService<AuthService>();

        if (create)
        {
            var created = await auth.CreateAdminAsync(args[2], password, CancellationToken.None);
            output.WriteLine(created ? "Admin created." : "An admin already exists. Use: admin reset-password");
            return created ? 0 : 1;
        }

        var reset = await auth.ResetPasswordAsync(password, CancellationToken.None);
        output.WriteLine(reset ? "Password reset. All tokens were revoked." : "No admin exists. Use: admin create <username>");
        return reset ? 0 : 1;
    }

    /// <summary>Reads without echo. Redirected input is read line by line.</summary>
    public static string? ReadHidden(string prompt)
    {
        Console.Write(prompt);
        if (Console.IsInputRedirected)
            return Console.ReadLine();

        var text = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
                break;

            if (key.Key == ConsoleKey.Backspace)
            {
                if (text.Length > 0)
                    text.Length--;
            }
            else if (key.KeyChar != '\0')
            {
                text.Append(key.KeyChar);
            }
        }

        Console.WriteLine();
        return text.ToString();
    }
}
