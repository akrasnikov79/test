using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.Reflection;

namespace Template.Application;

public static class Startup
{   
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var logger = Log.ForContext(typeof(Startup));
        
        logger.Information("Application - Starting application services registration...");

        var assembly = Assembly.GetExecutingAssembly();
        return services
            .AddValidatorsFromAssembly(assembly)
            .AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

         
    }  
}
