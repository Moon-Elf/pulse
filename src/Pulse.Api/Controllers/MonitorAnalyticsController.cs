using Microsoft.AspNetCore.Mvc;
using Pulse.Application.DTOs.Analytics;
using Pulse.Application.Interfaces;

namespace Pulse.Api.Controllers;

[ApiController]
[Route("api/monitors/{monitorId:guid}")]
public class MonitorAnalyticsController(
    IMonitorAnalyticsService analyticsService)
    : ControllerBase
{
    [HttpGet("checks")]
    public async Task<IActionResult> GetHistory(
        Guid monitorId,
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        [FromQuery] int limit = 100,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var now = DateTime.UtcNow;

            var query = new MonitorCheckHistoryQuery(
                fromUtc ?? now.AddHours(-24),
                toUtc ?? now,
                limit);

            var history = await analyticsService.GetHistoryAsync(
                monitorId,
                query,
                cancellationToken);

            return Ok(new
            {
                items = history,
                totalCount = history.Count
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Monitor not found." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("analytics")]
    public async Task<IActionResult> GetAnalytics(
        Guid monitorId,
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        try
        {
            var analytics = await analyticsService.GetAnalyticsAsync(
                monitorId,
                fromUtc ?? now.AddHours(-24),
                toUtc ?? now,
                cancellationToken);

            return analytics is null
                ? NotFound(new { message = "Monitor not found." })
                : Ok(analytics);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
