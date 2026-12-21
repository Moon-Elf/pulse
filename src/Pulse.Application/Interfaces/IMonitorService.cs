using Pulse.Application.DTOs.Monitors;

namespace Pulse.Application.Interfaces;

public interface IMonitorService
{
    Task<IReadOnlyList<MonitorResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<MonitorResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<MonitorResponse> CreateAsync(
        CreateMonitorRequest request,
        CancellationToken cancellationToken = default);

    Task<MonitorResponse?> UpdateAsync(
        Guid id,
        UpdateMonitorRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
