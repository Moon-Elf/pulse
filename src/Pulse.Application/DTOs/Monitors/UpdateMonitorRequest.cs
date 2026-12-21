
using System.ComponentModel.DataAnnotations;

namespace Pulse.Application.DTOs.Monitors;

public record UpdateMonitorRequest(
    [Required]
    [StringLength(100, MinimumLength = 1)]
    string Name,

    [Required]
    [StringLength(2048)]
    string TargetUrl,

    [Range(30, 86400)]
    int CheckIntervalSeconds,

    [Range(1, 60)]
    int TimeoutSeconds,

    [Range(100, 599)]
    int ExpectedStatusCode,

    bool IsEnabled);
