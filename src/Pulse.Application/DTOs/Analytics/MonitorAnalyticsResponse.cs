namespace Pulse.Application.DTOs.Analytics;

public record MonitorAnalyticsResponse(
    Guid MonitorId,
    int TotalChecks,
    int SuccessfulChecks,
    int FailedChecks,
    double? UptimePercentage,
    double? AverageResponseTimeMs,
    long? MinResponseTimeMs,
    long? MaxResponseTimeMs);
