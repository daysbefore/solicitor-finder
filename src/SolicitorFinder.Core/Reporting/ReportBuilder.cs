using SolicitorFinder.Core.Domain;

namespace SolicitorFinder.Core.Reporting;

public static class ReportBuilder
{
    /// <summary>
    /// How many reviews a firm needs before its own rating counts for as much as
    /// the national average in its ranking score.
    /// </summary>
    private const int ReviewWeight = 25;

    private const int TableSize = 10;
    private const string ConveyancingQualityScheme = "Conveyancing Quality Scheme";

    public static Report Build(IReadOnlyCollection<Solicitor> offices, DateTime? newCutoff)
    {
        // Ratings belong to the firm, not the office, so ranking and averages are per firm.
        var firms = offices.GroupBy(office => office.ProfileUrl).Select(ToFirm).ToList();
        var ratedFirms = firms.Where(firm => firm.Rating.HasValue).ToList();
        var nationalAverage = ratedFirms.Count > 0 ? ratedFirms.Average(firm => firm.Rating!.Value) : 0m;

        var topRated = ratedFirms
            .Select(firm => new FirmRanking(
                firm.Name,
                firm.ProfileUrl,
                firm.Rating!.Value,
                firm.ReviewCount,
                Round(WeightedScore(firm.Rating.Value, firm.ReviewCount, nationalAverage)),
                firm.Offices,
                firm.Locations))
            .OrderByDescending(ranking => ranking.Score)
            .ThenByDescending(ranking => ranking.ReviewCount)
            .Take(TableSize)
            .ToList();

        var largest = firms
            .Where(firm => firm.Offices > 1)
            .OrderByDescending(firm => firm.Offices)
            .ThenBy(firm => firm.Name)
            .Take(TableSize)
            .Select(firm => new FirmSize(firm.Name, firm.ProfileUrl, firm.Offices, firm.Locations))
            .ToList();

        var locations = offices
            .SelectMany(office => office.Locations.Select(location => (Key: (location.Id, location.Name), Office: office)))
            .GroupBy(pair => pair.Key, pair => pair.Office)
            .Select(group => ToLocationReport(group.Key.Id, group.Key.Name, group.ToList(), newCutoff))
            .OrderByDescending(location => location.Offices)
            .ToList();

        return new Report(
            TotalOffices: offices.Count,
            TotalFirms: firms.Count,
            AverageRating: ratedFirms.Count > 0 ? Round(nationalAverage) : null,
            NewOffices: offices.Count(office => IsNew(office, newCutoff)),
            AccreditedPercent: Percent(offices.Count(IsAccredited), offices.Count),
            Locations: locations,
            TopRatedFirms: topRated,
            LargestFirms: largest);
    }

    /// <summary>
    /// An average. A firm with few reviews is pulled towards
    /// the national average, so 5 stars from 2 reviews does not outrank 4.5 stars from 800.
    /// </summary>
    public static decimal WeightedScore(decimal rating, int reviewCount, decimal nationalAverage) =>
        ((reviewCount * rating) + (ReviewWeight * nationalAverage)) / (reviewCount + ReviewWeight);

    public static bool IsNew(Solicitor office, DateTime? newCutoff) =>
        newCutoff.HasValue && office.FirstSeenAt > newCutoff.Value;

    private static bool IsAccredited(Solicitor office) =>
        office.QualityMarks.Any(mark => mark.Contains(ConveyancingQualityScheme, StringComparison.OrdinalIgnoreCase));

    private static LocationReport ToLocationReport(Guid id, string name, List<Solicitor> offices, DateTime? newCutoff)
    {
        var ratings = offices.Where(office => office.Rating.HasValue).Select(office => office.Rating!.Value).ToList();

        return new LocationReport(
            id,
            name,
            offices.Count,
            ratings.Count > 0 ? Round(ratings.Average()) : null,
            Percent(offices.Count(IsAccredited), offices.Count),
            offices.Count(office => IsNew(office, newCutoff)));
    }

    private static Firm ToFirm(IGrouping<string, Solicitor> offices)
    {
        // Where a firm's offices disagree, trust the one with the most reviews.
        var best = offices.OrderByDescending(office => office.ReviewCount).First();

        var locations = offices
            .SelectMany(office => office.Locations.Select(location => location.Name))
            .Distinct()
            .Order()
            .ToList();

        return new Firm(best.Name, offices.Key, best.Rating, best.ReviewCount, offices.Count(), locations);
    }

    private static decimal Percent(int part, int whole) =>
        whole == 0 ? 0m : Math.Round(100m * part / whole, 1);

    private static decimal Round(decimal value) => Math.Round(value, 2);

    private sealed record Firm(
        string Name,
        string ProfileUrl,
        decimal? Rating,
        int ReviewCount,
        int Offices,
        IReadOnlyList<string> Locations);
}
