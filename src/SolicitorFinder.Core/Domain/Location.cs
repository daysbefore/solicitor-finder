namespace SolicitorFinder.Core.Domain;

public class Location
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public List<Solicitor> Solicitors { get; set; } = [];
}