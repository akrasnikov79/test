using Hangfire;
using Hangfire.PostgreSql;
using Hangfire.Redis.StackExchange;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Template.Infrastructure.BackgroundJobs.Filters;
using Template.Infrastructure.BackgroundJobs.Interfaces;
using Template.Infrastructure.BackgroundJobs.Settings;
using Template.Infrastructure.Common;

namespace Template.Infrastructure.BackgroundJobs.Persistence;

internal class DatabaseStorageConfigurator : IStorageConfigurator
{
    private readonly HangfireStorageSettings _settings;
    private readonly IConfiguration _config;
    private readonly ILogger _logger;

    public DatabaseStorageConfigurator(HangfireStorageSettings settings, IConfiguration config, ILogger logger)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _logger = logger??throw new ArgumentNullException(nameof(logger));
    }

    public void Configure(IServiceCollection services)
    {
        _logger.Information($"Hangfire: Current Storage Provider : {_settings.StorageProvider}");

        if (string.IsNullOrEmpty(_settings.StorageProvider))
            throw new InvalidOperationException("Hangfire Storage Provider is not configured.");

        if (string.IsNullOrEmpty(_settings.ConnectionString))
            throw new InvalidOperationException("Hangfire Storage Provider ConnectionString is not configured.");

        services.AddHangfire((provider, hangfireConfig) => hangfireConfig
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseDatabase(_settings.StorageProvider, _settings.ConnectionString, _config)
            .UseFilter(new LogJobFilter()));

        _logger.Information("BackgroundJobs - Hangfire configured with database storage successfully");
    } 
}

internal static class DatabaseStorageConfiguratorExtensions
{
    public static IGlobalConfiguration UseDatabase(
        this IGlobalConfiguration hangfireConfig,
        string dbProvider,
        string connectionString,
        IConfiguration config)
    {
        return dbProvider.ToLowerInvariant() switch
        {
            DbProviderKeys.Npgsql =>
                hangfireConfig.UsePostgreSqlStorage(
                    x => x.UseNpgsqlConnection(connectionString),
                    config.GetSection("HangfireSettings:Storage:Options").Get<PostgreSqlStorageOptions>()
                ),
            DbProviderKeys.Redis =>
                hangfireConfig.UseRedisStorage(
                    connectionString,
                    new RedisStorageOptions
                    {
                        Prefix = config.GetSection("HangfireSettings:Storage:Prefix").Value ?? "hangfire:"
                    }),
            _ => throw new Exception($"Hangfire Storage Provider {dbProvider} is not supported.")
        };
    } 
}
