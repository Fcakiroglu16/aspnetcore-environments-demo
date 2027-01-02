using System.Threading.Channels;
using WorkerService1.Services;

namespace WorkerService1;

// Transient>scope>singleton
public class Worker(ILogger<Worker> logger, IPostApi postApi, IServiceProvider serviceProvider, Channel<PostResponse> channel, PostStore store, PostMetrics metrics):BackgroundService
{
    

    
    //Meter => Counter,CounterUpDown,Gauge,Histogram / Time-Series Db,
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {

            
            
            List<PostResponse> posts;
            try
            {
                posts = await postApi.GetPostsAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Posts could not be fetched");
                await Task.Delay(millisecondsDelay: 10_000, stoppingToken);
                continue;
            }

            
            // Parallel.ForEach(posts, async post =>
            // {
            //     await channel.Writer.WriteAsync(post, stoppingToken);
            // });
            //
            
            foreach (var post in posts)
            {
                await channel.Writer.WriteAsync(post, stoppingToken);
            }


            
            
            List<Task> tasks = new List<Task>();
            Enumerable.Range(start: 1, count: 5).ToList().ForEach(async x =>
            {
                var workerId = $"worker-{x}";

                tasks.Add(Task.Run(async () =>
                {
                    // TryRead ends when the batch is drained; ReadAllAsync would wait forever and block the next fetch.
                    while (!stoppingToken.IsCancellationRequested && channel.Reader.TryRead(out var post))
                    {
                        // Read before the await: the continuation may resume on another thread.
                        var threadId = Environment.CurrentManagedThreadId;

                        try
                        {
                            await store.SaveAsync(new ProcessedPost(post, workerId, threadId, DateTimeOffset.Now));
                            metrics.RecordSuccess(workerId);

                            logger.LogInformation("Post {PostId} saved by {WorkerId} on thread {ThreadId}", post.Id, workerId, threadId);
                        }
                        catch (Exception ex)
                        {
                            store.AddFailure();
                            metrics.RecordFailure(workerId);

                            logger.LogError(ex, "Post {PostId} failed in {WorkerId} on thread {ThreadId}", post.Id, workerId, threadId);
                        }
                    }

                }, stoppingToken));
            });
            
            
            await Task.WhenAll(tasks);

            
            await Task.Delay(millisecondsDelay: 10_000, stoppingToken);
        }
    }
}
