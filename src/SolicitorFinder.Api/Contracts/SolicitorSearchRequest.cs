using System.ComponentModel.DataAnnotations;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Contracts;

public sealed class SolicitorSearchRequest
{
    [MaxLength(100)]
    public string? Search { get; set; }

    public Guid? LocationId { get; set; }

    [Range(0, 5)]
    public decimal? MinRating { get; set; }

    public bool NewOnly { get; set; }

    public SolicitorSort Sort { get; set; } = SolicitorSort.Name;

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 25;

    public SolicitorQuery ToQuery(DateTime? newCutoff) => new()
    {
        Search = Search,
        LocationId = LocationId,
        MinRating = MinRating,
        FirstSeenAfter = NewOnly ? newCutoff : null,
        Sort = Sort,
    };
}
