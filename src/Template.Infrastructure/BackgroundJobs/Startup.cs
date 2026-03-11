using Hangfire;
using Hangfire.Console.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Template.Infrastructure.BackgroundJobs;
using Template.Infrastructure.BackgroundJobs.Filters;
using Template.Infrastructure.BackgroundJobs.Interfaces;
using Template.Infrastructure.BackgroundJobs.Persistence;
using Template.Infrastructure.BackgroundJobs.Settings;

namespace Template.Infrastructure.BackgroundJobs;

internal static class Startup
{
    private static readonly ILogger _logger = Log.ForContext(typeof(Startup));

    internal static IServiceCollection AddBackgroundJobs(this IServiceCollection services, IConfiguration config)
    {
        _logger.Information("BackgroundJobs - Starting background jobs services registration...");

        // Сервисы автоматически регистрируются через IScopedService в Common/Startup.cs 

        services.AddHangfireConsoleExtensions();

        var settings = config.GetSection("HangfireSettings:Storage").Get<HangfireStorageSettings>();

        if (settings == null)
        {
            throw new ArgumentNullException(nameof(config), "HangfireStorageSettings cannot be null.");
        }

        ConfigureStorage(services, settings, config);

        //HangfireSettings:Server -> настройки смотреть в папке Configuration в файле hangfire.json
        services.AddHangfireServer(options => config.GetSection("HangfireSettings:Server").Bind(options));

        return services;
    }

    private static void ConfigureStorage(IServiceCollection services, HangfireStorageSettings settings, IConfiguration config)
    {
        IStorageConfigurator storageConfigurator;
        if (settings.UseMemoryStorage)
        {
            storageConfigurator = new MemoryStorageConfigurator(_logger);
            storageConfigurator.Configure(services);
            return;
        }

        storageConfigurator = new DatabaseStorageConfigurator(settings, config, _logger);
        storageConfigurator.Configure(services); 
    } 
    internal static IApplicationBuilder UseHangfireDashboard(this IApplicationBuilder app, IConfiguration config)
    {
        var options = config.GetSection("HangfireSettings:Dashboard").Get<DashboardOptions>();
        if (options is null) throw new Exception("Hangfire Dashboard is not configured.");

        options.Authorization =
        [
           new HangfireCustomBasicAuthenticationFilter
           {
                User = config.GetSection("HangfireSettings:Credentials:User").Value!,
                Pass = config.GetSection("HangfireSettings:Credentials:Password").Value!
           }
        ];

        return app.UseHangfireDashboard(config["HangfireSettings:Route"], options);
    }

    private static void ConfigureRecurringJobs(IApplicationBuilder app, IConfiguration configuration)
    {
        var manager = app.ApplicationServices.GetRequiredService<IRecurringJobManager>();
        var settings = configuration.GetSection("HangfireSettings:Configurations").Get<HangfireConfigurationSettings>();
        if (settings is null) throw new ArgumentNullException("HangfireSettings:Configurations is not configured.");

        //var postgresSettings = settings.DymmySync;
        //if (postgresSettings.Enabled)
        //{
        //    if (string.IsNullOrWhiteSpace(postgresSettings.Schedule))
        //    {
        //        throw new ArgumentNullException(nameof(postgresSettings.Schedule), "Schedule is not configured.");
        //    } 
        //    var schedule = !string.IsNullOrWhiteSpace(postgresSettings.Schedule);

        //    manager.AddOrUpdate<PostgresSequentialSyncJob>(
        //        "data-sync-dymmy-job",
        //        service => service.ExecuteAsync(CancellationToken.None),
        //        schedule
        //    ); 
        //} 
        _logger.Information("Background jobs configuration completed");
    }
}
