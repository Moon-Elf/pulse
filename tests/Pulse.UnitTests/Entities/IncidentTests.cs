
using Pulse.Core.Entities;

namespace Pulse.UnitTests.Entities;

public class IncidentTests
{
    [Fact]
    public void Constructor_WithValidArguments_CreatesIncident()
    {
        var startedAt = DateTime.UtcNow;

        var incident = new Incident(
            Guid.NewGuid(),
            startedAt,
            "Monitor returned HTTP 500");

        Assert.Equal(startedAt, incident.StartedAtUtc);
        Assert.Equal("Monitor returned HTTP 500", incident.Reason);
        Assert.False(incident.IsResolved);
        Assert.Null(incident.ResolvedAtUtc);
    }

    [Fact]
    public void Resolve_WithValidTime_ResolvesIncident()
    {
        var startedAt = DateTime.UtcNow;

        var incident = new Incident(
            Guid.NewGuid(),
            startedAt,
            "Connection timeout");

        var resolvedAt = startedAt.AddMinutes(5);

        incident.Resolve(resolvedAt);

        Assert.True(incident.IsResolved);
        Assert.Equal(resolvedAt, incident.ResolvedAtUtc);
    }

    [Fact]
    public void Resolve_WhenAlreadyResolved_ThrowsInvalidOperationException()
    {
        var startedAt = DateTime.UtcNow;

        var incident = new Incident(
            Guid.NewGuid(),
            startedAt,
            "Connection timeout");

        incident.Resolve(startedAt.AddMinutes(5));

        Assert.Throws<InvalidOperationException>(() =>
            incident.Resolve(startedAt.AddMinutes(10)));
    }

    [Fact]
    public void Resolve_WhenResolvedBeforeStarted_ThrowsArgumentException()
    {
        var startedAt = DateTime.UtcNow;

        var incident = new Incident(
            Guid.NewGuid(),
            startedAt,
            "Connection timeout");

        Assert.Throws<ArgumentException>(() =>
            incident.Resolve(startedAt.AddMinutes(-1)));
    }

    [Fact]
    public void Resolve_WithNonUtcTime_ThrowsArgumentException()
    {
        var incident = new Incident(
            Guid.NewGuid(),
            DateTime.UtcNow,
            "Connection timeout");

        Assert.Throws<ArgumentException>(() =>
            incident.Resolve(DateTime.Now));
    }
}
