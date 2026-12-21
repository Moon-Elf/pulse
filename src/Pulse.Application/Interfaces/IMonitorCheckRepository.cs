using Pulse.Core.Entities;

namespace Pulse.Application.Interfaces;

public interface IMonitorCheckRepository
{
    Task AddAsync(
        MonitorCheck monitorCheck,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
