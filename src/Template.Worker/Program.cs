using Microsoft.AspNetCore.Builder;
using Template.Application;
using Template.Infrastructure;
using Template.Infrastructure.Logging;
using Template.Worker.Configurations;
using Serilog;
using Serilog.Events;
using System.Diagnostics;

var activity = Activity.Current ?? new Activity(nameof(Template.Worker)).Start();
var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
try
{
    Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).Enrich.FromLogContext().WriteTo.Console(LogEventLevel.Information).CreateLogger();

    Log.Logger.Information($"{nameof(Template.Worker)} - Starting application configuration...");

    // Configuration
    builder.AddConfigurations();
    builder.AddLogger(configuration);

    // Services
    builder.Services.AddApplication(configuration);
    builder.Services.AddInfrastructure(configuration);

    builder.Services.AddControllers(); 

    var app = builder.Build();
 
    app.MapControllers();
    app.UseInfrastructure(configuration);

    Log.Logger.Information($"{nameof(Template.Worker)} Service - Started!");

    activity.Stop(); 
    app.Run();
    return 0;
}
catch (Exception ex)
{
    Log.Logger.Fatal($"{ex.Message}{ex.InnerException?.Message}");
    Log.CloseAndFlush();
    return 1;
}
finally
{
    activity.Stop();
}
