namespace SolicitorFinder.Core.Domain;

/// <summary>
/// One office of a solicitors firm, model for how its stored in the DB.
/// ProfileUrl identifies the firm
///  ProfileUrl plus Address identifies the office.
/// </summary>
public class Solicitor
{
    public Guid Id { get; set; }

    public required string ProfileUrl { get; set; }
    public required string Name { get; set; }
    public string Address { get; set; } = "";
    public string? Postcode { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }

    public decimal? Rating { get; set; }
    public int ReviewCount { get; set; }
    public List<string> QualityMarks { get; set; } = [];
    public bool IsFeatured { get; set; }

    public DateTime FirstSeenAt { get; set; }

    /// <summary>When a scan last found this office. An old date means it has dropped off the site.</summary>
    public DateTime LastSeenAt { get; set; }

    public List<Location> Locations { get; set; } = [];
}