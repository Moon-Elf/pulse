using Pulse.Application.DTOs.Monitoring;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.Application.Interfaces;

public interface IMonitorCheckExecutor
{
    Task<MonitorCheckResult> ExecuteAsync(
        MonitorEntity monitor,
        CancellationToken cancellationToken = default);
}
