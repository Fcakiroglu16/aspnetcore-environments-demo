using System.Diagnostics.Metrics;

namespace WorkerService1.Services;

public record DailyCounts(DateOnly Day, long Success, long Failed);

public class PostMetrics
{
    public const string MeterName = "WorkerService1.Posts";

    private readonly Counter<long> _processed;
    private volatile DailyCounts? _daily;

    public PostMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(MeterName);

        // Lives in process memory: starts from zero on every restart.
        _processed = meter.CreateCounter<long>("posts.processed", "{post}", "Posts processed since the application started");

        // Read from Redis: keeps its value across restarts and starts again from zero each day.
        // Gauge, not Counter, because the value is an absolute total that drops at midnight.
        meter.CreateObservableGauge("posts.daily.success", () => Observe(d => d.Success), "{post}", "Posts processed successfully today (from Redis)");
        meter.CreateObservableGauge("posts.daily.failed", () => Observe(d => d.Failed), "{post}", "Posts that failed today (from Redis)");
    }

    public void RecordSuccess(string workerId) => Record("success", workerId);

    public void RecordFailure(string workerId) => Record("failed", workerId);

    public void SetDaily(DailyCounts counts) => _daily = counts;

    private void Record(string result, string workerId) =>
        _processed.Add(1, new("result", result), new("worker.id", workerId));

    // Nothing is reported until Redis has been read once, so a restart never shows a false zero.
    private IEnumerable<Measurement<long>> Observe(Func<DailyCounts, long> selector) =>
        _daily is { } daily
            ? [new Measurement<long>(selector(daily), new KeyValuePair<string, object?>("date", daily.Day.ToString("yyyy-MM-dd")))]
            : [];
}
