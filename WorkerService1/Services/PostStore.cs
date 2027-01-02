using System.Collections.Concurrent;
using System.Text.Json;
using StackExchange.Redis;

namespace WorkerService1.Services;

public class PostStore(IConnectionMultiplexer redis)
{
    // Failures usually mean Redis is unreachable, so they wait here until Redis can be written again.
    private readonly ConcurrentDictionary<DateOnly, long> _pendingFailures = new();

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

    private static RedisKey SuccessKey(DateOnly day) => $"posts:daily:{day:yyyy-MM-dd}:success";

    private static RedisKey FailedKey(DateOnly day) => $"posts:daily:{day:yyyy-MM-dd}:failed";

    // MULTI/EXEC: the record and the daily counter are written together or not at all.
    public async Task SaveAsync(ProcessedPost processed)
    {
        var json = JsonSerializer.Serialize(processed, PostApiJsonContext.Default.ProcessedPost);

        var transaction = redis.GetDatabase().CreateTransaction();
        _ = transaction.StringSetAsync($"posts:{processed.Post.Id}", json);
        _ = transaction.StringIncrementAsync(SuccessKey(Today));

        if (!await transaction.ExecuteAsync())
        {
            throw new RedisException($"Redis transaction was not committed for post {processed.Post.Id}.");
        }
    }

    public void AddFailure() => _pendingFailures.AddOrUpdate(Today, 1, (_, count) => count + 1);

    public async Task FlushFailuresAsync()
    {
        foreach (var day in _pendingFailures.Keys)
        {
            if (!_pendingFailures.TryRemove(day, out var count)) continue;

            try
            {
                await redis.GetDatabase().StringIncrementAsync(FailedKey(day), count);
            }
            catch
            {
                _pendingFailures.AddOrUpdate(day, count, (_, current) => current + count);
                throw;
            }
        }
    }

    public async Task<DailyCounts> GetTodayAsync()
    {
        var day = Today;
        var values = await redis.GetDatabase().StringGetAsync([SuccessKey(day), FailedKey(day)]);

        return new DailyCounts(day, (long)values[0], (long)values[1]);
    }
}
