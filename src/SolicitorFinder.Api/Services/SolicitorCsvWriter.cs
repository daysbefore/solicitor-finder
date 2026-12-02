using System.Text;
using SolicitorFinder.Api.Contracts;

namespace SolicitorFinder.Api.Services;

public static class SolicitorCsvWriter
{
    private static readonly string[] Headings =
    [
        "Name", "Address", "Postcode", "Phone", "Website", "Rating", "Reviews",
        "Quality marks", "Locations", "First seen", "Profile",
    ];

    public static string Write(IEnumerable<SolicitorDto> solicitors)
    {
        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", Headings.Select(Escape)));

        foreach (var solicitor in solicitors)
        {
            string?[] cells =
            [
                solicitor.Name,
                solicitor.Address,
                solicitor.Postcode,
                solicitor.Phone,
                solicitor.Website,
                solicitor.Rating?.ToString("0.0"),
                solicitor.ReviewCount.ToString(),
                string.Join("; ", solicitor.QualityMarks),
                string.Join("; ", solicitor.Locations),
                solicitor.FirstSeenAt.ToString("yyyy-MM-dd"),
                solicitor.ProfileUrl,
            ];

            csv.AppendLine(string.Join(",", cells.Select(Escape)));
        }

        return csv.ToString();
    }

    private static string Escape(string? value)
    {
        var text = value ?? "";

        // The text comes from another website. A cell starting with one of these
        // characters would be run as a formula by Excel, so it is made plain text.
        if (text.Length > 0 && "=+-@\t\r".Contains(text[0]))
        {
            text = "'" + text;
        }

        return $"\"{text.Replace("\"", "\"\"")}\"";
    }
}
