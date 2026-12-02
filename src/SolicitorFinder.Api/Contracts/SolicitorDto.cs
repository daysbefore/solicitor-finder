using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Reporting;

namespace SolicitorFinder.Api.Contracts;

public sealed record SolicitorDto(
    Guid Id,
    string Name,
    string Address,
    string? Postcode,
    string? Phone,
    string? Website,
    string ProfileUrl,
    decimal? Rating,
    int ReviewCount,
    IReadOnlyList<string> QualityMarks,
    bool IsFeatured,
    IReadOnlyList<string> Locations,
    DateTime FirstSeenAt,
    DateTime LastSeenAt,
    bool IsNew)
{
    public static SolicitorDto From(Solicitor solicitor, DateTime? newCutoff) => new(
        solicitor.Id,
        solicitor.Name,
        solicitor.Address,
        solicitor.Postcode,
        solicitor.Phone,
        solicitor.Website,
        solicitor.ProfileUrl,
        solicitor.Rating,
        solicitor.ReviewCount,
        solicitor.QualityMarks,
        solicitor.IsFeatured,
        solicitor.Locations.Select(location => location.Name).Order().ToList(),
        solicitor.FirstSeenAt,
        solicitor.LastSeenAt,
        ReportBuilder.IsNew(solicitor, newCutoff));
}
