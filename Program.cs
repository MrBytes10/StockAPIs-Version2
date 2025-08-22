// B:\mytestProjects\MyStockAPIs\Program.cs

using Microsoft.EntityFrameworkCore;
using MyStockAPIs.Data;
using MyStockAPIs.Interfaces;
using MyStockAPIs.Repository;
using MyStockAPIs.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(); // // Registers MVC controllers// make Swagger work
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.MapType<IFormFile>(() => new Microsoft.OpenApi.Models.OpenApiSchema
    {
        Type = "string",
        Format = "binary"
    });
});

builder.Services.AddDbContext<ApplicationDBContext>(options =>{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddMemoryCache();           // Enables in-memory caching
builder.Services.AddHttpClient();            // Registers IHttpClientFactory
builder.Services.AddHttpClient<PlacesService>(); // automatically  Registers PlacesService ans injects IHttpClientFactory
//builder.Services.AddScoped<HealthFacilityService>();
builder.Services.AddScoped<ABServiceProviderService>(); // Registers ABServiceProviderService for dependency injection
builder.Services.AddScoped<IStockRepository,StockRepository>(); // Registers StockRepository as the implementation of IStockRepository

//main builder
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<HttpLoggingMiddleware>(); // Added the custom middleware to the pipeline//To log only application-specific requests (skip Swagger, static files)?
//Move/Place this HttpLoggingMiddleware after UseStaticFiles() and UseSwaggerUI()
app.UseAuthorization();
app.MapControllers(); /// makes Swagger work
app.Run();
