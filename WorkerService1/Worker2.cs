using System.Threading.Channels;
using WorkerService1.Services;

namespace WorkerService1;

public class Worker2(ILogger<Worker2> logger, IPostApi postApi, IServiceProvider serviceProvider, Channel<PostResponse> channel):BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {

            var posts = await postApi.GetPostsAsync(stoppingToken);

            foreach (var post in posts)
            {

                logger.LogInformation("Worker running at: {time} - {post}", DateTimeOffset.Now, post);

            }

            
            await Task.Delay(millisecondsDelay: 10_000, stoppingToken);
        }
    }
}
