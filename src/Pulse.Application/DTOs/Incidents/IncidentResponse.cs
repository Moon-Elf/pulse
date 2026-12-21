namespace Pulse.Application.DTOs.Incidents;

public record IncidentResponse(
    Guid Id,
    Guid MonitorId,
    DateTime StartedAtUtc,
    DateTime? ResolvedAtUtc,
    string Reason,
    bool IsResolved);
