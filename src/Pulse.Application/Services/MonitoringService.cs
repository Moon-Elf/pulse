using Pulse.Application.Interfaces;
using Pulse.Core.Entities;
using MonitorEntity = Pulse.Core.Entities.Monitor;
namespace Pulse.Application.Services;

public class MonitoringService(
    IMonitorCheckExecutor checkExecutor,
    IMonitorCheckRepository checkRepository,
    IIncidentRepository incidentRepository)
    : IMonitoringService
{
    public async Task ExecuteAsync(
        MonitorEntity monitor,
        CancellationToken cancellationToken = default)
    {
        var result = await checkExecutor.ExecuteAsync(
            monitor,
            cancellationToken);

        var monitorCheck = new MonitorCheck(
            monitor.Id,
            result.IsSuccessful,
            result.StatusCode,
            result.ResponseTimeMs,
            result.CheckedAtUtc,
            result.ErrorMessage);

        await checkRepository.AddAsync(
            monitorCheck,
            cancellationToken);

        var openIncident =
            await incidentRepository.GetOpenByMonitorIdAsync(
                monitor.Id,
                cancellationToken);

        if (!result.IsSuccessful && openIncident is null)
        {
            var reason = result.ErrorMessage
                ?? (result.StatusCode.HasValue
                    ? $"Expected HTTP {monitor.ExpectedStatusCode}, " +
                      $"received HTTP {result.StatusCode.Value}."
                    : "The monitor check failed.");

            if (reason.Length > 500)
            {
                reason = reason[..500];
            }

            var incident = new Incident(
                monitor.Id,
                result.CheckedAtUtc,
                reason);

            await incidentRepository.AddAsync(
                incident,
                cancellationToken);
        }
        else if (result.IsSuccessful && openIncident is not null)
        {
            openIncident.Resolve(result.CheckedAtUtc);
        }

        await checkRepository.SaveChangesAsync(
            cancellationToken);
    }
}
