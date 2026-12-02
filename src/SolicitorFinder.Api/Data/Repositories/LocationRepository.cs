using Microsoft.EntityFrameworkCore;
using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Data.Repositories;

public class LocationRepository(AppDbContext db) : ILocationRepository
{
    public Task<List<Location>> GetAllWithSolicitorsAsync(CancellationToken cancellationToken) =>
        db.Locations.Include(location => location.Solicitors).ToListAsync(cancellationToken);

    public Task<List<LocationSummary>> GetSummariesAsync(CancellationToken cancellationToken) =>
        db.Locations.AsNoTracking()
            .OrderBy(location => location.Name)
            .Select(location => new LocationSummary(location.Id, location.Name, location.Solicitors.Count))
            .ToListAsync(cancellationToken);

    public Task<Location?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        db.Locations.FirstOrDefaultAsync(location => location.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string name, CancellationToken cancellationToken) =>
        db.Locations.AnyAsync(location => location.Name.ToLower() == name.ToLower(), cancellationToken);

    public void Add(Location location) => db.Locations.Add(location);

    public void Remove(Location location) => db.Locations.Remove(location);
}
