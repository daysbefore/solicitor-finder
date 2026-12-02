namespace SolicitorFinder.Core.Repositories;

public enum SolicitorSort
{
    Name,
    Rating,
    Reviews,
    Newest,
}

public sealed record SolicitorQuery
{
    /// <summary>Free text matched against firm name, address (which includes the postcode) and searched location.</summary>
    public string? Search { get; init; }

    public Guid? LocationId { get; init; }
    public decimal? MinRating { get; init; }

    public DateTime? FirstSeenAfter { get; init; }

    public SolicitorSort Sort { get; init; } = SolicitorSort.Name;
}

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
