using Moq;
using Pulse.Application.DTOs.Monitors;
using Pulse.Application.Interfaces;
using Pulse.Application.Services;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.UnitTests.Services;

public class MonitorServiceTests
{
    private readonly Mock<IMonitorRepository> _repositoryMock;
    private readonly MonitorService _service;

    public MonitorServiceTests()
    {
        _repositoryMock = new Mock<IMonitorRepository>();
        _service = new MonitorService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllMonitors()
    {
        // Arrange
        var monitors = new List<MonitorEntity>
        {
            new("Production API", "https://api.example.com"),
            new("Frontend", "https://app.example.com")
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(monitors);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Production API", result[0].Name);
        Assert.Equal("Frontend", result[1].Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMonitorExists_ReturnsMonitor()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Production API",
            "https://api.example.com");

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                monitor.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(monitor);

        // Act
        var result = await _service.GetByIdAsync(monitor.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(monitor.Id, result.Id);
        Assert.Equal(monitor.Name, result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMonitorDoesNotExist_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((MonitorEntity?)null);

        // Act
        var result = await _service.GetByIdAsync(id);

        // Assert
        Assert.Null(result);
    }


    [Fact]
    public async Task CreateAsync_CreatesAndReturnsMonitor()
    {
        // Arrange
        var request = new CreateMonitorRequest(
            "Production API",
            "https://api.example.com",
            60,
            10,
            200);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.TargetUrl, result.TargetUrl);

        _repositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<MonitorEntity>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenMonitorExists_UpdatesMonitor()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Old API",
            "https://old.example.com");

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                monitor.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(monitor);

        var request = new UpdateMonitorRequest(
            "Updated API",
            "https://updated.example.com",
            120,
            15,
            204,
            false);

        // Act
        var result = await _service.UpdateAsync(monitor.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated API", result.Name);
        Assert.Equal("https://updated.example.com", result.TargetUrl);
        Assert.Equal(120, result.CheckIntervalSeconds);
        Assert.Equal(15, result.TimeoutSeconds);
        Assert.Equal(204, result.ExpectedStatusCode);
        Assert.False(result.IsEnabled);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenMonitorDoesNotExist_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((MonitorEntity?)null);

        var request = new UpdateMonitorRequest(
            "Updated API",
            "https://updated.example.com",
            60,
            10,
            200,
            true);

        // Act
        var result = await _service.UpdateAsync(id, request);

        // Assert
        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenMonitorExists_DeletesMonitor()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Production API",
            "https://api.example.com");

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                monitor.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(monitor);

        // Act
        var result = await _service.DeleteAsync(monitor.Id);

        // Assert
        Assert.True(result);

        _repositoryMock.Verify(
            r => r.Remove(monitor),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenMonitorDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((MonitorEntity?)null);

        // Act
        var result = await _service.DeleteAsync(id);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            r => r.Remove(It.IsAny<MonitorEntity>()),
            Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

}
