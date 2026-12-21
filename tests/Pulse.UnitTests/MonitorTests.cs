
using Pulse.Core.Entities;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.UnitTests.Entities;

public class MonitorTests
{
    [Fact]
    public void Constructor_WithValidArguments_CreatesMonitor()
    {
        // Arrange & Act
        var monitor = new MonitorEntity(
            "Google",
            "https://www.google.com",
            60,
            10,
            200);

        // Assert
        Assert.Equal("Google", monitor.Name);
        Assert.Equal("https://www.google.com", monitor.TargetUrl);
        Assert.Equal(60, monitor.CheckIntervalSeconds);
        Assert.Equal(10, monitor.TimeoutSeconds);
        Assert.Equal(200, monitor.ExpectedStatusCode);
        Assert.NotEqual(Guid.Empty, monitor.Id);
    }

    [Fact]
    public void UpdateSettings_WithValidArguments_UpdatesSettings()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Google",
            "https://www.google.com");

        // Act
        monitor.UpdateSettings(
            "GitHub",
            "https://github.com",
            120,
            15,
            200);

        // Assert
        Assert.Equal("GitHub", monitor.Name);
        Assert.Equal("https://github.com", monitor.TargetUrl);
        Assert.Equal(120, monitor.CheckIntervalSeconds);
        Assert.Equal(15, monitor.TimeoutSeconds);
    }

    [Theory]
    [InlineData("", "https://example.com", 60, 10, 200)]
    [InlineData("Google", "ftp://example.com", 60, 10, 200)]
    [InlineData("Google", "https://example.com", 10, 10, 200)]
    [InlineData("Google", "https://example.com", 60, 100, 200)]
    [InlineData("Google", "https://example.com", 60, 10, 99)]
    public void UpdateSettings_WithInvalidArguments_ThrowsArgumentException(
        string name,
        string targetUrl,
        int interval,
        int timeout,
        int expectedStatus)
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Google",
            "https://www.google.com");

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() =>
            monitor.UpdateSettings(
                name,
                targetUrl,
                interval,
                timeout,
                expectedStatus));
    }

    [Fact]
    public void Disable_WhenEnabled_DisablesMonitor()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Google",
            "https://www.google.com");

        // Act
        monitor.Disable();

        // Assert
        Assert.False(monitor.IsEnabled);
    }

    [Fact]
    public void Enable_WhenDisabled_EnablesMonitor()
    {
        // Arrange
        var monitor = new MonitorEntity(
            "Google",
            "https://www.google.com");

        monitor.Disable();

        // Act
        monitor.Enable();

        // Assert
        Assert.True(monitor.IsEnabled);
    }
}
