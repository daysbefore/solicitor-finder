using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Repositories;
using SolicitorFinder.Core.Scraping;

namespace SolicitorFinder.Api.Services;

/// <summary>
/// Runs one scan: scrapes every saved location and updates the stored solicitors
/// Used by both the scan button  in the FE and the nightly job (automatically runs so data doesnt get stale)
/// </summary>
public class ScanService(
    ISolicitorRepository solicitorRepository,
    ILocationRepository locationRepository,
    IScanRunRepository scanRunRepository,
    IUnitOfWork unitOfWork,
    LocationScraper scraper,
    ILogger<ScanService> logger)
{
    public async Task<ScanRun> RunAsync(CancellationToken cancellationToken)
    {
        var run = new ScanRun { StartedAt = DateTime.UtcNow, Status = ScanStatus.Running };
        scanRunRepository.Add(run);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            var locations = await locationRepository.GetAllWithSolicitorsAsync(cancellationToken);

            var known = (await solicitorRepository.GetAllAsync(cancellationToken))
                .ToDictionary(s => (s.ProfileUrl, s.Address));

            foreach (var location in locations)
            {
                var listings = await scraper.ScrapeAsync(location.Name, cancellationToken);

                foreach (var listing in listings)
                {
                    var solicitor = FindOrCreate(listing, known, run);
                    Update(solicitor, listing, run.StartedAt);

                    if (!location.Solicitors.Contains(solicitor))
                    {
                        location.Solicitors.Add(solicitor);
                    }

                    run.ListingsFound++;
                }
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            run.Status = ScanStatus.Succeeded;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Scan {ScanId} failed", run.Id);
            run.Status = ScanStatus.Failed;
            run.Error = ex.Message;
        }

        run.CompletedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(CancellationToken.None);
        return run;
    }

    private Solicitor FindOrCreate(
        ScrapedListing listing,
        Dictionary<(string ProfileUrl, string Address), Solicitor> known,
        ScanRun run)
    {
        var key = (listing.ProfileUrl, listing.Address ?? "");
        if (known.TryGetValue(key, out var existing))
        {
            return existing;
        }

        var solicitor = new Solicitor
        {
            ProfileUrl = listing.ProfileUrl,
            Name = listing.Name,
            Address = listing.Address ?? "",
            FirstSeenAt = run.StartedAt,
        };

        solicitorRepository.Add(solicitor);
        known[key] = solicitor;
        run.NewSolicitors++;
        return solicitor;
    }

    private static void Update(Solicitor solicitor, ScrapedListing listing, DateTime seenAt)
    {
        solicitor.Name = listing.Name;
        solicitor.Postcode = listing.Postcode;
        solicitor.Phone = listing.Phone;
        solicitor.Website = listing.Website;
        solicitor.Rating = listing.Rating;
        solicitor.ReviewCount = listing.ReviewCount;
        solicitor.QualityMarks = listing.QualityMarks.ToList();
        solicitor.IsFeatured = listing.IsFeatured;
        solicitor.LastSeenAt = seenAt;
    }
}
