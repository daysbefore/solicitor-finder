namespace SolicitorFinder.Core.Domain;

public enum ScanStatus
{
    Running,
    Succeeded,
    Failed,
}

public class ScanRun
{
    public Guid Id { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public ScanStatus Status { get; set; }

    public int ListingsFound { get; set; }
    public int NewSolicitors { get; set; }
    public string? Error { get; set; }
}