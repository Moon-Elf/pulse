using Pulse.Application.Interfaces;

namespace Pulse.Worker;

public class Worker(
    IServiceScopeFactory scopeFactory,
    ILogger<Worker> logger)
    : BackgroundService
{
    private readonly Dictionary<Guid, DateTime> _nextRunUtc = [];

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        logger.LogInformation("Pulse monitoring worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessMonitorsAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "An error occurred during the monitoring cycle.");
            }

            try
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        logger.LogInformation("Pulse monitoring worker stopped.");
    }

    private async Task ProcessMonitorsAsync(
        CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();

        var monitorRepository = scope.ServiceProvider
            .GetRequiredService<IMonitorRepository>();

        var monitoringService = scope.ServiceProvider
            .GetRequiredService<IMonitoringService>();

        var monitors = await monitorRepository.GetEnabledAsync(
            cancellationToken);

        var enabledIds = monitors
            .Select(monitor => monitor.Id)
            .ToHashSet();

        // Remove schedules for deleted or disabled monitors.
        foreach (var scheduledId in _nextRunUtc.Keys.ToList())
        {
            if (!enabledIds.Contains(scheduledId))
            {
                _nextRunUtc.Remove(scheduledId);
            }
        }

        foreach (var monitor in monitors)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var now = DateTime.UtcNow;

            if (_nextRunUtc.TryGetValue(
                    monitor.Id,
                    out var nextRun) &&
                now < nextRun)
            {
                continue;
            }

            // Schedule the next check before executing this one.
            // A failed check must not cause an immediate retry loop.
            _nextRunUtc[monitor.Id] = now.AddSeconds(
                monitor.CheckIntervalSeconds);

            try
            {
                logger.LogInformation(
                    "Checking monitor {MonitorName} ({MonitorId})",
                    monitor.Name,
                    monitor.Id);

                await monitoringService.ExecuteAsync(
                    monitor,
                    cancellationToken);

                logger.LogInformation(
                    "Completed check for monitor {MonitorName}",
                    monitor.Name);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to execute monitor {MonitorName} ({MonitorId})",
                    monitor.Name,
                    monitor.Id);
            }
        }
    }
}
