using RabbitMQ.Client;
using Shared.ServiceBus;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddRabbitMQClient("rabbitmq");
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();





var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var connection = scope.ServiceProvider.GetRequiredService<IConnection>();
    
    var channel = await connection.CreateChannelAsync();
    
    await channel.ExchangeDeclareAsync(exchange: "producer.user-created.exchange", type: ExchangeType.Fanout, durable: 
        true, autoDelete: 
        false);
}

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapPost("/user-created", async (IConnection connection) =>
{

    var channel = await connection.CreateChannelAsync(new CreateChannelOptions(true, true));

    for (int i = 0; i < 100; i++)
    {
        var userCreatedEvent = new UserCreatedEvent(i, "John Doe"+i);
        var messageBody = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(userCreatedEvent);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        await channel.BasicPublishAsync("producer.user-created.exchange", string.Empty, false, properties, messageBody);
    }
    


    
    

    return Results.Ok("User created");
});

await app.RunAsync();

