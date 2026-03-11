using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;

namespace Template.Infrastructure.Options;
 
public static class OptionsExtensions
{
    private static readonly ILogger _logger = Log.ForContext(typeof(Startup));
    public static IServiceCollection AddOptionsFactory<T>(
                        this IServiceCollection services, 
                        OptionsLifetime lifetime = OptionsLifetime.Singleton,
                        string? sectionName = null) where T : class, new()
    {
       
        var name = sectionName ?? typeof(T).Name;

        services.AddOptions<T>()
            .BindConfiguration(name)
            .PostConfigure(settings =>
            {
                _logger.Information($"{name} configure");
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        switch (lifetime)
        {
            case OptionsLifetime.Singleton:
                services.AddSingleton(sp =>
                {
                    var options = sp.GetRequiredService<IOptions<T>>();
                    return options.Value;
                });
                break;

            case OptionsLifetime.Monitor:
                services.AddSingleton(sp =>
                {
                    var monitor = sp.GetRequiredService<IOptionsMonitor<T>>();
                    return monitor.CurrentValue;
                });
                break;

            case OptionsLifetime.Snapshot:
                services.AddScoped(sp =>
                {
                    var snapshot = sp.GetRequiredService<IOptionsSnapshot<T>>();
                    return snapshot.Value;
                });
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(lifetime), lifetime, "Invalid settings lifetime");
        }

        return services;
    }
}
