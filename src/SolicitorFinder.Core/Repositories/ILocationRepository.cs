using SolicitorFinder.Core.Domain;

namespace SolicitorFinder.Core.Repositories;

public sealed record LocationSummary(Guid Id, string Name, int SolicitorCount);

public interface ILocationRepository
{
    Task<List<Location>> GetAllWithSolicitorsAsync(CancellationToken cancellationToken);

    Task<List<LocationSummary>> GetSummariesAsync(CancellationToken cancellationToken);

    Task<Location?> GetAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>True if a location with this name is already saved, ignoring upper and lower case.</summary>
    Task<bool> ExistsAsync(string name, CancellationToken cancellationToken);

    void Add(Location location);

    void Remove(Location location);
}
