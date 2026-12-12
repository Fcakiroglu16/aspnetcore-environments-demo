using System.Collections.Concurrent;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.ServiceBus;

namespace Consumer.WorkerService;

public class UserCreatedEventConsumer(IConnection connection):BackgroundService
{
    private IChannel? _channel = null;
    private readonly BlockingCollection<UserCreatedEvent> _eventQueue = new BlockingCollection<UserCreatedEvent>();
    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        
        _channel= await connection.CreateChannelAsync(cancellationToken: cancellationToken);
        await base.StartAsync(cancellationToken);
    }


    public override async Task StopAsync(CancellationToken cancellationToken)
    {

        await _channel!.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        
         var consumer = new AsyncEventingBasicConsumer(_channel!);
         
         consumer.ReceivedAsync += async (sender, eventArgs) =>
         {
             var body = eventArgs.Body.ToArray();
             var userCreatedEvent = System.Text.Json.JsonSerializer.Deserialize<UserCreatedEvent>(body);
             
             if(userCreatedEvent is not null)
             {
                 _eventQueue.Add(userCreatedEvent, stoppingToken);
                 Console.WriteLine($"User created event received: {userCreatedEvent.Id}, {userCreatedEvent.UserName}");
             }
            
         };
         
         
        _channel!.BasicConsumeAsync(queue: "consumer.user-created.queue", autoAck: true, consumer: consumer, cancellationToken: stoppingToken);
        
     
        
        Enumerable.Range(0, 5).ToList().ForEach(i =>
        {
            Task.Run(() =>
            {
                foreach (var userCreatedEvent in _eventQueue.GetConsumingEnumerable(stoppingToken))
                {
                    // db
                    // api
                    // file
                    Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} Processing user created event: {userCreatedEvent.Id}, {userCreatedEvent
                        .UserName}");
                }
            }, stoppingToken);
        });
        
        
        
        
        
        
        return Task.CompletedTask;
    }
}