namespace Pulse.Application.DTOs.Analytics;

public record MonitorCheckResponse(
    Guid Id,
    Guid MonitorId,
    bool IsSuccessful,
    int? StatusCode,
    long ResponseTimeMs,
    DateTime CheckedAtUtc,
    string? ErrorMessage);
