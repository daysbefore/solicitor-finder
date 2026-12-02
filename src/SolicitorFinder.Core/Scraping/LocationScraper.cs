using System.Collections.Concurrent;

namespace SolicitorFinder.Core.Scraping;

/// <summary>
/// Gets every listing for one location. A city gives its listings directly.
/// eg a region such as London gives a list of towns, so each town page is fetched too.
/// </summary>
public sealed class LocationScraper(
    ISearchPageFetcher fetcher,
    ISearchPageParser parser,
    ScraperOptions options)
{
    public async Task<IReadOnlyList<ScrapedListing>> ScrapeAsync(
        string location, CancellationToken cancellationToken)
    {
        var searchHtml = await fetcher.FetchSearchPageAsync(location, cancellationToken);
        var page = parser.Parse(searchHtml);

        if (!page.IsRegionIndex)
        {
            return RemoveDuplicates(page.Listings);
        }

        // A region has hundreds of town pages, so a few are fetched at a time.
        var listings = new ConcurrentBag<ScrapedListing>();
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = options.MaxConcurrentRequests,
            CancellationToken = cancellationToken,
        };

        await Parallel.ForEachAsync(page.Towns, parallelOptions, async (town, token) =>
        {
            // pause between requests to reduce consistent request load
            await Task.Delay(options.DelayBetweenRequestsMs, token);

            foreach (var listing in await ScrapeTownAsync(town, token))
            {
                listings.Add(listing);
            }
        });

        return RemoveDuplicates(listings);
    }

    /// <summary>
    /// The site's own town index contains a few dead links. One missing town
    /// must not fail the whole region, so it is skipped.
    /// </summary>
    private async Task<IReadOnlyList<ScrapedListing>> ScrapeTownAsync(TownLink town, CancellationToken cancellationToken)
    {
        try
        {
            var townHtml = await fetcher.FetchPageAsync(town.Url, cancellationToken);
            return parser.Parse(townHtml).Listings;
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    // in some cases the same office appears under many neighbouring towns, and sometimes twice on one page
    private static List<ScrapedListing> RemoveDuplicates(IEnumerable<ScrapedListing> listings) =>
        listings.DistinctBy(listing => (listing.ProfileUrl, listing.Address)).ToList();
}