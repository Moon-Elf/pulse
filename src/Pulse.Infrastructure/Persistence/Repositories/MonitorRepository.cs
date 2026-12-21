using Microsoft.EntityFrameworkCore;
using Pulse.Application.Interfaces;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.Infrastructure.Persistence.Repositories;

public class MonitorRepository(PulseDbContext dbContext)
    : IMonitorRepository
{
    public async Task<IReadOnlyList<MonitorEntity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Monitors
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<MonitorEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Monitors
            .FirstOrDefaultAsync(
                m => m.Id == id,
                cancellationToken);
    }

    public async Task AddAsync(
        MonitorEntity monitor,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Monitors.AddAsync(
            monitor,
            cancellationToken);
    }

    public void Remove(MonitorEntity monitor)
    {
        dbContext.Monitors.Remove(monitor);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MonitorEntity>> GetEnabledAsync(
    CancellationToken cancellationToken = default)
    {
        return await dbContext.Monitors
            .AsNoTracking()
            .Where(m => m.IsEnabled)
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);
    }
}
