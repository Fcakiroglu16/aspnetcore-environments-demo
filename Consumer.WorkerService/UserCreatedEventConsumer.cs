using System.Collections.Concurrent;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.ServiceBus;

namespace Consumer.WorkerService;

public class UserCreatedEventConsumer(IConnection connection):BackgroundService
{
    private IChannel? _channel = null;
    private string? _consumerTag;
    private readonly BlockingCollection<UserCreatedEvent> _eventQueue = new BlockingCollection<UserCreatedEvent>(100);
    private readonly List<Task> _workers = [];

    public override async Task StartAsync(CancellationToken cancellationToken)
    {

        _channel= await connection.CreateChannelAsync(cancellationToken: cancellationToken);
        await base.StartAsync(cancellationToken);
    }

//gracefully shutdown
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        try
        {
            // 1. RabbitMQ'dan yeni mesaj almayı durdur
            if (_consumerTag is not null)
            {
                await _channel!.BasicCancelAsync(_consumerTag, cancellationToken: cancellationToken);
            }

            await _channel!.DisposeAsync();

            // 2. Kuyruğa yeni item eklenmesini kapat; worker'lar kalan item'ları bitirince döngüden çıkar
            _eventQueue.CompleteAdding();

            // 3. Kuyruktaki tüm item'lar işlenene kadar bekle (host shutdown timeout'u kadar)
            await Task.WhenAll(_workers).WaitAsync(cancellationToken);
        }
        finally
        {
            await base.StopAsync(cancellationToken);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

         var consumer = new AsyncEventingBasicConsumer(_channel!);

         consumer.ReceivedAsync += async (sender, eventArgs) =>
         {
             var body = eventArgs.Body.ToArray();
             var userCreatedEvent = System.Text.Json.JsonSerializer.Deserialize<UserCreatedEvent>(body);

             if(userCreatedEvent is not null)
             {
                 try
                 {
                     
                     _eventQueue.Add(userCreatedEvent, stoppingToken);
                     Console.WriteLine($"User created event received: {userCreatedEvent.Id}, {userCreatedEvent.UserName}");
                 }
                 catch (InvalidOperationException)
                 {
                     // CompleteAdding çağrıldıktan sonra gelen mesaj
                     Console.WriteLine($"Shutting down, event dropped: {userCreatedEvent.Id}");
                 }
             }

         };


        _consumerTag = await _channel!.BasicConsumeAsync(queue: "consumer.user-created.queue", autoAck: true, consumer: consumer, cancellationToken: stoppingToken);



        Enumerable.Range(0, 5).ToList().ForEach(i =>
        {
            // stoppingToken verilmiyor: iptal edilirse kuyrukta kalan item'lar işlenmeden çıkılır.
            // Döngü CompleteAdding çağrılıp kuyruk boşalınca kendiliğinden biter.
            _workers.Add(Task.Run(() =>
            {
                foreach (var userCreatedEvent in _eventQueue.GetConsumingEnumerable())
                {
                    // db
                    // api
                    // file
                    Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} Processing user created event: {userCreatedEvent.Id}, {userCreatedEvent
                        .UserName}");
                }
            }));
        });
    }
}
