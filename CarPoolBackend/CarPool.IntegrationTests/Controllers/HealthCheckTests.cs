using System.Net;
using CarPool.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace CarPool.IntegrationTests.Controllers;

public class HealthCheckTests : BaseIntegrationTest
{
    public HealthCheckTests(CarPoolWebApplicationFactory<CarPool.Program> factory) : base(factory) { }

    [Fact]
    public async Task HealthCheck_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ApiVersionCheck_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/version/min-supported-version?currentVersion=1.0.0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ApiHealthCheck_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}