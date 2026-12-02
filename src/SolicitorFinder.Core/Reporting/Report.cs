namespace SolicitorFinder.Core.Reporting;

public sealed record Report(
    int TotalOffices,
    int TotalFirms,
    decimal? AverageRating,
    int NewOffices,
    decimal AccreditedPercent,
    IReadOnlyList<LocationReport> Locations,
    IReadOnlyList<FirmRanking> TopRatedFirms,
    IReadOnlyList<FirmSize> LargestFirms);

public sealed record LocationReport(
    Guid Id,
    string Name,
    int Offices,
    decimal? AverageRating,
    decimal AccreditedPercent,
    int NewOffices);

/// <summary>A firm's place in the national ranking. Score is the rating adjusted for how many reviews back it up.</summary>
public sealed record FirmRanking(
    string Name,
    string ProfileUrl,
    decimal Rating,
    int ReviewCount,
    decimal Score,
    int Offices,
    IReadOnlyList<string> Locations);

public sealed record FirmSize(
    string Name,
    string ProfileUrl,
    int Offices,
    IReadOnlyList<string> Locations);
