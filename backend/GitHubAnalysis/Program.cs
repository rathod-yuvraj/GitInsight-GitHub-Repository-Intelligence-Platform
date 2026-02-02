using GitHubAnalysis.Application;
using GitHubAnalysis.Infrastructure;
using Microsoft.OpenApi;
//using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ==================================================
// SERVICES
// ==================================================

// Controllers
builder.Services.AddControllers();

// Swagger / OpenAPI (FORCE OpenAPI 3.0)
builder.Services.AddEndpointsApiExplorer();


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Layered Architecture
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// ==================================================
// BUILD
// ==================================================
var app = builder.Build();

// ==================================================
// MIDDLEWARE PIPELINE
// ==================================================



app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
