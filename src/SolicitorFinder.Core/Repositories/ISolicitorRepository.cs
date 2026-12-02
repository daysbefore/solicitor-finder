using SolicitorFinder.Core.Domain;

namespace SolicitorFinder.Core.Repositories;

public interface ISolicitorRepository
{
    /// <summary>Every stored office, tracked for changes. Used by the scan.</summary>
    Task<List<Solicitor>> GetAllAsync(CancellationToken cancellationToken);

    Task<PagedResult<Solicitor>> SearchAsync(
        SolicitorQuery query, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Every office matching the query, with their locations. Read-only. Used by the report and export.</summary>
    Task<List<Solicitor>> FindAsync(SolicitorQuery query, CancellationToken cancellationToken);

    void Add(Solicitor solicitor);

    Task RemoveWithoutLocationsAsync(CancellationToken cancellationToken);
}
