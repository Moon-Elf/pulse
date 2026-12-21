
using Pulse.Application.DTOs.Monitors;
using Pulse.Application.Interfaces;
using Pulse.Core.Entities;
using MonitorEntity = Pulse.Core.Entities.Monitor;
namespace Pulse.Application.Services;

public class MonitorService(IMonitorRepository repository)
    : IMonitorService
{
    public async Task<IReadOnlyList<MonitorResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var monitors = await repository.GetAllAsync(cancellationToken);

        return monitors.Select(MapToResponse).ToList();
    }

    public async Task<MonitorResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var monitor = await repository.GetByIdAsync(
            id,
            cancellationToken);

        return monitor is null ? null : MapToResponse(monitor);
    }

    public async Task<MonitorResponse> CreateAsync(
        CreateMonitorRequest request,
        CancellationToken cancellationToken = default)
    {
        var monitor = new MonitorEntity(
            request.Name,
            request.TargetUrl,
            request.CheckIntervalSeconds,
            request.TimeoutSeconds,
            request.ExpectedStatusCode);

        await repository.AddAsync(monitor, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(monitor);
    }

    public async Task<MonitorResponse?> UpdateAsync(
        Guid id,
        UpdateMonitorRequest request,
        CancellationToken cancellationToken = default)
    {
        var monitor = await repository.GetByIdAsync(
            id,
            cancellationToken);

        if (monitor is null)
            return null;

        monitor.UpdateSettings(
            request.Name,
            request.TargetUrl,
            request.CheckIntervalSeconds,
            request.TimeoutSeconds,
            request.ExpectedStatusCode);

        if (monitor.IsEnabled != request.IsEnabled)
        {
            if (request.IsEnabled)
                monitor.Enable();
            else
                monitor.Disable();
        }

        await repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(monitor);
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var monitor = await repository.GetByIdAsync(
            id,
            cancellationToken);

        if (monitor is null)
            return false;

        repository.Remove(monitor);
        await repository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static MonitorResponse MapToResponse(MonitorEntity monitor)
    {
        return new MonitorResponse(
            monitor.Id,
            monitor.Name,
            monitor.TargetUrl,
            monitor.CheckIntervalSeconds,
            monitor.TimeoutSeconds,
            monitor.ExpectedStatusCode,
            monitor.IsEnabled,
            monitor.CreatedAtUtc,
            monitor.UpdatedAtUtc);
    }
}
