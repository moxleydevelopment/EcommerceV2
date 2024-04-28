var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();


//builder.AddBasicServiceDefaults();
builder.AddApplicationServices();

var app = builder.Build();

app.MapDefaultEndpoints();

await app.RunAsync();
