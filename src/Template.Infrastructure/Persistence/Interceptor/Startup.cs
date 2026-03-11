using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Template.Infrastructure.Persistence.Interceptor;

public static class Startup
{
    private static readonly ILogger _logger = Log.ForContext(typeof(Startup));

    public static IServiceCollection AddInterceptor(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<CacheInvalidationInterceptor>();
        return services;
    }
}
