using Pulse.Application.DTOs.Incidents;

namespace Pulse.Application.Interfaces;

public interface IIncidentService
{
    Task<IReadOnlyList<IncidentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IncidentResponse>> GetByMonitorIdAsync(
        Guid monitorId,
        CancellationToken cancellationToken = default);
}
