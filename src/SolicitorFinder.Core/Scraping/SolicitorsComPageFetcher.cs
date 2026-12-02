namespace SolicitorFinder.Core.Scraping;

public sealed class SolicitorsComPageFetcher(HttpClient http, ScraperOptions options) : ISearchPageFetcher
{
    public async Task<string> FetchSearchPageAsync(string location, CancellationToken cancellationToken)
    {
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["did"] = options.AreaOfLawId,
            ["location"] = location,
        });

        // The site answers with a redirect to the results page, which HttpClient follows for us.
        using var response = await http.PostAsync("/prepare-search.asp", form, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    public async Task<string> FetchPageAsync(string url, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}