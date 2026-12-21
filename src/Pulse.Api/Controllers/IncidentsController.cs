using Microsoft.AspNetCore.Mvc;
using Pulse.Application.DTOs.Incidents;
using Pulse.Application.Interfaces;

namespace Pulse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController(
    IIncidentService incidentService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<IncidentResponse>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<IncidentResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var incidents = await incidentService.GetAllAsync(
            cancellationToken);

        return Ok(incidents);
    }

    [HttpGet("monitor/{monitorId:guid}")]
    [ProducesResponseType(
        typeof(IReadOnlyList<IncidentResponse>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<IncidentResponse>>>
        GetByMonitorId(
            Guid monitorId,
            CancellationToken cancellationToken)
    {
        var incidents =
            await incidentService.GetByMonitorIdAsync(
                monitorId,
                cancellationToken);

        return Ok(incidents);
    }
}
