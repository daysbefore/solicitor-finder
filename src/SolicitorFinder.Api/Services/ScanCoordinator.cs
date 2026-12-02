namespace SolicitorFinder.Api.Services;

// Shared by the scan endpoint and the nightly job, so only one scan ever runs at a time.
public class ScanCoordinator(
    IServiceScopeFactory scopeFactory,
    IHostApplicationLifetime lifetime,
    ILogger<ScanCoordinator> logger)
{
    private readonly SemaphoreSlim _gate = new(1, 1);

    public bool IsRunning => _gate.CurrentCount == 0;

    public bool TryStart()
    {
        if (!_gate.Wait(0))
        {
            return false;
        }

        _ = Task.Run(RunScanAsync);
        return true;
    }

    private async Task RunScanAsync()
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var scanService = scope.ServiceProvider.GetRequiredService<ScanService>();
            await scanService.RunAsync(lifetime.ApplicationStopping);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "The scan stopped unexpectedly");
        }
        finally
        {
            _gate.Release();
        }
    }
}
