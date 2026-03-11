using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Template.Infrastructure.Events;

public static class Startup
{
    internal static IServiceCollection AddEvent(this IServiceCollection services, IConfiguration config)
    { 

        return services;
    }

   
    public static IApplicationBuilder UseSubscribeEvents(this IApplicationBuilder builder)
    {
        using var scope = builder.ApplicationServices.CreateScope();

        try
        {
             
        }
        catch (Exception ex)
        {
            Log.Logger.Error(ex.Message, "Ошибка при подписке на события.");
            throw;
        }
        return builder;
    }
}
