using Pulse.Application.DTOs.Analytics;

namespace Pulse.Application.Interfaces;

public interface IMonitorAnalyticsService
{
    Task<IReadOnlyList<MonitorCheckResponse>> GetHistoryAsync(
        Guid monitorId,
        MonitorCheckHistoryQuery query,
        CancellationToken cancellationToken = default);

    Task<MonitorAnalyticsResponse?> GetAnalyticsAsync(
        Guid monitorId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken = default);
}
