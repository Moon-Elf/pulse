
using Microsoft.AspNetCore.Mvc;
using Pulse.Application.DTOs.Monitors;
using Pulse.Application.Interfaces;

namespace Pulse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MonitorsController(IMonitorService monitorService)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MonitorResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var monitors = await monitorService.GetAllAsync(cancellationToken);

        return Ok(monitors);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MonitorResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var monitor = await monitorService.GetByIdAsync(
            id,
            cancellationToken);

        if (monitor is null)
            return NotFound();

        return Ok(monitor);
    }

    [HttpPost]
    public async Task<ActionResult<MonitorResponse>> Create(
        CreateMonitorRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var monitor = await monitorService.CreateAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = monitor.Id },
                monitor);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MonitorResponse>> Update(
        Guid id,
        UpdateMonitorRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var monitor = await monitorService.UpdateAsync(
                id,
                request,
                cancellationToken);

            if (monitor is null)
                return NotFound();

            return Ok(monitor);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await monitorService.DeleteAsync(
            id,
            cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
