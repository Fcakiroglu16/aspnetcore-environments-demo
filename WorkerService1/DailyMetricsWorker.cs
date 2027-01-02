using WorkerService1.Services;

namespace WorkerService1;

// Copies today's totals from Redis to the gauges. Meter callbacks are synchronous, so Redis is read here instead.
public class DailyMetricsWorker(ILogger<DailyMetricsWorker> logger, PostStore store, PostMetrics metrics) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await RefreshAsync();
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);

        // Last chance to persist failures that are still only in memory.
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        try
        {
            await store.FlushFailuresAsync();
            metrics.SetDaily(await store.GetTodayAsync());
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Daily metrics could not be synchronized with Redis");
        }
    }
}
