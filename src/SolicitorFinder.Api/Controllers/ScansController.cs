using Microsoft.AspNetCore.Mvc;
using SolicitorFinder.Api.Services;
using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Controllers;

[ApiController]
[Route("api/scans")]
public class ScansController(ScanCoordinator coordinator, IScanRunRepository scanRuns) : ControllerBase
{
    [HttpPost]
    public IActionResult Start() =>
        coordinator.TryStart() ? Accepted() : Conflict("A scan is already running.");

    [HttpGet("latest")]
    public async Task<ActionResult<ScanRun>> GetLatest(CancellationToken cancellationToken)
    {
        var run = await scanRuns.GetLatestAsync(cancellationToken);
        return run is null ? NoContent() : run;
    }
}
