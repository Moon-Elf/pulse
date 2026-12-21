using Pulse.Core.Entities;

namespace Pulse.Application.Interfaces;

public interface IIncidentRepository
{
    Task<Incident?> GetOpenByMonitorIdAsync(
        Guid monitorId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Incident incident,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Incident>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Incident>> GetByMonitorIdAsync(
        Guid monitorId,
        CancellationToken cancellationToken = default);
}
