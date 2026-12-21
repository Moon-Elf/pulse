using Pulse.Core.Entities;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.Application.Interfaces;

public interface IMonitorRepository
{
    Task<IReadOnlyList<MonitorEntity>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<MonitorEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        MonitorEntity monitor,
        CancellationToken cancellationToken = default);

    void Remove(MonitorEntity monitor);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MonitorEntity>> GetEnabledAsync(
    CancellationToken cancellationToken = default);
}
