namespace Pulse.Application.DTOs.Analytics;

public record MonitorCheckHistoryQuery(
    DateTime FromUtc,
    DateTime ToUtc,
    int Limit = 100);
