using Microsoft.EntityFrameworkCore;
using Pulse.Application.DTOs.Analytics;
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

    public async Task<IReadOnlyList<MonitorCheck>> GetHistoryAsync(
        Guid monitorId,
        DateTime fromUtc,
        DateTime toUtc,
        int limit,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.MonitorChecks
            .AsNoTracking()
            .Where(check =>
                check.MonitorId == monitorId &&
                check.CheckedAtUtc >= fromUtc &&
                check.CheckedAtUtc <= toUtc)
            .OrderByDescending(check => check.CheckedAtUtc)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<MonitorAnalyticsResponse?> GetAnalyticsAsync(
        Guid monitorId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken = default)
    {
        var checks = dbContext.MonitorChecks
            .AsNoTracking()
            .Where(check =>
                check.MonitorId == monitorId &&
                check.CheckedAtUtc >= fromUtc &&
                check.CheckedAtUtc <= toUtc);

        var result = await checks
            .GroupBy(_ => 1)
            .Select(group => new
            {
                TotalChecks = group.Count(),
                SuccessfulChecks = group.Count(check => check.IsSuccessful),
                AverageResponseTimeMs = group
                    .Where(check => check.IsSuccessful)
                    .Average(check => (double?)check.ResponseTimeMs),
                MinResponseTimeMs = group
                    .Where(check => check.IsSuccessful)
                    .Min(check => (long?)check.ResponseTimeMs),
                MaxResponseTimeMs = group
                    .Where(check => check.IsSuccessful)
                    .Max(check => (long?)check.ResponseTimeMs)
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (result is null)
            return null;

        return new MonitorAnalyticsResponse(
            monitorId,
            result.TotalChecks,
            result.SuccessfulChecks,
            result.TotalChecks - result.SuccessfulChecks,
            Math.Round(
                result.SuccessfulChecks * 100.0 / result.TotalChecks,
                2),
            result.AverageResponseTimeMs is null
                ? null
                : Math.Round(result.AverageResponseTimeMs.Value, 2),
            result.MinResponseTimeMs,
            result.MaxResponseTimeMs);
    }
}
