using Microsoft.EntityFrameworkCore;
using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Data.Repositories;

public class SolicitorRepository(AppDbContext db) : ISolicitorRepository
{
    public Task<List<Solicitor>> GetAllAsync(CancellationToken cancellationToken) =>
        db.Solicitors.ToListAsync(cancellationToken);

    public async Task<PagedResult<Solicitor>> SearchAsync(
        SolicitorQuery query, int page, int pageSize, CancellationToken cancellationToken)
    {
        var matches = Apply(query);

        var total = await matches.CountAsync(cancellationToken);
        var items = await matches
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Solicitor>(items, total, page, pageSize);
    }

    public Task<List<Solicitor>> FindAsync(SolicitorQuery query, CancellationToken cancellationToken) =>
        Apply(query).ToListAsync(cancellationToken);

    public void Add(Solicitor solicitor) => db.Solicitors.Add(solicitor);

    public Task RemoveWithoutLocationsAsync(CancellationToken cancellationToken) =>
        db.Solicitors.Where(s => !s.Locations.Any()).ExecuteDeleteAsync(cancellationToken);

    private IQueryable<Solicitor> Apply(SolicitorQuery query)
    {
        var solicitors = db.Solicitors.AsNoTracking().Include(s => s.Locations).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            // ILIKE is Postgres's case-insensitive "contains" match.
            var pattern = $"%{EscapeLike(query.Search.Trim())}%";
            solicitors = solicitors.Where(s =>
                EF.Functions.ILike(s.Name, pattern) ||
                EF.Functions.ILike(s.Address, pattern) ||
                s.Locations.Any(l => EF.Functions.ILike(l.Name, pattern)));
        }

        if (query.LocationId is { } locationId)
        {
            solicitors = solicitors.Where(s => s.Locations.Any(l => l.Id == locationId));
        }

        if (query.MinRating is { } minRating)
        {
            solicitors = solicitors.Where(s => s.Rating >= minRating);
        }

        if (query.FirstSeenAfter is { } firstSeenAfter)
        {
            solicitors = solicitors.Where(s => s.FirstSeenAt > firstSeenAfter);
        }

        // Every ordering ends with Id so that paging is stable when values tie.
        return query.Sort switch
        {
            SolicitorSort.Rating => solicitors
                .OrderByDescending(s => s.Rating.HasValue)
                .ThenByDescending(s => s.Rating)
                .ThenByDescending(s => s.ReviewCount)
                .ThenBy(s => s.Id),
            SolicitorSort.Reviews => solicitors.OrderByDescending(s => s.ReviewCount).ThenBy(s => s.Id),
            SolicitorSort.Newest => solicitors.OrderByDescending(s => s.FirstSeenAt).ThenBy(s => s.Name).ThenBy(s => s.Id),
            _ => solicitors.OrderBy(s => s.Name).ThenBy(s => s.Id),
        };
    }

    /// <summary>Stops % and _ in the user's text being treated as wildcards.</summary>
    private static string EscapeLike(string text) =>
        text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}
