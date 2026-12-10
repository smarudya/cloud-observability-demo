using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CloudObservabilityDemo.Tests;

public sealed class HttpPipelineTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HttpPipelineTests(WebApplicationFactory<Program> factory) => _client = factory.CreateClient();

    [Theory]
    [InlineData("/health")]
    [InlineData("/ready")]
    public async Task Probes_Return_Ok(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Correlation_Id_Is_Echoed_On_Failures_Too()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/fail?statusCode=503");
        request.Headers.Add("X-Correlation-ID", "incident-drill-7");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("incident-drill-7", response.Headers.GetValues("X-Correlation-ID").Single());
    }

    [Fact]
    public async Task Security_Headers_Are_Present()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
    }
}
