using Pulse.Application.DTOs.Analytics;
using Pulse.Application.Interfaces;

namespace Pulse.Application.Services;

public class MonitorAnalyticsService(
    IMonitorRepository monitorRepository,
    IMonitorCheckRepository checkRepository)
    : IMonitorAnalyticsService
{
    private const int DefaultHistoryLimit = 100;
    private const int MaximumHistoryLimit = 500;

    public async Task<IReadOnlyList<MonitorCheckResponse>> GetHistoryAsync(
        Guid monitorId,
        MonitorCheckHistoryQuery query,
        CancellationToken cancellationToken = default)
    {
        ValidateMonitorId(monitorId);
        ValidateDateRange(query.FromUtc, query.ToUtc);

        if (query.Limit < 1 || query.Limit > MaximumHistoryLimit)
        {
            throw new ArgumentOutOfRangeException(
                nameof(query.Limit),
                $"Limit must be between 1 and {MaximumHistoryLimit}.");
        }

        var monitor = await monitorRepository.GetByIdAsync(
            monitorId,
            cancellationToken);

        if (monitor is null)
            throw new KeyNotFoundException("Monitor not found.");

        var checks = await checkRepository.GetHistoryAsync(
            monitorId,
            query.FromUtc,
            query.ToUtc,
            query.Limit,
            cancellationToken);

        return checks.Select(check => new MonitorCheckResponse(
            check.Id,
            check.MonitorId,
            check.IsSuccessful,
            check.StatusCode,
            check.ResponseTimeMs,
            check.CheckedAtUtc,
            check.ErrorMessage))
            .ToList();
    }

    public async Task<MonitorAnalyticsResponse?> GetAnalyticsAsync(
        Guid monitorId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken = default)
    {
        ValidateMonitorId(monitorId);
        ValidateDateRange(fromUtc, toUtc);

        var monitor = await monitorRepository.GetByIdAsync(
            monitorId,
            cancellationToken);

        if (monitor is null)
            return null;

        var analytics = await checkRepository.GetAnalyticsAsync(
            monitorId,
            fromUtc,
            toUtc,
            cancellationToken);

        return analytics ?? new MonitorAnalyticsResponse(
            monitorId,
            0,
            0,
            0,
            null,
            null,
            null,
            null);
    }

    public static MonitorCheckHistoryQuery CreateDefaultHistoryQuery()
    {
        var now = DateTime.UtcNow;

        return new MonitorCheckHistoryQuery(
            now.AddHours(-24),
            now,
            DefaultHistoryLimit);
    }

    private static void ValidateMonitorId(Guid monitorId)
    {
        if (monitorId == Guid.Empty)
            throw new ArgumentException("Monitor ID cannot be empty.");
    }

    private static void ValidateDateRange(
        DateTime fromUtc,
        DateTime toUtc)
    {
        if (fromUtc.Kind != DateTimeKind.Utc ||
            toUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Date range must use UTC timestamps.");
        }

        if (fromUtc >= toUtc)
            throw new ArgumentException("Start date must be earlier than end date.");

        if (toUtc > DateTime.UtcNow.AddMinutes(1))
            throw new ArgumentException("End date cannot be in the future.");
    }
}
