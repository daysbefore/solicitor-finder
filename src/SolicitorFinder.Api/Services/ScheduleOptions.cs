namespace SolicitorFinder.Api.Services;

public sealed class ScheduleOptions
{
    public bool Enabled { get; set; } = true;

    public TimeOnly DailyScanTime { get; set; } = new(2, 0);

    /// <summary>An IANA time zone name. DailyScanTime is in this zone, so it follows daylight saving.</summary>
    public string TimeZone { get; set; } = "Europe/London";

    public bool ScanOnStartupIfNeverScanned { get; set; } = true;
}
