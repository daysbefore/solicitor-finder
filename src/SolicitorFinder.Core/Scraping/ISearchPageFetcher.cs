namespace SolicitorFinder.Core.Scraping;

public interface ISearchPageFetcher
{
    /// <summary>Submits the site's search for a location and returns the page it leads to.</summary>
    Task<string> FetchSearchPageAsync(string location, CancellationToken cancellationToken);

    Task<string> FetchPageAsync(string url, CancellationToken cancellationToken);
}