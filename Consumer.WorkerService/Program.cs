using System.Threading.Channels;
using Consumer.WorkerService;
using RabbitMQ.Client;
using Shared.ServiceBus;

ThreadPool.GetMinThreads(out var minWorker, out var minIo);
ThreadPool.GetMaxThreads(out var maxWorker, out var maxIo);
Console.WriteLine($"min={minWorker}/{minIo} max={maxWorker}/{maxIo} şu an={ThreadPool.ThreadCount}");

var builder = Host.CreateApplicationBuilder(args);
builder.AddRabbitMQClient("rabbitmq");
builder.AddServiceDefaults();
builder.Services.AddHostedService<UserCreatedEventConsumerWithChannel>();


builder.Services.AddSingleton(Channel.CreateUnbounded<UserCreatedEvent>(new UnboundedChannelOptions
{
    SingleReader = true, 
    SingleWriter = true
}));
//channel


var host = builder.Build();


using var scope = host.Services.CreateScope();

var connection = scope.ServiceProvider.GetRequiredService<IConnection>();

var channel= await connection.CreateChannelAsync(cancellationToken: CancellationToken.None);

await channel.QueueDeclareAsync(queue: "consumer.user-created.queue",
                     durable: true,
                     exclusive: false,
                     autoDelete: false,
                     arguments: null);

// // Idempotent: the producer may not have declared the exchange yet when the consumer starts.
// await channel.ExchangeDeclareAsync(exchange: "producer.user-created.exchange",
//                      type: ExchangeType.Fanout,
//                      durable: true,
//                      autoDelete: false);

await channel.QueueBindAsync(queue: "consumer.user-created.queue",
                     exchange: "producer.user-created.exchange",
                     routingKey: string.Empty,
                     arguments: null);

host.Run();