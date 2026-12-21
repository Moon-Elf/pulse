using MonitorEntity = Pulse.Core.Entities.Monitor;
namespace Pulse.Application.Interfaces;

public interface IMonitoringService
{
    Task ExecuteAsync(
        MonitorEntity monitor,
        CancellationToken cancellationToken = default);
}
