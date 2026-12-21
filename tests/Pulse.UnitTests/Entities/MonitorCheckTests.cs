
using Pulse.Core.Entities;

namespace Pulse.UnitTests.Entities;

public class MonitorCheckTests
{
    [Fact]
    public void Constructor_WithValidArguments_CreatesMonitorCheck()
    {
        var checkedAt = DateTime.UtcNow;

        var check = new MonitorCheck(
            Guid.NewGuid(),
            true,
            200,
            150,
            checkedAt);

        Assert.True(check.IsSuccessful);
        Assert.Equal(200, check.StatusCode);
        Assert.Equal(150, check.ResponseTimeMs);
        Assert.Equal(checkedAt, check.CheckedAtUtc);
        Assert.Null(check.ErrorMessage);
    }

    [Fact]
    public void Constructor_WithInvalidMonitorId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new MonitorCheck(
                Guid.Empty,
                true,
                200,
                150,
                DateTime.UtcNow));
    }

    [Theory]
    [InlineData(-1)]
    public void Constructor_WithNegativeResponseTime_ThrowsArgumentException(
    long responseTime)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new MonitorCheck(
                Guid.NewGuid(),
                true,
                200,
                responseTime,
                DateTime.UtcNow));
    }

    [Fact]
    public void Constructor_WithInvalidStatusCode_ThrowsArgumentException()
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new MonitorCheck(
                Guid.NewGuid(),
                false,
                99,
                150,
                DateTime.UtcNow,
                "Invalid response"));
    }

    [Fact]
    public void Constructor_WithNonUtcDateTime_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new MonitorCheck(
                Guid.NewGuid(),
                true,
                200,
                150,
                DateTime.Now));
    }
}
