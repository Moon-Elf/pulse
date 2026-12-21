using Microsoft.EntityFrameworkCore;
using Pulse.Application.Interfaces;
using Pulse.Core.Entities;

namespace Pulse.Infrastructure.Persistence.Repositories;

public class IncidentRepository(PulseDbContext dbContext)
    : IIncidentRepository
{
    public async Task<Incident?> GetOpenByMonitorIdAsync(
        Guid monitorId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Incidents
            .FirstOrDefaultAsync(
                incident =>
                    incident.MonitorId == monitorId &&
                    incident.ResolvedAtUtc == null,
                cancellationToken);
    }

    public async Task AddAsync(
        Incident incident,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Incidents.AddAsync(
            incident,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Incident>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Incidents
            .AsNoTracking()
            .OrderByDescending(incident => incident.StartedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Incident>> GetByMonitorIdAsync(
        Guid monitorId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Incidents
            .AsNoTracking()
            .Where(incident => incident.MonitorId == monitorId)
            .OrderByDescending(incident => incident.StartedAtUtc)
            .ToListAsync(cancellationToken);
    }
}
