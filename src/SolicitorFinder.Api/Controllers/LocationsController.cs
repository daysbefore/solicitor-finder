using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SolicitorFinder.Api.Services;
using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Controllers;

public sealed record AddLocationRequest([Required, MaxLength(100)] string Name);

[ApiController]
[Route("api/locations")]
public class LocationsController(
    ILocationRepository locations,
    ISolicitorRepository solicitors,
    IUnitOfWork unitOfWork,
    ScanCoordinator coordinator) : ControllerBase
{
    [HttpGet]
    public Task<List<LocationSummary>> GetAll(CancellationToken cancellationToken) =>
        locations.GetSummariesAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<LocationSummary>> Add(
        AddLocationRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (name.Length == 0)
        {
            return BadRequest("Enter a location name.");
        }

        if (await locations.ExistsAsync(name, cancellationToken))
        {
            return Conflict($"{name} is already in the list.");
        }

        var location = new Location { Name = name };
        locations.Add(location);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new LocationSummary(location.Id, location.Name, 0);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
    {
        // A running scan is updating the locations, so removing one now would make it fail.
        if (coordinator.IsRunning)
        {
            return Conflict("A scan is running. Try again when it has finished.");
        }

        var location = await locations.GetAsync(id, cancellationToken);
        if (location is null)
        {
            return NotFound();
        }

        locations.Remove(location);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await solicitors.RemoveWithoutLocationsAsync(cancellationToken);

        return NoContent();
    }
}
