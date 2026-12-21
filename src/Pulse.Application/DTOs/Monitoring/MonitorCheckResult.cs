namespace Pulse.Application.DTOs.Monitoring;

public record MonitorCheckResult(
    bool IsSuccessful,
    int? StatusCode,
    long ResponseTimeMs,
    DateTime CheckedAtUtc,
    string? ErrorMessage);
