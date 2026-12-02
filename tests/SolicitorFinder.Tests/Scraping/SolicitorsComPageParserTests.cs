using SolicitorFinder.Core.Scraping;

namespace SolicitorFinder.Tests.Scraping;

/// <summary>
/// Runs the parser against real pages saved from solicitors.com, so the tests
/// need no network and fail clearly if the parsing rules are broken.
/// </summary>
public class SolicitorsComPageParserTests
{
    private readonly SolicitorsComPageParser _parser = new();

    private static string Fixture(string fileName) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", fileName));

    private SearchPage Bradford() => _parser.Parse(Fixture("results-bradford.html"));

    [Fact]
    public void Parse_ResultsPage_ReturnsListingsFromBothLayouts()
    {
        var page = Bradford();

        Assert.Equal(25, page.Listings.Count);
        Assert.Equal(4, page.Listings.Count(listing => listing.IsFeatured));
        Assert.False(page.IsRegionIndex);
        Assert.Empty(page.Towns);
    }

    [Fact]
    public void Parse_FeaturedListing_ReturnsAllFields()
    {
        var eatons = Bradford().Listings.Single(listing => listing.Name == "Eatons");

        Assert.True(eatons.IsFeatured);
        Assert.Equal("https://www.solicitors.com/eatons.html", eatons.ProfileUrl);
        Assert.Equal("The Old Library, 34 Darley Street, Bradford, West Yorkshire BD1 3LH", eatons.Address);
        Assert.Equal("BD1 3LH", eatons.Postcode);
        Assert.Equal("01274 728327", eatons.Phone);
        Assert.Equal("http://www.eatons-solicitors.co.uk/", eatons.Website);
        Assert.Equal(4.5m, eatons.Rating);
        Assert.Equal(258, eatons.ReviewCount);
        Assert.Equal(["The Law Society Conveyancing Quality Scheme"], eatons.QualityMarks);
    }

    [Fact]
    public void Parse_SmallListing_ReturnsFieldsWithoutWebsite()
    {
        var firm = Bradford().Listings.Single(listing => listing.Name == "Duncan Lewis Solicitors");

        Assert.False(firm.IsFeatured);
        Assert.Equal("https://www.solicitors.com/duncan-lewis-solicitors.html", firm.ProfileUrl);
        Assert.Equal("Beck Mill, Reva Syke Road, Bradford, West Yorkshire BD14 6QY", firm.Address);
        Assert.Equal("BD14 6QY", firm.Postcode);
        Assert.Equal("0333 772 0409", firm.Phone);
        Assert.Equal(2.5m, firm.Rating);
        Assert.Equal(875, firm.ReviewCount);
        Assert.Null(firm.Website);
    }

    [Fact]
    public void Parse_MultipleQualityMarks_ReturnsEachMarkSeparately()
    {
        var firm = Bradford().Listings.Single(listing => listing.Name == "Morrish Solicitors LLP");

        Assert.Equal(["Lexcel", "The Law Society Conveyancing Quality Scheme"], firm.QualityMarks);
    }

    [Fact]
    public void Parse_ListingWithoutReviews_ReturnsNullRating()
    {
        var firm = Bradford().Listings.Single(listing => listing.Name == "Grantham Law Limited");

        Assert.Null(firm.Rating);
        Assert.Equal(0, firm.ReviewCount);
    }

    [Fact]
    public void Parse_AddressWithoutPostcode_ReturnsNullPostcode()
    {
        var national = Bradford().Listings.Single(listing => listing.Name == "QualitySolicitors");

        Assert.Null(national.Postcode);
        Assert.NotNull(national.Address);
    }

    [Fact]
    public void Parse_LastListing_IgnoresSidebarContent()
    {
        var last = Bradford().Listings[^1];

        Assert.Equal("01274722199", last.Phone);
    }

    [Fact]
    public void Parse_RegionIndex_ReturnsTownLinksAndNoListings()
    {
        var page = _parser.Parse(Fixture("town-index-london.html"));

        Assert.True(page.IsRegionIndex);
        Assert.Empty(page.Listings);
        Assert.Equal(253, page.Towns.Count);
        Assert.Contains(new TownLink("Acton", "https://www.solicitors.com/conveyancing+acton.html"), page.Towns);
    }

    [Fact]
    public void Parse_TownPage_ReturnsListingsLikeCityPage()
    {
        var page = _parser.Parse(Fixture("results-acton.html"));

        Assert.Equal(4, page.Listings.Count);
        Assert.All(page.Listings, listing => Assert.StartsWith("https://www.solicitors.com/", listing.ProfileUrl));
    }

    [Theory]
    [InlineData("")]
    [InlineData("<html><body><p>Service unavailable</p></body></html>")]
    public void Parse_PageWithNoResults_ReturnsEmptyPage(string html)
    {
        var page = _parser.Parse(html);

        Assert.Empty(page.Listings);
        Assert.Empty(page.Towns);
        Assert.False(page.IsRegionIndex);
    }
}
