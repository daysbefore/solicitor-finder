using System.Net;
using System.Text.RegularExpressions;

namespace SolicitorFinder.Core.Scraping;

/// <summary>
/// Parser for solicitors.com conveyancing pages, written without an HTML library.
///
/// every listing starts with the same opening tag, so the page is cut
/// into one chunk of HTML per listing. Each field is then read from its chunk
/// with a small, single-purpose pattern. A field that is missing is left empty;
/// it never stops the rest of the listing, or the rest of the page, being read.
/// </summary>
public sealed partial class SolicitorsComPageParser : ISearchPageParser
{
    private static readonly Uri SiteRoot = new("https://www.solicitors.com/");

    private const string ListingStart = "<div class=\"result-item";
    private const string SmallListingStart = "<div class=\"result-item item-small";

    // The sidebar follows the results and has its own phone numbers and links,
    // so the last listing must stop here.
    private const string ResultsEnd = "<aside class=\"sidebar\"";

    public SearchPage Parse(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return new SearchPage([], []);
        }

        List<ScrapedListing> listings = ParseListings(html);

        // places like London has no listings, only links to its towns, so these are seperated
        var towns = listings.Count == 0 ? ParseTownLinks(html) : [];

        return new SearchPage(listings, towns);
    }

    private static List<ScrapedListing> ParseListings(string html)
    {
        var listings = new List<ScrapedListing>();

        var end = html.IndexOf(ResultsEnd, StringComparison.Ordinal);
        if (end < 0)
        {
            end = html.Length;
        }

        var start = html.IndexOf(ListingStart, StringComparison.Ordinal);
        while (start >= 0 && start < end)
        {
            var next = html.IndexOf(ListingStart, start + ListingStart.Length, StringComparison.Ordinal);
            var chunkEnd = next >= 0 && next < end ? next : end;

            var listing = ParseListing(html[start..chunkEnd]);
            if (listing is not null)
            {
                listings.Add(listing);
            }

            start = next;
        }

        return listings;
    }

    private static ScrapedListing? ParseListing(string chunk)
    {
        var name = Clean(FirstGroup(NamePattern(), chunk));
        var profileHref = FirstGroup(ProfileLinkPattern(), chunk);

        // Name and profile link identify a firm. Without them the chunk is not a usable listing.
        if (name is null || profileHref is null)
        {
            return null;
        }

        var address = Clean(FirstGroup(AddressPattern(), chunk))?.TrimEnd(',', ' ');
        var (rating, reviewCount) = ParseReviews(chunk);

        return new ScrapedListing
        {
            Name = name,
            ProfileUrl = new Uri(SiteRoot, profileHref).ToString(),
            Address = address,
            Postcode = ParsePostcode(address),
            Phone = Clean(FirstGroup(PhonePattern(), chunk)),
            Website = Clean(FirstGroup(WebsitePattern(), chunk)),
            Rating = rating,
            ReviewCount = reviewCount,
            QualityMarks = ParseQualityMarks(chunk),
            IsFeatured = !chunk.StartsWith(SmallListingStart, StringComparison.Ordinal),
        };
    }

    /// <summary>
    /// Stars are drawn as five elements, each full, half or empty,
    /// followed by the number of reviews in brackets.
    /// </summary>
    private static (decimal? Rating, int ReviewCount) ParseReviews(string chunk)
    {
        var reviews = FirstGroup(ReviewsPattern(), chunk);
        if (reviews is null)
        {
            return (null, 0);
        }

        var fullStars = CountOccurrences(reviews, "star-full");
        var halfStars = CountOccurrences(reviews, "star-half");
        var rating = fullStars + (halfStars * 0.5m);

        var countText = FirstGroup(ReviewCountPattern(), reviews);
        var reviewCount = int.TryParse(countText, out var parsed) ? parsed : 0;

        return (rating, reviewCount);
    }

    private static string? ParsePostcode(string? address)
    {
        if (address is null)
        {
            return null;
        }

        var match = PostcodePattern().Match(address);
        return match.Success ? $"{match.Groups[1].Value} {match.Groups[2].Value}" : null;
    }

    /// <summary>The accreditation tick carries its details in a tooltip, one mark per line.</summary>
    private static List<string> ParseQualityMarks(string chunk)
    {
        var tooltip = FirstGroup(QualityMarksPattern(), chunk);
        if (tooltip is null)
        {
            return [];
        }

        return tooltip
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => Clean(line)?.TrimEnd('.', ' '))
            .Where(mark => !string.IsNullOrEmpty(mark))
            .Select(mark => mark!)
            .ToList();
    }

    private static List<TownLink> ParseTownLinks(string html)
    {
        return TownLinkPattern()
            .Matches(html)
            .Select(match => new TownLink(Clean(match.Groups[2].Value)!, match.Groups[1].Value))
            .DistinctBy(town => town.Url)
            .ToList();
    }

    private static string? FirstGroup(Regex pattern, string input)
    {
        var match = pattern.Match(input);
        return match.Success ? match.Groups[1].Value : null;
    }

    private static string? Clean(string? raw)
    {
        if (raw is null)
        {
            return null;
        }

        var decoded = WebUtility.HtmlDecode(raw).Replace(' ', ' ');
        var collapsed = WhitespacePattern().Replace(decoded, " ").Trim();
        return collapsed.Length == 0 ? null : collapsed;
    }

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = text.IndexOf(value, StringComparison.Ordinal);
        while (index >= 0)
        {
            count++;
            index = text.IndexOf(value, index + value.Length, StringComparison.Ordinal);
        }

        return count;
    }

    // <span class="h2">Eatons<div class="greentick" ...
    [GeneratedRegex("""<span class="h2">([^<]+)""")]
    private static partial Regex NamePattern();

    // <a href="/eatons.html" class="link-map">
    [GeneratedRegex("""<a href="([^"]+)" class="link-map">""")]
    private static partial Regex ProfileLinkPattern();

    [GeneratedRegex("<address>(.*?)</address>", RegexOptions.Singleline)]
    private static partial Regex AddressPattern();

    // <a rel="noindex" href="tel:01274728327">01274 728327 </a>
    [GeneratedRegex("""href="tel:[^"]*"[^>]*>([^<]+)<""")]
    private static partial Regex PhonePattern();

    // <a target="_blank" href="http://www.example.co.uk/" rel="nofollow"><i class="fa fa-globe"
    [GeneratedRegex("""href="([^"]+)"[^>]*><i class="fa fa-globe""")]
    private static partial Regex WebsitePattern();

    // <span class="rev-results"> five star divs (258)</span>
    [GeneratedRegex("""<span class="rev-results">(.*?)</span>""", RegexOptions.Singleline)]
    private static partial Regex ReviewsPattern();

    [GeneratedRegex(@"\((\d+)\)")]
    private static partial Regex ReviewCountPattern();

    // title="Eatons hold the following quality marks: [one mark per line]"
    [GeneratedRegex("""class="greentick[^"]*" title="[^"]*?quality marks:([^"]*)""")]
    private static partial Regex QualityMarksPattern();

    // A UK postcode at the end of the address, e.g. "BD1 3LH".
    [GeneratedRegex(@"\b([A-Z]{1,2}\d[A-Z\d]?)\s*(\d[A-Z]{2})$", RegexOptions.IgnoreCase)]
    private static partial Regex PostcodePattern();

    // <a href="https://www.solicitors.com/conveyancing+acton.html">Acton</a>
    [GeneratedRegex("""<a href="(https://www\.solicitors\.com/conveyancing\+[^"]+\.html)">([^<]+)</a>""")]
    private static partial Regex TownLinkPattern();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespacePattern();
}
