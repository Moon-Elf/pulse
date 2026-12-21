
namespace Pulse.Core.Entities;

public class Incident
{
    private Incident() { } // Required by EF Core

    public Incident(
        Guid monitorId,
        DateTime startedAtUtc,
        string reason)
    {
        if (monitorId == Guid.Empty)
            throw new ArgumentException("Monitor ID cannot be empty.");

        if (startedAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Incident time must be UTC.");

        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        Id = Guid.NewGuid();
        MonitorId = monitorId;
        StartedAtUtc = startedAtUtc;
        Reason = reason.Trim();
    }

    public Guid Id { get; private set; }

    public Guid MonitorId { get; private set; }

    public DateTime StartedAtUtc { get; private set; }

    public DateTime? ResolvedAtUtc { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public bool IsResolved => ResolvedAtUtc.HasValue;

    public void Resolve(DateTime resolvedAtUtc)
    {
        if (IsResolved)
            throw new InvalidOperationException("Incident is already resolved.");

        if (resolvedAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Resolution time must be UTC.");

        if (resolvedAtUtc < StartedAtUtc)
            throw new ArgumentException("Resolution cannot be before the incident started.");

        ResolvedAtUtc = resolvedAtUtc;
    }
}
