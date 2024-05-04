using BasketComponent.Extensions;
using BasketComponent.Grpc;
using BasketComponent.Services;
using Ecommerce.ServiceDefaults;


var builder = WebApplication.CreateBuilder(args);

//builder.AddServiceDefaults();

builder.AddBasicServiceDefaults();
builder.AddApplicationServices();

// Add services to the container.

//builder.AddRabbitMQ("EventBus");
//builder.Services.AddGrpc();

var app = builder.Build();
app.MapGrpcService<BasketService>();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
//app.MapGrpcService<BasketService>();
//app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
