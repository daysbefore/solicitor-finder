using Microsoft.EntityFrameworkCore;
using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Solicitor> Solicitors => Set<Solicitor>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<ScanRun> ScanRuns => Set<ScanRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Solicitor>(solicitor =>
        {
            solicitor.HasIndex(s => new { s.ProfileUrl, s.Address }).IsUnique();

            solicitor.Property(s => s.Rating).HasPrecision(2, 1);

            // Many-to-many since solictors can have multiple locations and vice versa.
            solicitor.HasMany(s => s.Locations).WithMany(l => l.Solicitors);
        });

        modelBuilder.Entity<Location>().HasIndex(l => l.Name).IsUnique();

        // Store "Succeeded" rather than 1, so the table is readable.
        modelBuilder.Entity<ScanRun>().Property(r => r.Status).HasConversion<string>();
    }
}