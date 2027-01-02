var builder = DistributedApplication.CreateBuilder(args);

// The data volume keeps posts and daily counters when the AppHost or the container restarts.
var redis = builder.AddRedis("redis").WithDataVolume();

builder.AddDotnetProject("workerservice1", "../WorkerService1/WorkerService1.csproj")
    .WithReference(redis)
    .WaitFor(redis);

await builder.Build().RunAsync();
