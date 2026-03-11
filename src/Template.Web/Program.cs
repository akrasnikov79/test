using Serilog;
using System.Diagnostics;
using Template.Application;
using Template.Infrastructure;
using Template.Infrastructure.Observability;
using Template.Infrastructure.Logging;
using Template.Web.Configurations;

using var activity = Activity.Current ?? new Activity(nameof(Template.Web)).Start();

StaticLogger.EnsureInitialized();
Log.Information("Server Booting Up..."); 

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration; 

try
{ 
    builder.AddConfigurations(); 
    builder.AddLogger(configuration);
    builder.Services.AddControllers();
    builder.Services.AddInfrastructure(configuration);
    builder.Services.AddApplication(configuration); 

    var app = builder.Build(); 

    app.MapControllers(); 
    app.UseInfrastructure(configuration);
    app.UsePrometheusExporter(configuration);
    app.Run(); 
}
catch (Exception ex)
{
    StaticLogger.EnsureInitialized();
    Log.Fatal(ex, "Unhandled exception"); 
}
finally
{  
    StaticLogger.EnsureInitialized();
    Log.Information("Server Shutting down...");
    Log.CloseAndFlush(); 
}
 
