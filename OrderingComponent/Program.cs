using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddDefaultOpenApi();
builder.AddApplicationServices();
//builder.AddNpgsqlDbContext<ApplicationDbContext>("OrderingDB");
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseDefaultOpenApi();

app.MapDefaultEndpoints();

app.MapGroup("/api/v1/orders")
   .MapOrdersApi()
   .RequireAuthorization();

app.Run();
