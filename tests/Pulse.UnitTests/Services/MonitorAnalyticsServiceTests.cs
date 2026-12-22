using Moq;
using Pulse.Application.DTOs.Analytics;
using Pulse.Application.Interfaces;
using Pulse.Application.Services;
using Pulse.Core.Entities;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.UnitTests.Services;

public class MonitorAnalyticsServiceTests
{
    private readonly Mock<IMonitorRepository> _monitorRepositoryMock;
    private readonly Mock<IMonitorCheckRepository> _checkRepositoryMock;
    private readonly MonitorAnalyticsService _service;

    public MonitorAnalyticsServiceTests()
    {
        _monitorRepositoryMock = new Mock<IMonitorRepository>();
        _checkRepositoryMock = new Mock<IMonitorCheckRepository>();

        _service = new MonitorAnalyticsService(
            _monitorRepositoryMock.Object,
            _checkRepositoryMock.Object);
    }

    [Fact]
    public async Task GetHistoryAsync_WhenMonitorExists_ReturnsMappedChecks()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Production API",
            "https://api.example.com");

        var now = DateTime.UtcNow;

        var checks = new List<MonitorCheck>
        {
            new(monitor.Id, true, 200, 450, now.AddMinutes(-2)),
            new(monitor.Id, false, 500, 700, now.AddMinutes(-1))
        };

        var query = new MonitorCheckHistoryQuery(
            now.AddHours(-1),
            now,
            100);

        _monitorRepositoryMock
            .Setup(r => r.GetByIdAsync(
                monitor.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(monitor);

        _checkRepositoryMock
            .Setup(r => r.GetHistoryAsync(
                monitor.Id,
                query.FromUtc,
                query.ToUtc,
                query.Limit,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(checks);

        // Act
        var result = await _service.GetHistoryAsync(
            monitor.Id,
            query);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(checks[0].Id, result[0].Id);
        Assert.Equal(checks[1].Id, result[1].Id);
        Assert.Equal(200, result[0].StatusCode);
        Assert.True(result[0].IsSuccessful);
        Assert.False(result[1].IsSuccessful);
    }

    [Fact]
    public async Task GetHistoryAsync_WhenMonitorDoesNotExist_ThrowsKeyNotFoundException()
    {
        // Arrange
        var monitorId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        _monitorRepositoryMock
            .Setup(r => r.GetByIdAsync(
                monitorId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((MonitorEntity?)null);

        var query = new MonitorCheckHistoryQuery(
            now.AddHours(-1),
            now,
            100);

        // Act
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetHistoryAsync(monitorId, query));

        // Assert
        Assert.Equal("Monitor not found.", exception.Message);

        _checkRepositoryMock.Verify(
            r => r.GetHistoryAsync(
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetHistoryAsync_WhenLimitIsInvalid_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var monitorId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var query = new MonitorCheckHistoryQuery(
            now.AddHours(-1),
            now,
            501);

        // Act
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _service.GetHistoryAsync(monitorId, query));

        // Assert
        _monitorRepositoryMock.Verify(
            r => r.GetByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetHistoryAsync_WhenDateRangeIsInvalid_ThrowsArgumentException()
    {
        // Arrange
        var monitorId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var query = new MonitorCheckHistoryQuery(
            now,
            now.AddHours(-1),
            100);

        // Act
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetHistoryAsync(monitorId, query));
    }

    [Fact]
    public async Task GetAnalyticsAsync_WhenMonitorExists_ReturnsAnalytics()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Production API",
            "https://api.example.com");

        var now = DateTime.UtcNow;
        var fromUtc = now.AddHours(-24);

        var analytics = new MonitorAnalyticsResponse(
            monitor.Id,
            10,
            8,
            2,
            80.0,
            500.5,
            200,
            900);

        _monitorRepositoryMock
            .Setup(r => r.GetByIdAsync(
                monitor.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(monitor);

        _checkRepositoryMock
            .Setup(r => r.GetAnalyticsAsync(
                monitor.Id,
                fromUtc,
                now,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(analytics);

        // Act
        var result = await _service.GetAnalyticsAsync(
            monitor.Id,
            fromUtc,
            now);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.TotalChecks);
        Assert.Equal(8, result.SuccessfulChecks);
        Assert.Equal(2, result.FailedChecks);
        Assert.Equal(80.0, result.UptimePercentage);
        Assert.Equal(500.5, result.AverageResponseTimeMs);
        Assert.Equal(200, result.MinResponseTimeMs);
        Assert.Equal(900, result.MaxResponseTimeMs);
    }

    [Fact]
    public async Task GetAnalyticsAsync_WhenNoChecksExist_ReturnsEmptyAnalytics()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "New API",
            "https://new.example.com");

        var now = DateTime.UtcNow;
        var fromUtc = now.AddHours(-24);

        _monitorRepositoryMock
            .Setup(r => r.GetByIdAsync(
                monitor.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(monitor);

        _checkRepositoryMock
            .Setup(r => r.GetAnalyticsAsync(
                monitor.Id,
                fromUtc,
                now,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((MonitorAnalyticsResponse?)null);

        // Act
        var result = await _service.GetAnalyticsAsync(
            monitor.Id,
            fromUtc,
            now);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(0, result.TotalChecks);
        Assert.Equal(0, result.SuccessfulChecks);
        Assert.Equal(0, result.FailedChecks);
        Assert.Null(result.UptimePercentage);
        Assert.Null(result.AverageResponseTimeMs);
        Assert.Null(result.MinResponseTimeMs);
        Assert.Null(result.MaxResponseTimeMs);
    }

    [Fact]
    public async Task GetAnalyticsAsync_WhenMonitorDoesNotExist_ReturnsNull()
    {
        // Arrange
        var monitorId = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var fromUtc = now.AddHours(-24);

        _monitorRepositoryMock
            .Setup(r => r.GetByIdAsync(
                monitorId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((MonitorEntity?)null);

        // Act
        var result = await _service.GetAnalyticsAsync(
            monitorId,
            fromUtc,
            now);

        // Assert
        Assert.Null(result);

        _checkRepositoryMock.Verify(
            r => r.GetAnalyticsAsync(
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAnalyticsAsync_WhenDateRangeIsNotUtc_ThrowsArgumentException()
    {
        // Arrange
        var monitorId = Guid.NewGuid();

        var fromUtc = DateTime.SpecifyKind(
            DateTime.UtcNow.AddHours(-1),
            DateTimeKind.Unspecified);

        var toUtc = DateTime.UtcNow;

        // Act
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetAnalyticsAsync(
                monitorId,
                fromUtc,
                toUtc));
    }

    [Fact]
    public async Task GetAnalyticsAsync_WhenMonitorIdIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var now = DateTime.UtcNow;

        // Act
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetAnalyticsAsync(
                Guid.Empty,
                now.AddHours(-1),
                now));
    }
}
