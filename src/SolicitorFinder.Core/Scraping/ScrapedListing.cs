namespace SolicitorFinder.Core.Scraping;

/// <summary>
/// A solicitor as they appear in the results page as a model.
/// This is raw scraped data, it knows nothing about the database or scan history.
/// </summary>
public sealed record ScrapedListing
{
    public required string Name { get; init; }
    public required string ProfileUrl { get; init; }
    public string? Address { get; init; }
    public string? Postcode { get; init; }
    public string? Phone { get; init; }
    public string? Website { get; init; }

    /// <summary>Star rating from 0 to 5 in half-star steps. Null when the firm has no reviews.</summary>
    public decimal? Rating { get; init; }
    public int ReviewCount { get; init; }

    public IReadOnlyList<string> QualityMarks { get; init; } = [];

    /// <summary>True for the large listings at the top of the page.</summary>
    public bool IsFeatured { get; init; }
}
