using SolicitorFinder.Core.Scraping;

namespace SolicitorFinder.Tests.Scraping;

public class LocationScraperTests
{
    private static string Fixture(string fileName) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", fileName));

    private sealed class FakeFetcher(string searchHtml, string townHtml) : ISearchPageFetcher
    {
        private int _townPagesFetched;

        public int TownPagesFetched => _townPagesFetched;

        /// <summary>A town address that answers "not found", like a dead link on the real site.</summary>
        public string? DeadLink { get; init; }

        public Task<string> FetchSearchPageAsync(string location, CancellationToken cancellationToken) =>
            Task.FromResult(searchHtml);

        public Task<string> FetchPageAsync(string url, CancellationToken cancellationToken)
        {
            // Towns are fetched several at a time, so the count must be thread-safe.
            Interlocked.Increment(ref _townPagesFetched);

            return url == DeadLink
                ? Task.FromException<string>(new HttpRequestException("404 (Not Found)"))
                : Task.FromResult(townHtml);
        }
    }

    private static LocationScraper CreateScraper(FakeFetcher fetcher) =>
        new(fetcher, new SolicitorsComPageParser(), new ScraperOptions { DelayBetweenRequestsMs = 0 });

    [Fact]
    public async Task ScrapeAsync_City_ReturnsListingsWithoutFetchingTowns()
    {
        var fetcher = new FakeFetcher(Fixture("results-bradford.html"), townHtml: "");

        var listings = await CreateScraper(fetcher).ScrapeAsync("Bradford", CancellationToken.None);

        Assert.NotEmpty(listings);
        Assert.Equal(0, fetcher.TownPagesFetched);
    }

    [Fact]
    public async Task ScrapeAsync_Region_FetchesEveryTownAndRemovesDuplicates()
    {
        // Every town returns the same page, so the 4 Acton listings of a firm will come back once, not 253 times
        var fetcher = new FakeFetcher(Fixture("town-index-london.html"), Fixture("results-acton.html"));

        var listings = await CreateScraper(fetcher).ScrapeAsync("London", CancellationToken.None);

        Assert.Equal(253, fetcher.TownPagesFetched);
        Assert.Equal(4, listings.Count);
    }

    [Fact]
    public async Task ScrapeAsync_RegionWithDeadTownLink_SkipsThatTownAndReturnsTheRest()
    {
        var fetcher = new FakeFetcher(Fixture("town-index-london.html"), Fixture("results-acton.html"))
        {
            DeadLink = "https://www.solicitors.com/conveyancing+acton.html",
        };

        var listings = await CreateScraper(fetcher).ScrapeAsync("London", CancellationToken.None);

        Assert.Equal(253, fetcher.TownPagesFetched);
        Assert.Equal(4, listings.Count);
    }
}