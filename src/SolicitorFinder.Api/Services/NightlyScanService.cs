using SolicitorFinder.Core.Repositories;
using SolicitorFinder.Core.Scheduling;

namespace SolicitorFinder.Api.Services;

public class NightlyScanService(
    ScanCoordinator coordinator,
    IServiceScopeFactory scopeFactory,
    ScheduleOptions options,
    TimeProvider timeProvider,
    ILogger<NightlyScanService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Enabled)
        {
            return;
        }

        if (options.ScanOnStartupIfNeverScanned && await HasNeverScannedAsync(stoppingToken))
        {
            logger.LogInformation("No scan has run yet, so starting the first one now");
            coordinator.TryStart();
        }

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(options.TimeZone);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = timeProvider.GetUtcNow();
            var nextRun = ScanSchedule.NextRun(now, options.DailyScanTime, timeZone);
            logger.LogInformation("Next scheduled scan is at {NextRun:u}", nextRun.UtcDateTime);

            await Task.Delay(nextRun - now, timeProvider, stoppingToken);

            if (!coordinator.TryStart())
            {
                logger.LogWarning("Skipped the scheduled scan because a scan was already running");
            }
        }
    }

    private async Task<bool> HasNeverScannedAsync(CancellationToken cancellationToken)
    {
        // A background service lives for the whole app, so it borrows a short-lived scope for database work.
        using var scope = scopeFactory.CreateScope();
        var scanRuns = scope.ServiceProvider.GetRequiredService<IScanRunRepository>();
        return await scanRuns.GetLatestAsync(cancellationToken) is null;
    }
}
