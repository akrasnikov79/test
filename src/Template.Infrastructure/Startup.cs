using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Template.Infrastructure.BackgroundJobs;
using Template.Infrastructure.Caching;
using Template.Infrastructure.Common;
using Template.Infrastructure.Observability;
using Template.Infrastructure.OpenApi;
using Template.Infrastructure.Persistence;
using Template.Infrastructure.Serializer;

namespace Template.Infrastructure;

public static class Startup
{

    private static readonly ILogger _logger = Log.ForContext(typeof(Startup));
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    { 
        
        _logger.Information("Infrastructure - Starting infrastructure services registration...");
        
        services.AddHealthChecks();  
        services.AddOpenTelemetry(config);  
        services.AddCaching(config); 
        services.AddBackgroundJobs(config); 
        services.AddPersistence(config);
        services.AddSerializer();
        services.AddServices();


        services.AddSwaggerDocs(config);
        services.AddRouting(options => options.LowercaseUrls = true); 
        return services;
    }

    public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder builder, IConfiguration config)
    {
        //builder.UseExceptionMiddleware();
        
        builder.UseSwaggerDocs(config); 
        
        //builder.UseRequestLogging(config);
        
        //builder.UseHangfireDashboard(config);
        
        // builder.UseHangfireServer(); // Удалено

        //builder.UseSubscribeEvents();
        
        return builder;
    }

    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder builder)
    {
        //builder.MapHealthCheck();
        //TODO HealthCheck

        return builder;
    }

    private static IEndpointConventionBuilder MapHealthCheck(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapHealthChecks("/api/health");
    }
}
