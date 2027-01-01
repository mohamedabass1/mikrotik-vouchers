using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Vouchers.Api.Features.Auth;
using Vouchers.Tests.Support;

namespace Vouchers.Tests;

public sealed class AuthTests : IDisposable
{
    private const string NewPassword = "another-long-password";
    private readonly ApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task There_is_no_default_account()
    {
        var client = _factory.CreateClient();

        await AssertProblemAsync(await ApiFactory.LoginAsync(client), HttpStatusCode.Unauthorized, "auth.invalid_credentials");
        Assert.Equal(0, await _factory.WithDbAsync(db => db.Admins.CountAsync()));
    }

    [Theory]
    [InlineData("admin", "wrong-password")]
    [InlineData("someone", ApiFactory.Password)]
    public async Task Wrong_credentials_are_refused(string username, string password)
    {
        await _factory.CreateAdminAsync();

        var response = await _factory.CreateClient()
            .PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(username, password));

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "auth.invalid_credentials");
    }

    [Fact]
    public async Task A_missing_or_unknown_token_is_refused()
    {
        var client = _factory.CreateClient();
        await AssertProblemAsync(await client.PostAsync("/api/v1/auth/logout", null), HttpStatusCode.Unauthorized, "auth.unauthorized");

        client.DefaultRequestHeaders.Authorization = new("Bearer", "not-a-token");
        await AssertProblemAsync(await client.PostAsync("/api/v1/auth/logout", null), HttpStatusCode.Unauthorized, "auth.unauthorized");
    }

    [Fact]
    public async Task An_expired_token_is_refused()
    {
        await _factory.CreateAdminAsync();
        var client = await _factory.CreateSignedInClientAsync();

        _factory.Clock.Advance(TimeSpan.FromHours(13));

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/openapi/v1.json")).StatusCode);
    }

    [Fact]
    public async Task Logout_revokes_only_that_token()
    {
        await _factory.CreateAdminAsync();
        var first = await _factory.CreateSignedInClientAsync();
        var second = await _factory.CreateSignedInClientAsync();

        Assert.Equal(HttpStatusCode.NoContent, (await first.PostAsync("/api/v1/auth/logout", null)).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await first.GetAsync("/openapi/v1.json")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await second.GetAsync("/openapi/v1.json")).StatusCode);
    }

    [Fact]
    public async Task Password_change_revokes_every_token()
    {
        await _factory.CreateAdminAsync();
        var first = await _factory.CreateSignedInClientAsync();
        var second = await _factory.CreateSignedInClientAsync();

        var response = await first.PostAsJsonAsync("/api/v1/auth/password",
            new ChangePasswordRequest(ApiFactory.Password, NewPassword));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await first.GetAsync("/openapi/v1.json")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await second.GetAsync("/openapi/v1.json")).StatusCode);
        var client = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await ApiFactory.LoginAsync(client)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await ApiFactory.LoginAsync(client, NewPassword)).StatusCode);
    }

    [Fact]
    public async Task Password_change_needs_the_current_password_and_a_long_new_one()
    {
        await _factory.CreateAdminAsync();
        var client = await _factory.CreateSignedInClientAsync();

        await AssertProblemAsync(
            await client.PostAsJsonAsync("/api/v1/auth/password", new ChangePasswordRequest("wrong-password", NewPassword)),
            HttpStatusCode.BadRequest, "auth.wrong_password");
        await AssertProblemAsync(
            await client.PostAsJsonAsync("/api/v1/auth/password", new ChangePasswordRequest(ApiFactory.Password, "short")),
            HttpStatusCode.BadRequest, "request.invalid");
    }

    [Fact]
    public async Task Repeated_logins_are_throttled()
    {
        await _factory.CreateAdminAsync();
        using var limited = _factory.WithWebHostBuilder(b => b.UseSetting("Auth:LoginPermitLimit", "3"));
        var client = limited.CreateClient();

        for (var i = 0; i < 3; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await ApiFactory.LoginAsync(client, "wrong-password")).StatusCode);

        // Even the right password is refused until the window ends.
        await AssertProblemAsync(await ApiFactory.LoginAsync(client), HttpStatusCode.TooManyRequests, "auth.throttled");
    }

    [Fact]
    public async Task Only_hashes_are_stored_and_nothing_secret_is_logged()
    {
        await _factory.CreateAdminAsync();
        var client = await _factory.CreateSignedInClientAsync();
        var token = client.DefaultRequestHeaders.Authorization!.Parameter!;

        var stored = await _factory.WithDbAsync(async db => (
            Password: (await db.Admins.SingleAsync()).PasswordHash,
            Token: (await db.AuthTokens.SingleAsync()).TokenHash));

        Assert.DoesNotContain(ApiFactory.Password, stored.Password);
        Assert.NotEqual(token, stored.Token);
        Assert.DoesNotContain(ApiFactory.Password, _factory.Logs.Text);
        Assert.DoesNotContain(token, _factory.Logs.Text);
    }

    [Fact]
    public async Task Admin_command_creates_once_and_resets()
    {
        var output = new StringWriter();
        Task<int> Run(string password, params string[] args) =>
            AdminCommand.RunAsync(_factory.Services, args, output, _ => password);

        Assert.Equal(1, await Run("short", "admin", "create", ApiFactory.Username));
        Assert.Equal(1, await Run(NewPassword, "admin", "reset-password"));
        Assert.Equal(0, await Run(ApiFactory.Password, "admin", "create", ApiFactory.Username));
        Assert.Equal(1, await Run(ApiFactory.Password, "admin", "create", "second"));
        var signedIn = await _factory.CreateSignedInClientAsync();

        Assert.Equal(0, await Run(NewPassword, "admin", "reset-password"));

        Assert.Equal(HttpStatusCode.Unauthorized, (await signedIn.GetAsync("/openapi/v1.json")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await ApiFactory.LoginAsync(_factory.CreateClient(), NewPassword)).StatusCode);
        Assert.Equal(2, await Run(NewPassword, "admin", "unknown"));
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(code, body.RootElement.GetProperty("code").GetString());
    }
}
