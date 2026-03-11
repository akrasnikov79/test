using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Template.Infrastructure.BackgroundJobs.Filters;
using Template.Infrastructure.BackgroundJobs.Interfaces;

namespace Template.Infrastructure.BackgroundJobs.Persistence;

internal class MemoryStorageConfigurator : IStorageConfigurator
{
    private readonly ILogger _logger;

    public MemoryStorageConfigurator(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Configure(IServiceCollection services)
    {
        _logger.Warning("Hangfire Storage Provider is not configured. Using MemoryStorage as fallback.");

        services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseMemoryStorage()
            .UseFilter(new LogJobFilter()));

        _logger.Information("BackgroundJobs - Hangfire configured with memory storage successfully");
    }
}