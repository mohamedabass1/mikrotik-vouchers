using System.Net;
using Vouchers.Tests.Support;

namespace Vouchers.Tests;

public sealed class HealthAndOpenApiTests : IDisposable
{
    private readonly ApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Health_is_anonymous()
    {
        var response = await _factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task OpenApi_requires_a_token_and_lists_every_endpoint()
    {
        await _factory.CreateAdminAsync();
        var anonymous = await _factory.CreateClient().GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        var document = await (await _factory.CreateSignedInClientAsync()).GetStringAsync("/openapi/v1.json");

        foreach (var path in new[] { "/health", "/api/v1/auth/login", "/api/v1/auth/logout", "/api/v1/auth/password" })
            Assert.Contains($"\"{path}\"", document);
    }
}
