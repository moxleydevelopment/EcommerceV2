using Ecommerce.Catalog.API;
using Ecommerce.CatalogComponent.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddDefaultOpenApi();
//builder.AddNpgsqlDbContext<CatalogContext>("CatalogDB");




builder.AddApplicationServices();

builder.Services.AddProblemDetails();


var app = builder.Build();



app.UseDefaultOpenApi();

app.MapDefaultEndpoints();

app.MapGroup("/api/v1/catalog")
    .WithTags("Catalog API")
    .MapCatalogApi();


await app.RunAsync();
//app.Run();
