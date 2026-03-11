using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Template.Domain.Common.Interfaces;

namespace Template.Infrastructure.Serializer;

internal static class Startup
{
    private static readonly ILogger _logger = Log.ForContext(typeof(Startup));
    public static IServiceCollection AddSerializer(this IServiceCollection services)
    {
        _logger.Information("Serializer - Starting serializer services registration... NewtonSoftService");

        services.AddTransient<ISerializerService, NewtonSoftService>();
        return services;
    }
}
