using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Vouchers.Tests;

public sealed class HealthAndOpenApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_and_openapi_respond()
    {
        var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health")).StatusCode);
        Assert.Contains("/health", await client.GetStringAsync("/openapi/v1.json"));
    }
}
