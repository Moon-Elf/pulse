using System.Net;
using System.Net.Http.Json;
using Pulse.Application.DTOs.Monitors;
using Pulse.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pulse.Infrastructure.Persistence;
using Pulse.Application.DTOs.Analytics;
using Pulse.Core.Entities;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.IntegrationTests.Controllers;

public class MonitorsControllerTests
    : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public MonitorsControllerTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateMonitor_WithValidRequest_ReturnsCreated()
    {
        // Arrange
        var request = new CreateMonitorRequest(
            "Integration Test API",
            "https://example.com",
            60,
            10,
            200);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/monitors",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var monitor = await response.Content
            .ReadFromJsonAsync<MonitorResponse>();

        Assert.NotNull(monitor);
        Assert.NotEqual(Guid.Empty, monitor.Id);
        Assert.Equal(request.Name, monitor.Name);
        Assert.Equal(request.TargetUrl, monitor.TargetUrl);
        Assert.True(monitor.IsEnabled);
    }


    [Fact]
    public async Task GetAllMonitors_ReturnsOkWithMonitors()
    {
        // Arrange
        var request = new CreateMonitorRequest(
            "Get All Test API",
            "https://example.com",
            60,
            10,
            200);

        await _client.PostAsJsonAsync("/api/monitors", request);

        // Act
        var response = await _client.GetAsync("/api/monitors");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var monitors = await response.Content
            .ReadFromJsonAsync<List<MonitorResponse>>();

        Assert.NotNull(monitors);
        Assert.Contains(monitors, m => m.Name == "Get All Test API");
    }

    [Fact]
    public async Task GetMonitorById_WhenMonitorExists_ReturnsOk()
    {
        // Arrange
        var request = new CreateMonitorRequest(
            "Get By ID Test API",
            "https://example.com",
            60,
            10,
            200);

        var createResponse = await _client.PostAsJsonAsync(
            "/api/monitors",
            request);

        var createdMonitor = await createResponse.Content
            .ReadFromJsonAsync<MonitorResponse>();

        Assert.NotNull(createdMonitor);

        // Act
        var response = await _client.GetAsync(
            $"/api/monitors/{createdMonitor.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var monitor = await response.Content
            .ReadFromJsonAsync<MonitorResponse>();

        Assert.NotNull(monitor);
        Assert.Equal(createdMonitor.Id, monitor.Id);
        Assert.Equal(request.Name, monitor.Name);
    }


    [Fact]
    public async Task UpdateMonitor_WhenMonitorExists_ReturnsOkWithUpdatedMonitor()
    {
        // Arrange
        var createRequest = new CreateMonitorRequest(
            "Original API",
            "https://example.com",
            60,
            10,
            200);

        var createResponse = await _client.PostAsJsonAsync(
            "/api/monitors",
            createRequest);

        var createdMonitor = await createResponse.Content
            .ReadFromJsonAsync<MonitorResponse>();

        Assert.NotNull(createdMonitor);

        var updateRequest = new UpdateMonitorRequest(
            "Updated API",
            "https://updated.example.com",
            120,
            15,
            204,
            false);

        // Act
        var response = await _client.PutAsJsonAsync(
            $"/api/monitors/{createdMonitor.Id}",
            updateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updatedMonitor = await response.Content
            .ReadFromJsonAsync<MonitorResponse>();

        Assert.NotNull(updatedMonitor);
        Assert.Equal("Updated API", updatedMonitor.Name);
        Assert.Equal("https://updated.example.com", updatedMonitor.TargetUrl);
        Assert.Equal(120, updatedMonitor.CheckIntervalSeconds);
        Assert.False(updatedMonitor.IsEnabled);
    }

    [Fact]
    public async Task UpdateMonitor_WhenMonitorDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();

        var request = new UpdateMonitorRequest(
            "Missing API",
            "https://example.com",
            60,
            10,
            200,
            true);

        // Act
        var response = await _client.PutAsJsonAsync(
            $"/api/monitors/{id}",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteMonitor_WhenMonitorExists_ReturnsNoContent()
    {
        // Arrange
        var createRequest = new CreateMonitorRequest(
            "Delete Test API",
            "https://example.com",
            60,
            10,
            200);

        var createResponse = await _client.PostAsJsonAsync(
            "/api/monitors",
            createRequest);

        var createdMonitor = await createResponse.Content
            .ReadFromJsonAsync<MonitorResponse>();

        Assert.NotNull(createdMonitor);

        // Act
        var deleteResponse = await _client.DeleteAsync(
            $"/api/monitors/{createdMonitor.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // Verify that the monitor is actually gone.
        var getResponse = await _client.GetAsync(
            $"/api/monitors/{createdMonitor.Id}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }


    [Fact]
    public async Task GetMonitorCheckHistory_WhenChecksExist_ReturnsHistory()
    {
        // Arrange
        var createRequest = new CreateMonitorRequest(
            "Analytics History API",
            "https://example.com",
            60,
            10,
            200);

        var createResponse = await _client.PostAsJsonAsync(
            "/api/monitors",
            createRequest);

        var monitor = await createResponse.Content
            .ReadFromJsonAsync<MonitorResponse>();

        Assert.NotNull(monitor);

        var now = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<PulseDbContext>();

            dbContext.MonitorChecks.AddRange(
                new MonitorCheck(
                    monitor.Id,
                    true,
                    200,
                    450,
                    now.AddMinutes(-2)),
                new MonitorCheck(
                    monitor.Id,
                    false,
                    500,
                    700,
                    now.AddMinutes(-1)));

            await dbContext.SaveChangesAsync();
        }

        var fromUtc = Uri.EscapeDataString(
            now.AddHours(-1).ToString("O"));

        var toUtc = Uri.EscapeDataString(
            now.AddMinutes(1).ToString("O"));

        // Act
        var response = await _client.GetAsync(
            $"/api/monitors/{monitor.Id}/checks?fromUtc={fromUtc}&toUtc={toUtc}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = System.Text.Json.JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var items = json.RootElement.GetProperty("items");

        Assert.Equal(2, items.GetArrayLength());
        Assert.Equal(2, json.RootElement.GetProperty("totalCount").GetInt32());

        // History should be newest first.
        Assert.Equal(
            700,
            items[0].GetProperty("responseTimeMs").GetInt64());

        Assert.Equal(
            450,
            items[1].GetProperty("responseTimeMs").GetInt64());
    }

    [Fact]
    public async Task GetMonitorAnalytics_WhenChecksExist_ReturnsCalculatedAnalytics()
    {
        // Arrange
        var createRequest = new CreateMonitorRequest(
            "Analytics Summary API",
            "https://example.com",
            60,
            10,
            200);

        var createResponse = await _client.PostAsJsonAsync(
            "/api/monitors",
            createRequest);

        var monitor = await createResponse.Content
            .ReadFromJsonAsync<MonitorResponse>();

        Assert.NotNull(monitor);

        var now = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<PulseDbContext>();

            dbContext.MonitorChecks.AddRange(
                new MonitorCheck(
                    monitor.Id,
                    true,
                    200,
                    400,
                    now.AddMinutes(-3)),
                new MonitorCheck(
                    monitor.Id,
                    true,
                    200,
                    600,
                    now.AddMinutes(-2)),
                new MonitorCheck(
                    monitor.Id,
                    false,
                    500,
                    800,
                    now.AddMinutes(-1)));

            await dbContext.SaveChangesAsync();
        }

        // Act
        var response = await _client.GetAsync(
            $"/api/monitors/{monitor.Id}/analytics");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var analytics = await response.Content
            .ReadFromJsonAsync<MonitorAnalyticsResponse>();

        Assert.NotNull(analytics);
        Assert.Equal(3, analytics.TotalChecks);
        Assert.Equal(2, analytics.SuccessfulChecks);
        Assert.Equal(1, analytics.FailedChecks);
        Assert.Equal(66.67, analytics.UptimePercentage);
        Assert.Equal(500, analytics.AverageResponseTimeMs);
        Assert.Equal(400, analytics.MinResponseTimeMs);
        Assert.Equal(600, analytics.MaxResponseTimeMs);
    }

    [Fact]
    public async Task GetMonitorAnalytics_WhenMonitorDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var monitorId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync(
            $"/api/monitors/{monitorId}/analytics");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    public async Task InitializeAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<PulseDbContext>();

        await dbContext.Database.ExecuteSqlRawAsync(
            """
        TRUNCATE TABLE
            "incidents",
            "monitor_checks",
            "monitors"
        CASCADE;
        """);
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }


    [Fact]
    public async Task CreateMonitor_WithInvalidUrl_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateMonitorRequest(
            "Invalid URL API",
            "ftp://example.com",
            60,
            10,
            200);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/monitors",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateMonitor_WithInvalidInterval_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateMonitorRequest(
            "Invalid Interval API",
            "https://example.com",
            10,
            10,
            200);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/monitors",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateMonitor_WithEmptyName_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateMonitorRequest(
            "",
            "https://example.com",
            60,
            10,
            200);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/monitors",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateMonitor_WithInvalidTimeout_ReturnsBadRequest()
    {
        // Arrange
        var id = Guid.NewGuid();

        var request = new UpdateMonitorRequest(
            "Invalid Timeout API",
            "https://example.com",
            60,
            100,
            200,
            true);

        // Act
        var response = await _client.PutAsJsonAsync(
            $"/api/monitors/{id}",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetMonitorById_WhenMonitorDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync(
            $"/api/monitors/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


}
