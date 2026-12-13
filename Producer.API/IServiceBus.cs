using RabbitMQ.Client;

namespace Producer.API;

public interface IServiceBus
{
    
}

public class ServiceBus(IConnection connection, ILogger<ServiceBus> logger):IServiceBus
{

   
    
    public async Task Send<T>(T message, string exchangeName, string routingKey)
    {
         //thread 1
         var channel = await connection.CreateChannelAsync(new CreateChannelOptions(true, true));
       
        
        var messageBody = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(message);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        channel.BasicPublishAsync(exchangeName, routingKey, false, properties, messageBody).AsTask().ContinueWith(t =>
        {
            if (t.IsFaulted)
            {

                logger.LogError(t.Exception, "Failed to publish message to exchange {ExchangeName} with routing key {RoutingKey}", exchangeName,
                    routingKey);
            }

  
        });


        
      
      var task2= Task.Factory.StartNew(async () =>
        {
            await channel.BasicPublishAsync(exchangeName, routingKey, false, properties, messageBody);

            logger.LogInformation("Message published to exchange {ExchangeName} with routing key {RoutingKey}", exchangeName,
                routingKey);
        }, TaskCreationOptions.LongRunning);
      
      
        task2.ContinueWith(t =>
        {
            if (t.IsFaulted)
            {

                logger.LogError(t.Exception, "Failed to publish message to exchange {ExchangeName} with routing key {RoutingKey}", exchangeName,
                    routingKey);
            }


        },TaskContinuationOptions.LongRunning);
      
      
      
      
 // x thread
        var task = Task.Run(async () =>
        {

            channel.BasicPublishAsync(exchangeName, routingKey, false, properties, messageBody).AsTask().Wait();

            logger.LogInformation("Message published to exchange {ExchangeName} with routing key {RoutingKey}", exchangeName,
                routingKey);


        });

        task.ContinueWith(t =>
        {
            if (t.IsFaulted)
            {

                logger.LogError(t.Exception, "Failed to publish message to exchange {ExchangeName} with routing key {RoutingKey}", exchangeName,
                                                    routingKey);
            }


        },TaskContinuationOptions.LongRunning);

    }
};


