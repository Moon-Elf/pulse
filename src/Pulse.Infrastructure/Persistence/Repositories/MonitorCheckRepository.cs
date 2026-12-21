using Pulse.Application.Interfaces;
using Pulse.Core.Entities;

namespace Pulse.Infrastructure.Persistence.Repositories;

public class MonitorCheckRepository(PulseDbContext dbContext)
    : IMonitorCheckRepository
{
    public async Task AddAsync(
        MonitorCheck monitorCheck,
        CancellationToken cancellationToken = default)
    {
        await dbContext.MonitorChecks.AddAsync(
            monitorCheck,
            cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
