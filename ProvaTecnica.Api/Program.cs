using ProvaTecnica.Api.Extensions;
using ProvaTecnica.Api.Middleware;
using ProvaTecnica.Domain.Configuration;
using ProvaTecnica.Infrastructure.Extensions;
using Scalar.AspNetCore;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Configuration
var appSettings = builder.Configuration
    .GetSection("AppSettings")
    .Get<AppSettings>() ?? new AppSettings();

// Services
builder.Services.AddSingleton(appSettings);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddApplicationServices();

// Pick FS or Database implementations based on config
builder.Services.AddInfrastructure(appSettings);

var app = builder.Build();

// Handle exceptions globally without trying/catching in controllers
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    app.Lifetime.ApplicationStarted.Register(() =>
    {
        var url = app.Urls.First();
        var scalarUrl = $"{url}/scalar/v1";
        Process.Start(new ProcessStartInfo
        {
            FileName = scalarUrl,
            UseShellExecute = true
        });
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public partial class Program
{ }