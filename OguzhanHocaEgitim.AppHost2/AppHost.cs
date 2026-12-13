var builder = DistributedApplication.CreateBuilder(args);

var producer = builder.AddDotnetProject("producer-api", "../Producer.API/Producer.API.csproj");

var consumer = builder.AddDotnetProject("consumer-workerservice", "../Consumer.WorkerService/Consumer.WorkerService.csproj");

var userName = builder.AddParameter("rabbitmq-username", secret: true);
var password = builder.AddParameter("rabbitmq-password", secret: true);

var rabbitMQ = builder.AddRabbitMQ("rabbitmq", userName, password).WithManagementPlugin();


producer.WithReference(rabbitMQ).WaitFor(rabbitMQ);
consumer.WithReference(rabbitMQ).WaitFor(producer);


await builder.Build().RunAsync();
