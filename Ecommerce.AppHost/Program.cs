using Aspire.Hosting;
using IdentityModel;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
//using WebhookComponent;

var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis");
var rabbitMq = builder.AddRabbitMQ("EventBus");
var postgres = builder.AddPostgres("Databases")
    .WithAnnotation(new ContainerImageAnnotation
    {
        Image = "ankane/pgvector",
        Tag = "latest"
    });

var catalogDb = postgres.AddDatabase("CatalogDB");
var identityDb = postgres.AddDatabase("IdentityDB");
var orderDb = postgres.AddDatabase("OrderingDB");
var webhooksDb = postgres.AddDatabase("WebHooksDB");


var backOffice = builder.AddProject<Projects.BackOffice>("backoffice");

var identityApi = builder.AddProject<Projects.IdentityComponent>("identitycomponent")
    .WithReference(identityDb);

var catalogApi = builder.AddProject<Projects.CatalogComponent>("catalogcomponent")
    .WithReference(rabbitMq)
    .WithReference(catalogDb)
    .WithReference(identityApi);

var pmtGateway = builder.AddProject<Projects.PaymentProcessor>("PaymentProcessor")
    .WithReference(rabbitMq);



var basketApi = builder.AddProject<Projects.BasketComponent>("basketcomponent")
                    .WithReference(redis)
                    .WithReference(rabbitMq)
                    .WithReference(identityApi);

var orderingApi = builder.AddProject<Projects.OrderingComponent>("orderingcomponent")
                    .WithReference(rabbitMq)
                    .WithReference(orderDb)
                    .WithReference( identityApi);

builder.AddProject<Projects.OrderProcessor>("orderprocessor")
    .WithReference(rabbitMq)
     .WithReference(orderDb);

var webHooksApi = builder.AddProject<Projects.WebhookComponent>("webhookcomponent")
                    .WithReference(rabbitMq)
                    .WithReference(webhooksDb)
                    .WithReference(identityApi);



var webhooksClient = builder.AddProject<Projects.WebhookClient>("webhookclient")
                        .WithReference(webHooksApi)
                        .WithReference(identityApi);

webhooksClient.WithReference(webhooksClient);

/*identityApi.WithEnvironmentForServiceBinding("BasketApiClient", basketApi)
        .WithEnvironmentForServiceBinding("OrderingApiClient", orderingApi)
        .WithEnvironmentForServiceBinding("CatalogApiClient", catalogApi)
        .WithEnvironmentForServiceBinding("WebhooksWebClient", webhooksClient)
        .WithEnvironmentForServiceBinding("WebhooksApiClient", webHooksApi);*/




builder.Build().Run();
