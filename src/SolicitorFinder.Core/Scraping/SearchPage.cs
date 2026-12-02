namespace SolicitorFinder.Core.Scraping;

public sealed record TownLink(string Name, string Url);

/// <summary>
/// The parsed content of one search page. A page is either a results page
/// (listings, no towns) or a region index (towns, no listings).
/// </summary>
public sealed record SearchPage(
    IReadOnlyList<ScrapedListing> Listings,
    IReadOnlyList<TownLink> Towns)
{
    public bool IsRegionIndex => Listings.Count == 0 && Towns.Count > 0;
}
