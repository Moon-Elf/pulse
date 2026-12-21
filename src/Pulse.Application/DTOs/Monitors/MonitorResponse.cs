namespace Pulse.Application.DTOs.Monitors;

public record MonitorResponse(
    Guid Id,
    string Name,
    string TargetUrl,
    int CheckIntervalSeconds,
    int TimeoutSeconds,
    int ExpectedStatusCode,
    bool IsEnabled,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
