using Microsoft.EntityFrameworkCore;
using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Data.Repositories;

public class ScanRunRepository(AppDbContext db) : IScanRunRepository
{
    public void Add(ScanRun run) => db.ScanRuns.Add(run);

    public Task<ScanRun?> GetLatestAsync(CancellationToken cancellationToken) =>
        db.ScanRuns.AsNoTracking()
            .OrderByDescending(run => run.StartedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<DateTime?> GetNewSolicitorCutoffAsync(CancellationToken cancellationToken)
    {
        var lastTwoSuccessful = await db.ScanRuns.AsNoTracking()
            .Where(run => run.Status == ScanStatus.Succeeded)
            .OrderByDescending(run => run.StartedAt)
            .Select(run => run.StartedAt)
            .Take(2)
            .ToListAsync(cancellationToken);

        return lastTwoSuccessful.Count == 2 ? lastTwoSuccessful[1] : null;
    }
}
