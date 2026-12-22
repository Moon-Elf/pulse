using Pulse.Core.Entities;
using Pulse.Application.DTOs.Analytics;
namespace Pulse.Application.Interfaces;

public interface IMonitorCheckRepository
{
    Task AddAsync(
        MonitorCheck monitorCheck,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MonitorCheck>> GetHistoryAsync(
    Guid monitorId,
    DateTime fromUtc,
    DateTime toUtc,
    int limit,
    CancellationToken cancellationToken = default);

    Task<MonitorAnalyticsResponse?> GetAnalyticsAsync(
        Guid monitorId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken = default);
}
