using SolicitorFinder.Core.Domain;

namespace SolicitorFinder.Core.Repositories;

public interface IScanRunRepository
{
    void Add(ScanRun run);

    Task<ScanRun?> GetLatestAsync(CancellationToken cancellationToken);

    /// <summary>
    /// The start time of the previous successful scan. An office first seen after
    /// this is "new". Null until there have been two successful scans, because
    /// after the very first scan everything would count as new.
    /// </summary>
    Task<DateTime?> GetNewSolicitorCutoffAsync(CancellationToken cancellationToken);
}
