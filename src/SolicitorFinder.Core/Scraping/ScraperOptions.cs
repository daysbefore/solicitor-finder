namespace SolicitorFinder.Core.Scraping;

public sealed class ScraperOptions
{
    public string BaseUrl { get; set; } = "https://www.solicitors.com";

    /// <summary>value of 'Conveyancing' in the site's area-of-law dropdown.</summary>
    public string AreaOfLawId { get; set; } = "192";

    public int DelayBetweenRequestsMs { get; set; } = 100;

    public int MaxConcurrentRequests { get; set; } = 4;

    public string UserAgent { get; set; } = "Mozilla/5.0 (compatible; SolicitorFinder/1.0)";
}