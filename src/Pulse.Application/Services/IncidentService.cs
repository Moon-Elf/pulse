using Pulse.Application.DTOs.Incidents;
using Pulse.Application.Interfaces;

namespace Pulse.Application.Services;

public class IncidentService(
    IIncidentRepository incidentRepository)
    : IIncidentService
{
    public async Task<IReadOnlyList<IncidentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var incidents = await incidentRepository.GetAllAsync(
            cancellationToken);

        return incidents.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<IncidentResponse>> GetByMonitorIdAsync(
        Guid monitorId,
        CancellationToken cancellationToken = default)
    {
        var incidents =
            await incidentRepository.GetByMonitorIdAsync(
                monitorId,
                cancellationToken);

        return incidents.Select(Map).ToList();
    }

    private static IncidentResponse Map(
        Pulse.Core.Entities.Incident incident)
    {
        return new IncidentResponse(
            incident.Id,
            incident.MonitorId,
            incident.StartedAtUtc,
            incident.ResolvedAtUtc,
            incident.Reason,
            incident.IsResolved);
    }
}
