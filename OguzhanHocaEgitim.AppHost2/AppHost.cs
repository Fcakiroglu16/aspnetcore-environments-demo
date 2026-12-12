using Microsoft.AspNetCore.Mvc;

var builder = DistributedApplication.CreateBuilder(args);

var producer=builder.AddDotnetProject("producer-api", "../Producer.API/Producer.API.csproj");

var consumer=builder.AddDotnetProject("consumer-workerservice", "../Consumer.WorkerService/Consumer.WorkerService.csproj");

var userName = builder.AddParameter("rabbitmq-username",true);
var password = builder.AddParameter("rabbitmq-password",true);

var rabbitMQ= builder.AddRabbitMQ("rabbitmq", userName, password).WithManagementPlugin();


producer.WithReference(rabbitMQ).WaitFor(rabbitMQ);
consumer.WithReference(rabbitMQ).WaitFor(rabbitMQ).WaitFor(producer);


await builder.Build().RunAsync();
