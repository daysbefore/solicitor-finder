using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Reporting;

namespace SolicitorFinder.Tests.Reporting;

public class ReportBuilderTests
{
    private static readonly DateTime PreviousScan = new(2026, 12, 1, 2, 0, 0, DateTimeKind.Utc);
    private static readonly Location Leeds = new() { Name = "Leeds" };
    private static readonly Location Bradford = new() { Name = "Bradford" };

    private static Solicitor Office(
        string firm,
        Location location,
        decimal? rating = null,
        int reviews = 0,
        string address = "1 High Street",
        bool accredited = false,
        bool isNew = false) => new()
        {
            Name = firm,
            ProfileUrl = $"https://www.solicitors.com/{firm.ToLowerInvariant()}.html",
            Address = address,
            Rating = rating,
            ReviewCount = reviews,
            QualityMarks = accredited ? ["The Law Society Conveyancing Quality Scheme"] : [],
            FirstSeenAt = isNew ? PreviousScan.AddDays(1) : PreviousScan,
            Locations = [location],
        };

    [Fact]
    public void Build_NoOffices_ReturnsEmptyReport()
    {
        var report = ReportBuilder.Build([], newCutoff: null);

        Assert.Equal(0, report.TotalOffices);
        Assert.Null(report.AverageRating);
        Assert.Empty(report.Locations);
        Assert.Empty(report.TopRatedFirms);
    }

    [Fact]
    public void Build_FirmWithSeveralOffices_CountsOneFirmAndListsItAsLargest()
    {
        Solicitor[] offices =
        [
            Office("Alpha", Leeds, address: "1 Leeds Road"),
            Office("Alpha", Bradford, address: "2 Bradford Road"),
            Office("Beta", Leeds),
        ];

        var report = ReportBuilder.Build(offices, newCutoff: null);

        Assert.Equal(3, report.TotalOffices);
        Assert.Equal(2, report.TotalFirms);

        var largest = Assert.Single(report.LargestFirms);
        Assert.Equal("Alpha", largest.Name);
        Assert.Equal(2, largest.Offices);
        Assert.Equal(["Bradford", "Leeds"], largest.Locations);
    }

    [Fact]
    public void Build_FewReviews_RanksBelowSlightlyLowerRatingWithManyReviews()
    {
        Solicitor[] offices =
        [
            Office("TwoReviews", Leeds, rating: 5.0m, reviews: 2),
            Office("ManyReviews", Leeds, rating: 4.5m, reviews: 800),
            Office("Average", Leeds, rating: 3.0m, reviews: 100),
        ];

        var report = ReportBuilder.Build(offices, newCutoff: null);

        Assert.Equal(["ManyReviews", "TwoReviews", "Average"], report.TopRatedFirms.Select(firm => firm.Name));
    }

    [Fact]
    public void Build_UnratedFirm_IsLeftOutOfRankingAndAverage()
    {
        Solicitor[] offices =
        [
            Office("Rated", Leeds, rating: 4.0m, reviews: 10),
            Office("Unrated", Leeds),
        ];

        var report = ReportBuilder.Build(offices, newCutoff: null);

        Assert.Equal(4.0m, report.AverageRating);
        Assert.Equal("Rated", Assert.Single(report.TopRatedFirms).Name);
    }

    [Fact]
    public void Build_Locations_ReportsCountAverageAndAccreditedShareForEach()
    {
        Solicitor[] offices =
        [
            Office("Alpha", Leeds, rating: 4.0m, reviews: 5, accredited: true),
            Office("Beta", Leeds, rating: 3.0m, reviews: 5),
            Office("Gamma", Bradford),
        ];

        var report = ReportBuilder.Build(offices, newCutoff: null);

        var leeds = report.Locations.Single(location => location.Name == "Leeds");
        Assert.Equal(2, leeds.Offices);
        Assert.Equal(3.5m, leeds.AverageRating);
        Assert.Equal(50m, leeds.AccreditedPercent);

        var bradford = report.Locations.Single(location => location.Name == "Bradford");
        Assert.Equal(1, bradford.Offices);
        Assert.Null(bradford.AverageRating);
    }

    [Fact]
    public void Build_OfficeFirstSeenAfterCutoff_IsCountedAsNew()
    {
        Solicitor[] offices =
        [
            Office("Old", Leeds),
            Office("New", Leeds, isNew: true),
        ];

        var report = ReportBuilder.Build(offices, newCutoff: PreviousScan);

        Assert.Equal(1, report.NewOffices);
        Assert.Equal(1, report.Locations.Single().NewOffices);
    }

    [Fact]
    public void Build_NoCutoff_CountsNothingAsNew()
    {
        Solicitor[] offices = [Office("New", Leeds, isNew: true)];

        var report = ReportBuilder.Build(offices, newCutoff: null);

        Assert.Equal(0, report.NewOffices);
    }
}
