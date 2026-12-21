using System.ComponentModel.DataAnnotations;

namespace Pulse.Application.DTOs.Monitors;

public record CreateMonitorRequest(
    [Required]
    [StringLength(100, MinimumLength = 1)]
    string Name,

    [Required]
    [StringLength(2048)]
    string TargetUrl,

    [Range(30, 86400)]
    int CheckIntervalSeconds = 60,

    [Range(1, 60)]
    int TimeoutSeconds = 10,

    [Range(100, 599)]
    int ExpectedStatusCode = 200);
