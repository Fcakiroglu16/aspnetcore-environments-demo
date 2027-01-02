using System.Threading.Channels;
using Refit;
using WorkerService1;
using WorkerService1.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddSingleton(Channel.CreateUnbounded<PostResponse>());

var todoApiBaseUrl = builder.Configuration["TodoApiOptions:BaseUrl"]
                     ?? throw new InvalidOperationException("Configuration value 'TodoApiOptions:BaseUrl' is missing.");

builder.Services.AddRefitGeneratedClient<IPostApi>(PostApiJsonContext.Default)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(todoApiBaseUrl));

builder.AddRedisClient("redis");
builder.Services.AddSingleton<PostStore>();
builder.Services.AddSingleton<PostMetrics>();

builder.Services.AddHostedService<Worker>();
builder.Services.AddHostedService<DailyMetricsWorker>();
var host = builder.Build();
await host.RunAsync();
